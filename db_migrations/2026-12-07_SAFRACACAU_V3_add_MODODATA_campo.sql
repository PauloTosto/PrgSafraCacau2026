/*
SAFRACACAU_V3 (SP 334, consumida por api/ComparaSafra -> SafraCacauMLSA, aba Producao Cacau)

2026-12-07: novo parametro OPCIONAL @MODODATA, no FIM da lista (padrao 0).
  0 = periodo pela data de APRONTE (cacau seco, PRODUTO.DATAP). E o comportamento de antes:
      quem chama sem @MODODATA recebe exatamente o mesmo resultado (mesmas colunas, mesma ordem,
      mesmos textos de SQL dinamico).
  1 = periodo pela data de CAMPO (colheita) do lote = LOTE.TRANSP, a mesma regra do ProducaoApp
      (filtro "2-Campo"; LOTE.TRANSP = maior DATAE das caixas do lote). Se o lote nao tem TRANSP
      (ou a caixa nao tem LOTE), usa PRODUTO.DATAE da propria caixa.
      - PRODUTO (cacau seco): caixas ja aprontadas (DATAP valida) de lotes colhidos no periodo.
        A coluna DATAP passa a trazer a DATA DE CAMPO, e o PERIODON e calculado por ela, para o
        cliente agrupar por mes/ano pela data de campo sem mudar nada.
      - EMCURSO (quant=0 AND nquant<>0): lotes colhidos no periodo; DATAP = data de campo.
      - SETORES (ultimo result set) ganha a coluna MODODATA SO quando @MODODATA=1: eco para o
        cliente confirmar que o servidor aplicou o modo (SP/API antigas nao trazem a coluna).
  Qualquer outro valor (ou NULL) = 0.

Mudanca ADITIVA: parametro novo no fim com default; nenhuma coluna removida/reordenada.
Compativel com SQL Server 2014 (sem CREATE OR ALTER / STRING_AGG / TRIM). Rodar com sqlcmd -I.

ANTES DE APLICAR EM PRODUCAO (SRVDC1): conferir que a SP de la e a versao 2026-06-24
(tem a coluna totProdVir_TIPO1), pois este ALTER substitui o corpo inteiro.
DEPOIS DA SP: a API (Core/StoreProcedures.cs, chave "334") precisa listar @mododata para repassar
o modo; sem isso o modo campo e ignorado e o app avisa (nao ha coluna MODODATA no eco).
*/

-- Garante o contexto de banco correto (SAFRACACAU_V3 so existe em MLIBANIODADOS).
-- Sem isto, rodar conectado a outro DB (ex. master) da Msg 2812 'nao foi possivel encontrar o procedimento'.
USE MLIBANIODADOS;
GO

ALTER PROCEDURE [dbo].[SAFRACACAU_V3] @dataDe date, @dataAte date, @nperiodo int,@PROD NCHAR(3) = '  1'
	, @MODODATA int = 0  -- 2026-12-07: 0 = data de apronte (padrao, igual a antes); 1 = data de campo (LOTE.TRANSP)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	SET LANGUAGE us_english;






