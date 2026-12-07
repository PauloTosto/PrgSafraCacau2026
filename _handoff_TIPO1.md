# Handoff — TIPO1 (cód 31) no PrgSafraCacau2026

_Gerado em 2026-06-24, após a correção do bug de `TIPOPROD` no ProducaoApp._

## Contexto

Numa sessão do **ProducaoApp** corrigimos um bug que **bloqueava o TIPO1 no safra**: o
apontamento das caixas (`InserirMovimentoProduto`) **não gravava `TIPOPROD`** na linha do
`produto` — o movimento ficava sem tipo. Agora grava o tipo do lote desde o apontamento,
igual Fino/Dalton. Há também uma **query de backfill** que seta `produto.TIPOPROD = 31`
para os lotes tipo 31 já existentes.

Memórias relacionadas (perfil do Claude):
- `project_producaoapp_emulacao` — o fix + a query de backfill.
- `project_prgsafracacau2026` — status da implementação do TIPO1 no safra (frentes A/B).

## Pré-requisito de DADOS (antes de testar)

Confirme que **existem linhas em `dbo.PRODUTO` com `TIPOPROD = 31`** (via backfill rodado
e/ou um lote tipo 31 já graduado). Sem dado 31, a coluna do TIPO1 sai **zerada** — não é
bug do safra, é falta de dado.

Onde o tipo vive em cada fase (é o ponto onde os dois mundos se encontram):
- **Em curso** (in natura, `quant=0 AND nquant<>0`): `lote.tipoprod`  → frente B
- **Graduado** (BOM/MOFO preenchidos): `produto.tipoprod`           → frente A

## Modelo (FINO/DALTON/TIPO1 são gêmeos)

| Tipo | Caixas → produto | Triagem | KG líquido |
|---|---|---|---|
| FINO (1)   | NQUANT + TIPOPROD | 4 abas (Entrada→Aprove→Catagem→Descarte) | **BOM − MOFO** |
| DALTON (11)| NQUANT + TIPOPROD | 4 abas | **BOM − MOFO** |
| TIPO1 (31) | NQUANT + TIPOPROD | 4 abas | **BOM − MOFO** |
| BULK (0)   | NQUANT + TIPOPROD | Entrada + Catagem(pó) | QUANT_FR − PO |

Diferença FINO×TIPO1 = só o código (1 vs 31) e o roteamento do desaprovado (vendável/pó/quebra).

## Pendências (frentes A e B já codadas, build OK no dev)

1. **API :5000 `/api/ComparaSafra`** precisa serializar o campo novo `TotProdVir_TIPO1`
   (rebuild com o `AcessoSqlSPLib` novo, ou ajustar o mapeamento próprio).
2. **Deploy da SP `SAFRACACAU_V3`** em produção (SQL Server 2014; script aditivo pronto em
   `db_migrations/2026-06-24_SAFRACACAU_V3_add_TIPO1.sql`).
3. **Teste E2E** com um lote tipo 31 real (graduado → frente A; em natura → frente B),
   **depois** do backfill aplicado.

## Ordem recomendada

**Dado primeiro** (backfill + um lote 31 graduado) → **API/SP** (itens 1 e 2) → **E2E** (item 3).
Testar a visualização sem dado 31 só mostra zero e confunde.

## Lembretes

- **Republicar o ProducaoApp** antes de qualquer teste — o fix do `TIPOPROD` só vale no binário republicado.
- A tabela `TIPOPROD` é Delphi-bound: alterar **dados**, nunca estrutura.
- Mudanças em SP/contrato da API :5000 são **compartilhadas** → só aditivas (append no fim, nunca remover/reordenar).

## Query de backfill (rodar no SQL, com PREVIEW + backup)

```sql
-- (opcional) snapshot antes:
-- SELECT * INTO PRODUTO_BKP_20260624 FROM PRODUTO;

-- (A) PREVIEW:
SELECT p.ID, LTRIM(RTRIM(p.PROD)) PROD, LTRIM(RTRIM(p.SAFRA)) SAFRA,
       LTRIM(RTRIM(p.LOTE)) LOTE, LTRIM(RTRIM(p.SETOR)) SETOR,
       p.TIPO, p.NQUANT, p.QUANT, p.TIPOPROD AS TIPOPROD_ATUAL
FROM PRODUTO p
JOIN LOTE l
  ON LTRIM(RTRIM(l.PROD))  = LTRIM(RTRIM(p.PROD))
 AND LTRIM(RTRIM(l.SAFRA)) = LTRIM(RTRIM(p.SAFRA))
 AND LTRIM(RTRIM(l.LOTE))  = LTRIM(RTRIM(p.LOTE))
 AND LTRIM(RTRIM(l.SETOR)) = LTRIM(RTRIM(p.SETOR))
WHERE l.TIPOPROD = 31
  AND (p.TIPOPROD IS NULL OR p.TIPOPROD <> 31);

-- (B) UPDATE (após validar o preview):
UPDATE p
   SET p.TIPOPROD = 31
FROM PRODUTO p
JOIN LOTE l
  ON LTRIM(RTRIM(l.PROD))  = LTRIM(RTRIM(p.PROD))
 AND LTRIM(RTRIM(l.SAFRA)) = LTRIM(RTRIM(p.SAFRA))
 AND LTRIM(RTRIM(l.LOTE))  = LTRIM(RTRIM(p.LOTE))
 AND LTRIM(RTRIM(l.SETOR)) = LTRIM(RTRIM(p.SETOR))
WHERE l.TIPOPROD = 31
  AND (p.TIPOPROD IS NULL OR p.TIPOPROD <> 31);
```
