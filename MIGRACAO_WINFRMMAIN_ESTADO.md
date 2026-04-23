# 🚧 MIGRAÇÃO EM ANDAMENTO: WinFrmMain.cs

**Status:** COMMIT 1/10 - Em Progresso  
**Tempo:** 00:05 / ~1h30  
**Branch:** test/livechartcore-poc

---

## ✅ COMMIT 1: Imports e lstGraphicos - PARCIAL

### Feito:
- ✅ Imports atualizados para LiveChartsCore 2.0
- ✅ Tipo de `lstGraphicos` mudado
- ⚠️ **NÃO COMPILA AINDA** (esperado - fase incremental)

### Próximos Passos (Commit 2):
- [ ] Atualizar método `ConstruaGraficos()`
- [ ] Trocar criação de gráficos
- [ ] Remover casts para LiveCharts.WinForms

### Erros Atuais (34):
- Todos os casts `(lstGraphicos[x] as LiveCharts.WinForms.CartesianChart)` 
- Serão corrigidos nos próximos commits

---

## 📊 Progresso Commits

```
[✅] Commit 1: Imports e tipo (PARCIAL - não compila)
[ ] Commit 2: ConstruaGraficos básico
[ ] Commit 3: ReconstruaGraficos0
[ ] Commit 4: ReconstruaGraficos1  
[ ] Commit 5: SeriesV2 (v1)
[ ] Commit 6: SeriesV2 completo
────── PAUSA OPCIONAL ──────
[ ] Commit 7: MenuItem4_Click
[ ] Commit 8: menuItem_Kilo_Click
[ ] Commit 9: menuItem_Arroba_Click
[ ] Commit 10: Testes finais
```

---

## 🔧 Arquivos Modificados

- `PrjSafraCacau_NOVO/WinFrmMain.cs` (em migração)

---

## 📝 Notas

- CustomSeriesViewModel comentado (relacionado a WPF)
- Imports mantêm LiveCharts v0 para compatibilidade
- lstGraphicos agora é LiveChartsCore.SkiaSharpView.WinForms.CartesianChart

---

**Última Atualização:** $(Get-Date -Format "HH:mm:ss")  
**Próximo Commit:** Atualizar ConstruaGraficos()