/*  DECLARE @dataDe date, @dataAte date, @nperiodo int,@PROD NCHAR(3) = '  1';
   SET @dataDe='2019-04-01';
	SET @dataAte = '2020-02-29';
	SET @nperiodo = 5;*/

	DECLARE @literal as varchar(max);
    DECLARE @loopperido as integer;
	DECLARE @dataInicio as date;
	DECLARE @dataFim as date, @primeiraData date;
	SET @loopperido = 0;
	SET @dataInicio = @dataDe;
    SET @dataFim = @dataAte;
	SET @primeiraData = DATEADD(yy,@nperiodo*-1,@dataDe);

	DECLARE @CONDICAOPERIODO NVARCHAR(4000) = '';
	DECLARE @TABELAPERIODO TABLE( DATAINI date, DATAFIM date , nperiodo int);
	DECLARE @AnoBisexto int = 0;

	-- 2026-12-07: coluna/expressao de data que define o periodo (ver cabecalho).
	-- Em modo apronte os valores abaixo reproduzem EXATAMENTE o texto de antes ('DATAP', 'DATAE', 'produto.DATAE').
	IF (@MODODATA IS NULL) OR (@MODODATA <> 1) SET @MODODATA = 0;
	DECLARE @CAMPO_EMCURSO NVARCHAR(400) = 'IIF((lote.TRANSP IS NULL) OR (lote.TRANSP < ''1900-01-01''), produto.DATAE, lote.TRANSP)';
	DECLARE @COLPERIODO NVARCHAR(400) = 'DATAP';               -- filtro do result set PRODUTO (so apronte)
	DECLARE @COLPERIODO_EC NVARCHAR(400) = 'DATAE';            -- filtro do result set EMCURSO
	DECLARE @COLDATA_EC NVARCHAR(400) = 'produto.DATAE';       -- data devolvida/agrupada no EMCURSO
	-- modo campo, result set PRODUTO: periodo sobre a data de campo do LOTE (lc.TRANSP) e, para caixa sem
	-- lote com TRANSP, sobre a DATAE da caixa. Duas condicoes separadas para o SQL filtrar os lotes ANTES
	-- de juntar com as caixas (a versao com IIF juntava as ~150 mil caixas e so depois filtrava: plano
	-- paralelo pedindo ~27 MB de memoria, que esperava na fila quando o servidor estava sem memoria).
	DECLARE @CONDLOTE NVARCHAR(4000) = '';
	DECLARE @CONDCAIXA NVARCHAR(4000) = '';
	IF (@MODODATA = 1)
	BEGIN
		SET @COLPERIODO_EC = @CAMPO_EMCURSO;
		SET @COLDATA_EC = @CAMPO_EMCURSO;
	END

	WHILE (@nperiodo > @loopperido)
	BEGIN
	   SET @CONDICAOPERIODO = @CONDICAOPERIODO +
	   ' (' + @COLPERIODO + ' Between '''+CAST(@dataInicio as NVARCHAR(12))+''' and '''+
           CAST(@dataFim as NVARCHAR(12))+''' ) ';
	   IF (@MODODATA = 1)
	   BEGIN
	      SET @CONDLOTE = @CONDLOTE + IIF(@CONDLOTE = '', '', ' OR ') +
	         ' (lc.TRANSP Between '''+CAST(@dataInicio as NVARCHAR(12))+''' and '''+CAST(@dataFim as NVARCHAR(12))+''' ) ';
	      SET @CONDCAIXA = @CONDCAIXA + IIF(@CONDCAIXA = '', '', ' OR ') +
	         ' (produto.DATAE Between '''+CAST(@dataInicio as NVARCHAR(12))+''' and '''+CAST(@dataFim as NVARCHAR(12))+''' ) ';
	   END
       SET @loopperido = @loopperido+1;
	   INSERT INTO @TABELAPERIODO (DATAINI, DATAFIM, nperiodo)
	   VALUES ( @dataInicio, @dataFim, @loopperido)

	   if (@nperiodo > @loopperido)
	   BEGIN
	       SET @CONDICAOPERIODO = @CONDICAOPERIODO+' OR ';
		    SET @dataInicio =  DATEADD(yy,-1,@dataInicio)
			--CONVERT(date,CONVERT(VARCHAR(4), YEAR(@dataInicio)-1)+'-'+
		     --  CONVERT(VARCHAR(2), MONTH(@dataInicio) )+'-'+CONVERT(VARCHAR(2), DAY(@dataInicio) ) );

            SET @dataFim = DATEADD(yy,-1,@dataFIm)
			--CONVERT(date,CONVERT(VARCHAR(4), YEAR(@dataFim)-1)+'-'+
		    -- CONVERT(VARCHAR(2), MONTH(@dataFim))+'-'+CONVERT(VARCHAR(2), DAY(@dataFim)));
	   END;
	END

--	DECLARE @ANO nchar(4) = CONVERT(nCHAR(4),CAST(YEAR(@primeiraData)));
	IF (@MODODATA = 1)
	-- data de CAMPO: so cacau ja aprontado (DATAP valida; o que esta em secagem vem no EMCURSO),
	-- de lotes colhidos no periodo. DATAP devolvida = data de campo. LOTE agrupado pela chave (MAX):
	-- 1 linha por caixa mesmo se LOTE tiver chave repetida (nao multiplica a producao).
	-- Parte 1: caixas de lote com TRANSP valida (>= 1900) no periodo -> data = TRANSP do lote.
	-- Parte 2: caixas sem lote com TRANSP valida (sem LOTE, ou TRANSP nula) -> data = DATAE da caixa.
	-- As duas partes nao se sobrepoem; juntas dao o mesmo que IIF(TRANSP valida, TRANSP, DATAE).
	-- RTRIM(LTRIM()) = o mesmo que dbo.AllTrim, sem o custo da UDF por linha.
	SET @literal =
	'Select produto.Setor,produto.safra,produto.lote ,produto.gleba, produto.Qua, lc.TRANSP as DATAP,produto.tipoprod, '
     +' produto.quant_fr, produto.quant_ri, produto.quant_pa, produto.nquant, produto.aprove, produto.desaprove, produto.bom, produto.peq, produto.po, produto.mofo, 0 as periodoN, '
	 +' fil.Filtro FROM (SELECT l.lote, l.setor, l.safra, l.prod, MAX(ISNULL(l.TRANSP, ''1899-12-30'')) AS TRANSP FROM LOTE l '
	 + 'WHERE (l.prod = '''+@PROD+''') GROUP BY l.lote, l.setor, l.safra, l.prod) lc '
	 + 'JOIN Produto ON (lc.lote = produto.lote) and (lc.setor = produto.setor) and (lc.safra = produto.safra) and (lc.prod = produto.prod) '
	 + 'LEFT JOIN QUADRAFILTRO fil ON (PRODUTO.QUA = fil.QUADRA) '
	 + 'Where (lc.TRANSP >= ''1900-01-01'') and ( ' + @CONDLOTE + ' ) '
	 + 'and (Produto.PROD = '''+@PROD+''' ) and (RTRIM(LTRIM(produto.setor)) <> '''') and (produto.DATAP > ''1900-01-01'') '
	 + 'UNION ALL '
	 + 'Select produto.Setor,produto.safra,produto.lote ,produto.gleba, produto.Qua, produto.DATAE as DATAP,produto.tipoprod, '
	 +' produto.quant_fr, produto.quant_ri, produto.quant_pa, produto.nquant, produto.aprove, produto.desaprove, produto.bom, produto.peq, produto.po, produto.mofo, 0 as periodoN, '
	 +' fil.Filtro FROM Produto '
	 + 'LEFT JOIN QUADRAFILTRO fil ON (PRODUTO.QUA = fil.QUADRA) '
	 + 'Where (Produto.PROD = '''+@PROD+''' ) and (RTRIM(LTRIM(produto.setor)) <> '''') and (produto.DATAP > ''1900-01-01'') and ( ' + @CONDCAIXA + ' ) '
	 + 'and NOT EXISTS (SELECT 1 FROM LOTE l2 WHERE (l2.lote = produto.lote) and (l2.setor = produto.setor) '
	 + 'and (l2.safra = produto.safra) and (l2.prod = produto.prod) and (l2.TRANSP >= ''1900-01-01'')) '
	 + 'order by Setor, Qua OPTION (MAXDOP 1)';
	ELSE
	SET @literal =
	'Select produto.Setor,produto.safra,produto.lote ,produto.gleba, produto.Qua,  DATAP,produto.tipoprod, '

     +' quant_fr, quant_ri, quant_pa, nquant, aprove, desaprove, bom, peq, po, mofo, 0 as periodoN, '
	 +' fil.Filtro FROM Produto '+
	 + 'LEFT JOIN QUADRAFILTRO fil ON (PRODUTO.QUA = fil.QUADRA) '
	 +' Where '
           + '   (Produto.PROD = '''+@PROD+''' ) and (dbo.alltrim(produto.setor) <> '''')    and ( '
		+	@CONDICAOPERIODO
		+	' )  order by produto.setor,produto.qua';
 --  SELECT @LITERAL
  DECLARE @PRODUCAO TABLE( setor nchar(2) null,  safra nchar(4) null, lote nchar(3) null, gleba nchar(4) null, qua nchar(3) null, DATAP date null,
    tipoprod numeric(19,4) null, quant_fr NUMERIC(19,4) null, quant_ri NUMERIC(19,4) null, quant_pa Numeric(19,4) null
	, nquant NUMERIC(19,4) null, aprove NUMERIC(19,4) null, desaprove Numeric(19,4) null
	, bom NUMERIC(19,4) null, peq NUMERIC(19,4) null, po Numeric(19,4) null
	, mofo NUMERIC(19,4) null, PeriodoN int null, filtro int null);

  INSERT INTO @PRODUCAO
  EXEC (@literal)




  UPDATE @PRODUCAO
  SET SETOR = ' 2'
	WHERE SETOR = ' 1';


  IF NOT EXISTS(SELECT SETOR FROM @PRODUCAO)
  BEGIN
     insert  @PRODUCAO (SETOR) VALUES('');
  END

  SELECT setor ,  safra , lote , gleba , qua , DATAP ,
    tipoprod , quant_fr , quant_ri , quant_pa
	, nquant , aprove , desaprove
	, bom , peq , po
	, mofo
	,  (SELECT nperiodo FROM @TABELAPERIODO WHERE (DATAP BETWEEN DATAINI and DATAFIM)) as PERIODON
	, filtro  FROM @PRODUCAO



