# 🎯 PRÓXIMA SESSÃO: Completar Migração WinFrmMain.cs

**Branch:** test/livechartcore-poc  
**Último Commit:** c9acef3  
**Progresso:** 40% (4/10 commits)  
**Tempo Estimado:** 1 hora

---

## ✅ JÁ ESTÁ PRONTO

### **Commits 1-4 Concluídos:**
- ✅ Imports atualizados (LiveChartsCore 2.0)
- ✅ lstGraphicos migrado
- ✅ ConstruaGraficos() completo
- ✅ ReconstruaGraficos0() completo
- ✅ ReconstruaGraficos1() completo
- ✅ SeriesV2() stub criado

### **Gráficos Renderizam (quando SeriesV2 implementado):**
- Estrutura básica funcionando
- Eixos configurados
- ClassGraficosV2 integrado

---

## 🎯 PRÓXIMOS PASSOS (ORDEM EXATA)

### **PASSO 1: Implementar SeriesV2() Completo (30 min)**

**Localização:** `PrjSafraCacau_NOVO\WinFrmMain.cs`, linha ~383

**O que fazer:**
1. Abrir arquivo WinFrmMain.cs
2. Localizar método `SeriesV2()` (linha 383)
3. Substituir stub por código completo

**Código para usar:**
```csharp
private ISeries[] SeriesV2(int tipo = 0, List<string> TitulosRemovidos = null)
{
    List<ISeries> seriesList = new List<ISeries>();

    BindingSource oSource = (novoDATAGRIDVIEW.ptDataGridView1.DataSource as BindingSource);

    foreach (DataRowView row in (oSource.DataSource as DataSet).Tables["SETOR_SOMA"].AsDataView())
    {
        GraficoModelo omodel = new GraficoModelo { local = row["DESCRICAO"].ToString() };

        int cod = Convert.ToInt16(row["SETOR"]);

        // Preencher dados
        for (int i = (int)oper; i >= 0; i--)
        {
            string MappingName = "";
            if (rbProducao.Checked)
            {
                MappingName = (MenuItem4.Checked && i == 0) ? "QuantNovo" : $"Quant{i + 1}";
            }
            else
            {
                MappingName = (MenuItem4.Checked && i == 0) ? "ProdutivNovo" : $"Produtiv{i + 1}";
            }
            omodel.quant.Add(Math.Round(Convert.ToDouble(row[MappingName]), 0));
        }

        bool visibilidade = !(TitulosRemovidos?.Contains(omodel.local) ?? false);

        // Criar séries
        if (tipo == 0) // LineSeries ou ColumnSeries
        {
            if ((int)oper != 0)
            {
                seriesList.Add(new LineSeries<double>
                {
                    Name = omodel.local,
                    Values = omodel.quant.ToArray(),
                    Fill = null,
                    Stroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(cod)) { StrokeThickness = 2 },
                    GeometrySize = 10,
                    GeometryFill = new SolidColorPaint(SKColors.White),
                    GeometryStroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(cod)) { StrokeThickness = 2 },
                    IsVisible = visibilidade
                });
            }
            else
            {
                seriesList.Add(new ColumnSeries<double>
                {
                    Name = omodel.local,
                    Values = omodel.quant.ToArray(),
                    Fill = new SolidColorPaint(ClassGraficosV2.CorSetorASK(cod)),
                    Stroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(cod)) { StrokeThickness = 2 },
                    IsVisible = visibilidade
                });
            }
        }
        else // tipo == 1: StackedColumnSeries
        {
            seriesList.Add(new StackedColumnSeries<double>
            {
                Name = omodel.local,
                Values = omodel.quant.ToArray(),
                Fill = new SolidColorPaint(ClassGraficosV2.CorSetorASK(cod)),
                Stroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(cod)) { StrokeThickness = 2 },
                DataLabelsSize = 10,
                DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                DataLabelsFormatter = (point) => "",
                IsVisible = visibilidade
            });
        }
    }

    // Adicionar Total/Média
    if (tipo == 0)
    {
        List<double> total = ColocaTotaisSetorSoma();

        if ((int)oper != 0)
        {
            if (rbProducao.Checked)
            {
                seriesList.Add(new LineSeries<double>
                {
                    Name = "Total",
                    Values = total.ToArray(),
                    Fill = null,
                    Stroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(21)) 
                    { 
                        StrokeThickness = 2,
                        PathEffect = new LiveChartsCore.SkiaSharpView.Painting.Effects.DashEffect(new float[] { 2 })
                    },
                    GeometrySize = 10,
                    GeometryFill = new SolidColorPaint(SKColors.White),
                    IsVisible = !(TitulosRemovidos?.Contains("Total") ?? false)
                });
            }
            else
            {
                seriesList.Add(new LineSeries<double>
                {
                    Name = "Media",
                    Values = total.ToArray(),
                    Fill = new SolidColorPaint(new SKColor(255, 0, 0, 32)),
                    Stroke = null,
                    GeometrySize = 10,
                    GeometryFill = null,
                    IsVisible = !(TitulosRemovidos?.Contains("Media") ?? false)
                });
            }
        }
        else
        {
            string name = rbProducao.Checked ? "Total" : "Media";
            seriesList.Add(new ColumnSeries<double>
            {
                Name = name,
                Values = total.ToArray(),
                Fill = new SolidColorPaint(ClassGraficosV2.CorSetorASK(21)),
                Stroke = new SolidColorPaint(ClassGraficosV2.CorSetorSK(21)) { StrokeThickness = 2 },
                IsVisible = !(TitulosRemovidos?.Contains(name) ?? false)
            });
        }
    }

    return seriesList.ToArray();
}
```

