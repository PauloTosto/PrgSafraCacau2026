
/*
TRAZ OS ARQUIVOS
--PRODUTO
-- PRODUCAOEMCURSO
--AREA QUADRAS

-- CADASTRO CULTURA e PLANTIO (OLDFASHION) 
--
*/

-- Garante o contexto de banco correto (SAFRACACAU_V3 so existe em MLIBANIODADOS).
-- Sem isto, rodar conectado a outro DB (ex. master) da Msg 2812 'nao foi possivel encontrar o procedimento'.
USE MLIBANIODADOS;
GO

-- 2026-06-24: adiciona coluna totProdVir_TIPO1 (em-curso TIPO1 cod 31), espelhando totProdVir_FINO/DALTON.
-- Mudanca ADITIVA e SEGURA: coluna no FIM do result set EMCURSO (apos 'filtro'), nao reordena colunas
-- existentes -> consumidores por ordinal (ADO/Delphi) ou por nome (API/C#) nao quebram.
ALTER PROCEDURE [dbo].[SAFRACACAU_V3] @dataDe date, @dataAte date, @nperiodo int,@PROD NCHAR(3) = '  1'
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

	WHILE (@nperiodo > @loopperido)
	BEGIN
	   SET @CONDICAOPERIODO = @CONDICAOPERIODO +
	   ' (DATAP Between '''+CAST(@dataInicio as NVARCHAR(12))+''' and '''+
           CAST(@dataFim as NVARCHAR(12))+''' ) '; 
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
	   ' (DATAE Between '''+CAST(@dataInicio as NVARCHAR(12))+''' and '''+
           CAST(@dataFim as NVARCHAR(12))+''' ) '; 
       SET @loopperido = @loopperido+1;
	  
	END

	DECLARE @CONVERSAO NCHAR(2) = '30'; -- conversao caixa por KILO 
    SET @literal = 'SELECT Produto.setor, Produto.qua, produto.DATAE as DATAP,  SUM(iif((lote.tipoprod = 0),(Produto.nquant * ' + @CONVERSAO + ') ,0)) AS totProdVir,'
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
		  + ' group by produto.setor,produto.Qua,produto.DATAE, fil.Filtro order by produto.setor,produto.qua' ;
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


-- SELECTS ACRESCIDAS EM MAR�O DE 2020 para atender altera�oes em AcessoSQLSPLIB, DLL do VISUAL "PrjSafraCacau_NOVO"
 -- PegTipoProd()
   Select DISTINCT COD,PROD,DESCRICAO,CATEGORIA,GRUPO from TIPOPROD ORDER BY DESCRICAO;
       
   SELECT COD, DESCRI as DESCRICAO  FROM  SETORES 










END;
      
	     --   strinicio = Periodos[Periodos.FrequenciaCount - 1].Inicio.ToShortDateString();
          --  strfim = Periodos[0].Fim.ToShortDateString();

    
          /*  montestr = " ( ";
            for (int i = 0; i < Periodos.FrequenciaCount; i++)
            {

                strinicio = Periodos[i].Inicio.ToShortDateString();
                strfim = Periodos[i].Fim.ToShortDateString();
                
                montestr = montestr + " ( DATAP BETWEEN dbo.CTOD('" + strinicio + "') and dbo.CTOD('" + strfim + "') ) ";
                if (i < (Periodos.FrequenciaCount - 1))
                    montestr = montestr + " OR ";
            }
            montestr = montestr + " ) ";*/

           /* strSql = strSql + montestr;

            Thread.CurrentThread.CurrentCulture = currentCulture;


            if (fFiltroSetor != "")
            {
                strSql = strSql +
                " and ( Produto.setor = '" + fFiltroSetor + "' ) ";


            }
            else
                if (fFiltroQuadra != "")
            {
                strSql = strSql + " and ( Produto.Qua = '" + fFiltroQuadra + "' )";

            }

            //group by produto.setor,produto.safra,produto.lote,produto.gleba,produto.qua,produto.DATAP
            strSql = strSql + "  order by produto.setor,produto.qua"; //,  
			*/