----------------------- PRODUCAO EM CURSO ------------------------------------------
SET @CONDICAOPERIODO = '';
SET @dataInicio = @dataDe;
    SET @dataFim = @dataAte;


SET @nperiodo = 1;
    SET  @loopperido = 0
	WHILE (@nperiodo > @loopperido)
	BEGIN
	   SET @CONDICAOPERIODO = @CONDICAOPERIODO +
	   ' (' + @COLPERIODO_EC + ' Between '''+CAST(@dataInicio as NVARCHAR(12))+''' and '''+
           CAST(@dataFim as NVARCHAR(12))+''' ) ';
       SET @loopperido = @loopperido+1;

	END

	DECLARE @CONVERSAO NCHAR(2) = '30'; -- conversao caixa por KILO
    SET @literal = 'SELECT Produto.setor, Produto.qua, ' + @COLDATA_EC + ' as DATAP,  SUM(iif((lote.tipoprod = 0),(Produto.nquant * ' + @CONVERSAO + ') ,0)) AS totProdVir,'
                      +' SUM(iif((lote.tipoprod = 1),(Produto.nquant * ' + @CONVERSAO + ') ,0)) AS totProdVir_FINO,'
                      +'SUM(iif((lote.tipoprod = 11),Produto.nquant * ' + @CONVERSAO +  ' ,0)) AS totProdVir_DALTON'
                       +' ,fil.Filtro'
                      +',SUM(iif((lote.tipoprod = 31),Produto.nquant * ' + @CONVERSAO +  ' ,0)) AS totProdVir_TIPO1'
                       +' FROM Produto '
					   + 'LEFT JOIN QUADRAFILTRO fil ON (PRODUTO.QUA = fil.QUADRA) , LOTE '
         +' WHERE  (produto.lote = lote.lote) and (produto.setor = lote.setor) and (produto.safra = lote.safra) and (produto.prod = lote.prod) and '
         +' (Produto.prod = '''+@PROD+''') AND ('
		 +	@CONDICAOPERIODO
		 + ') AND (Produto.quant = 0) AND (Produto.nquant <> 0) '
          + ' AND (Produto.qua <> '''') '
		  + ' group by produto.setor,produto.Qua,' + @COLDATA_EC + ', fil.Filtro order by produto.setor,produto.qua' ;
    --SELECT @literal


	DECLARE @PRODUCAOCURSO TABLE( setor nchar(2) null, qua nchar(3) null, DATAP date null,
    totProdVir numeric(19,4) null, totProdVir_FINO NUMERIC(19,4) null, totProdVir_DALTON NUMERIC(19,4) null
	,  filtro int null
	, totProdVir_TIPO1 NUMERIC(19,4) null);


  INSERT INTO @PRODUCAOCURSO
  EXEC(@literal)

  UPDATE @PRODUCAOCURSO
  SET SETOR = ' 2'
	WHERE SETOR = ' 1';


  IF NOT EXISTS(SELECT SETOR FROM @PRODUCAOCURSO)
  BEGIN
     insert  @PRODUCAOCURSO (SETOR) VALUES('');
  END
  SELECT * FROM @PRODUCAOCURSO



 -- AREAS

  DECLARE @AREASVIRTUAL TABLE
   (
      SETOR nchar(2) ,   GLEBA nchar(4), QUADRA nchar(3), totarea numeric(18,4),
	  filtro int
   )
   INSERT INTO  @AREASVIRTUAL
  select setores.cod as Setor,glebas.cod as Gleba,quadras.qua as Quadra,  ( (ar.ha *10000)+(ar.air * 100)+ar.cent)/10000 as totarea
             ,fil.FIltro
               FROM QUADRAS
               left join Glebas on (glebas.cod = quadras.gleba)
                left join setores on (setores.cod = glebas.setor)
                left join areas ar on (quadras.qua = ar.qua)
				 left join QUADRAFILTRO fil on (quadras.qua = fil.QUADRA)
               where (quadras.fim is NULL) and (glebas.fim is NULL) and
               (setores.fim is NULL)  and (quadras.qua != '')

	UPDATE @AREASVIRTUAL
	SET SETOR = ' 2'
	WHERE SETOR = ' 1';