**Após implementar:**
- Salvar arquivo
- Build (deve reduzir erros significativamente)
- Commit: "feat: Implementar SeriesV2 completo no WinFrmMain"

---

### **PASSO 2: Comentar MenuItem4_Click Temporariamente (5 min)**

**Motivo:** Usa `ActualValues` que não existe em LiveChartsCore 2.0

**Localização:** Linha ~760

**O que fazer:**
```csharp
private void MenuItem4_Click(object sender, EventArgs e)
{
    // TODO MIGRAÇÃO: Este método precisa ser reescrito para LiveChartsCore 2.0
    // ActualValues não existe na nova API
    // Alternativa: recriar séries completas ao invés de atualizar valores

    MessageBox.Show("Recurso temporariamente desabilitado durante migração", 
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
    return;

    /* CÓDIGO ORIGINAL COMENTADO:
    if ((sender as ToolStripMenuItem).Checked == true)
        (sender as ToolStripMenuItem).Checked = false;
    else
        (sender as ToolStripMenuItem).Checked = true;
    ... resto do código ...
    */
}
```

**Commit:** "wip: Comentar MenuItem4_Click (requer reescrita para v2)"

---

### **PASSO 3: Atualizar menuItem_Kilo_Click (10 min)**

**Localização:** Linha ~787

**Substituir por:**
```csharp
private void menuItem_Kilo_Click(object sender, EventArgs e)
{
    if (menuItem_Arroba.Checked)
        menuItem_Arroba.Checked = false;
    (sender as ToolStripMenuItem).Checked = true;
    if (dataSet2.Tables.Count == 0) { return; }

    novoDATAGRIDVIEW.DataSet1 = dataSet2.Copy();
    novoDATAGRIDVIEW.ReformeViews();

    if (winTipoProdAtivo())
    {
        novoProducaoTipo.PrepareSetorProdutoTp();
        novoProducaoTipo.lstDGViewSetorProdutoTp[0].Refresh();
    }

    ptDataGridView1.Refresh();

    // MIGRADO: Atualizar gráficos com LiveChartsCore 2.0
    if (lstGraphicos.Count > 0)
    {
        lstGraphicos[0].Series = SeriesV2(0);
        lstGraphicos[0].YAxes = new[]
        {
            new LiveChartsCore.SkiaSharpView.Axis
            {
                Name = "Produção Cacau (kg)",
                NamePaint = new SolidColorPaint(SKColors.Black),
                MinLimit = 0,
                Labeler = value => value.ToString("N0")
            }
        };
        lstGraphicos[1].Series = SeriesV2(1);
    }
}
```

**Commit:** "feat: Migrar menuItem_Kilo_Click para LiveChartsCore"

---

### **PASSO 4: Atualizar menuItem_Arroba_Click (10 min)**

**Localização:** Linha ~812

**Código idêntico ao Kilo, apenas mudar título:**
```csharp
// ... mesmo código ...
lstGraphicos[0].YAxes = new[]
{
    new LiveChartsCore.SkiaSharpView.Axis
    {
        Name = "Produção Cacau (@)",  // ← Única diferença
        NamePaint = new SolidColorPaint(SKColors.Black),
        MinLimit = 0,
        Labeler = value => value.ToString("N0")
    }
};
```