SELECT * FROM  @AREASVIRTUAL



---  CADCULTURA (AS VARIEDADES ANTES DAS REFORMAS ) -- PRECISO REVER PARA AS NOVAS VARIEDADES E O BANCO DE DADOS PLANTAS


       select distinct cultura.cod CULTURA,IIF(varied.cod IS NULL,'   ',varied.cod)  VARIEDADE,
            cultura.descri CULT_DESC,varied.descri VAR_DESC,cultura.inicio_pro
          INICIO_PRO,varied.clonal clonal from Cultura left join
               Varied on (cultura.cod = varied.cultura)





----- PLANTIO (DEPRECATED)


    select qua,cultura,variedade,data_plant,tipomov,sum(quant) as totplantio ,fil.FILTRO from plantio
	 left join QUADRAFILTRO fil on (plantio.qua = fil.QUADRA)
               group by qua,fil.FILTRO,cultura,variedade,data_plant,tipomov



DECLARE @AREAQUADRA TABLE
   (
      SETOR nchar(2) ,  QUADRA nchar(3), GLEBA nchar(4), totarea numeric(18,4),
	   totplantio int,
	  novas int, adultas int , filtro int
   )
INSERT INTO @AREAQUADRA

SELECT    pl.SETOR  ,  pl.QUADRA , QUADRAS.GLEBA , pl.area,
	   pl.PLANTASESCOLHA ,
	  pl.novas , pl.adultas  , filtro
	  FROM [dbo].[PLANTIO_TABELA] pl
	  LEFT JOIN QUADRAS ON (QUADRAS.QUA = pl.QUADRA)
	  left join QUADRAFILTRO fil on (quadras.qua = fil.QUADRA)
       where (quadras.fim is null)  and
               (quadras.qua != '')
			   and pl.QUADRA <> ''

UPDATE
     @AREAQUADRA
SET
    SETOR = ' 2'
FROM
      @AREAQUADRA WHERE (SETOR = ' 1')


SELECT QUADRA, ISNULL(totarea,0) totarea , ISNULL(totplantio,0) totplantio, ISNULL(novas,0) novas, ISNULL(adultas,0) adultas, filtro FROM @AREAQUADRA


-- SELECTS ACRESCIDAS EM MARCO DE 2020 para atender alteracoes em AcessoSQLSPLIB, DLL do VISUAL "PrjSafraCacau_NOVO"
 -- PegTipoProd()
   Select DISTINCT COD,PROD,DESCRICAO,CATEGORIA,GRUPO from TIPOPROD ORDER BY DESCRICAO;

   -- 2026-12-07: em modo campo, eco MODODATA no fim (o cliente confere que o servidor aplicou o modo).
   IF (@MODODATA = 1)
      SELECT COD, DESCRI as DESCRICAO, @MODODATA AS MODODATA FROM SETORES
   ELSE
      SELECT COD, DESCRI as DESCRICAO  FROM  SETORES










END;
GO