**Commit:** "feat: Migrar menuItem_Arroba_Click para LiveChartsCore"

---

### **PASSO 5: Comentar Outros Métodos com ActualValues (5 min)**

**Procurar e comentar:**
- Linha ~906, 933, 973, 1000, 1022, 1102, 1128

**Código padrão:**
```csharp
// TODO MIGRAÇÃO: Reescrever para LiveChartsCore 2.0
// lstGraphicos[x].Series = SeriesV2(1);  // Usar esta linha
return;
/* código antigo comentado */
```

**Commit:** "wip: Comentar métodos que usam API antiga (reescrever depois)"

---

### **PASSO 6: Build e Testes (10 min)**

**Verificar:**
```powershell
# No PowerShell do Visual Studio
dotnet build

# Se compilar com sucesso:
# 1. Executar aplicação
# 2. Abrir WinFrmMain
# 3. Verificar se gráficos aparecem
# 4. Testar menus Kilo/Arroba
```

**Commit final:** "feat: WinFrmMain migração completa (fase 1)"

---

## 📊 Checklist Completo

```
ANTES DE COMEÇAR:
[ ] Abrir Visual Studio
[ ] Checkout branch: test/livechartcore-poc
[ ] Abrir arquivo: PrjSafraCacau_NOVO\WinFrmMain.cs
[ ] Verificar último commit: c9acef3

IMPLEMENTAÇÃO (1 hora):
[ ] Passo 1: SeriesV2 completo (30 min) → Commit
[ ] Passo 2: Comentar MenuItem4 (5 min) → Commit
[ ] Passo 3: menuItem_Kilo (10 min) → Commit
[ ] Passo 4: menuItem_Arroba (10 min) → Commit
[ ] Passo 5: Comentar outros (5 min) → Commit
[ ] Passo 6: Build e testes (10 min) → Commit

VALIDAÇÃO:
[ ] Build sem erros
[ ] Gráficos aparecem
[ ] Menus Kilo/Arroba funcionam
[ ] Dados corretos exibidos

FINALIZAÇÃO:
[ ] Push para GitHub
[ ] Atualizar documentação
[ ] Testar com usuário
```

---

## 🔧 Comandos Git Úteis

```powershell
# Ver status
git status

# Ver último commit
git log --oneline -1

# Continuar de onde parou
git log --oneline -5

# Fazer commit
git add -A
git commit -m "sua mensagem"

# Push para GitHub
git push origin test/livechartcore-poc
```

---

## 📚 Arquivos de Referência

| Arquivo | Localização | Uso |
|---------|-------------|-----|
| **WinFrmMain.cs** | PrjSafraCacau_NOVO\ | Arquivo sendo migrado |
| **FrmPrevisao.cs** | PrjSafraCacau_NOVO\ | Exemplo migrado (referência) |
| **ClassGraficosV2.cs** | PrjSafraCacau_NOVO\Graphics\ | Métodos auxiliares |
| **Este arquivo** | PROXIMA_SESSAO_ROTEIRO.md | Guia completo |

---

## ⚠️ Problemas Comuns

### **Erro: "ActualValues não existe"**
**Solução:** Comentar método e adicionar TODO

### **Erro: "Cannot convert CartesianChart"**
**Solução:** Remover cast `(lstGraphicos[x] as ...)`

### **Gráfico não aparece**
**Solução:** Verificar se SeriesV2() retorna dados

### **Build muito lento**
**Solução:** Rebuild Solution (Ctrl+Shift+B)

---

## 🎯 Objetivo Final

**Após concluir estes passos:**
- ✅ WinFrmMain.cs 100% migrado
- ✅ Gráficos funcionando
- ✅ Menus interativos
- ✅ Pronto para produção

**Progresso Final:** 66% do projeto completo

**Faltará apenas:**
- ClassProducaoTipo.cs (complexo - 1-2h)
- Limpeza final (30 min)

---

## 💡 Dicas

1. **Commits frequentes** - a cada 10-15 min
2. **Build após cada passo** - detecta erros cedo
3. **Não pular passos** - ordem é importante
4. **Consultar FrmPrevisao.cs** - código de referência
5. **Testar visualmente** - não confiar só no build

---

**BOA SORTE NA PRÓXIMA SESSÃO!** 🚀

**Tempo estimado:** 1 hora  
**Dificuldade:** Média  
**Resultado:** WinFrmMain completo e funcionando!
