# Guia de Migração: LiveCharts v0 → LiveChartsCore 2.0

## 📋 Status da Migração

✅ **ClassGraficosV2.cs** - Criado e compilando com sucesso!

### Arquivos Migrados:
- ✅ `ClassGraficosV2.cs` - Métodos de construção de gráficos migrados

### Arquivos Pendentes de Migração:
- ⏳ `ClassGraficos.cs` - Mantido para compatibilidade (pode ser removido após testes)
- ⏳ `WinFrmMain.cs` - Atualizar chamadas
- ⏳ `ClassProducaoTipo.cs` - Atualizar chamadas

---

## 🔄 Como Usar o ClassGraficosV2

### ⚠️ IMPORTANTE: Mudança de Controle

**ANTES (LiveCharts v0):**
```csharp
using LiveCharts.WinForms;

// No form designer ou código:
private LiveCharts.WinForms.CartesianChart cartesianChart1;
```

**DEPOIS (LiveChartsCore 2.0):**
```csharp
using LiveChartsCore.SkiaSharpView.WinForms;

// No form designer ou código:
private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChart1;
```

---

## 📝 Exemplos de Migração

### 1. Gráfico Básico

#### ANTES (v0):
```csharp
using LiveCharts;
using LiveCharts.Wpf;
using LiveCharts.WinForms;

var series = new SeriesCollection
{
    new LineSeries
    {
        Title = "Produção 2024",
        Values = new ChartValues<double> { 100, 200, 150, 300 }
    }
};

ClassGraficos.ConstruaGrafico(cartesianChart1, 1, series);
```

#### DEPOIS (v2):
```csharp
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

var series = new ISeries[]
{
    new LineSeries<double>
    {
        Name = "Produção 2024",
        Values = new double[] { 100, 200, 150, 300 },
        Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 3 },
        Fill = null,
        GeometrySize = 15
    }
};

ClassGraficosV2.ConstruaGrafico(cartesianChart1, 1, series);
```

---

### 2. Gráfico de Colunas com Cores Personalizadas

#### ANTES (v0):
```csharp
var series = new SeriesCollection
{
    new ColumnSeries
    {
        Title = "Setor A",
        Values = new ChartValues<double> { 50, 80, 120 },
        Fill = ClassGraficos.CorSetor(2) // System.Windows.Media.Brush
    }
};
```

#### DEPOIS (v2):
```csharp
var series = new ISeries[]
{
    new ColumnSeries<double>
    {
        Name = "Setor A",
        Values = new double[] { 50, 80, 120 },
        Fill = new SolidColorPaint(ClassGraficosV2.CorSetorSK(2)) // SKColor
    }
};
```

---

### 3. Gráfico Misto (Linha + Coluna)

#### ANTES (v0):
```csharp
ClassGraficos.ConstruaGraficoMisto(
    cartesianChart1, 
    1, 
    dataView, 
    periodos, 
    PeriodosEnum.Anual
);
```

#### DEPOIS (v2):
```csharp
// Mesma chamada! A API foi mantida compatível
ClassGraficosV2.ConstruaGraficoMisto(
    cartesianChart1, 
    1, 
    dataView, 
    periodos, 
    PeriodosEnum.Anual
);
```

---

### 4. Gráfico Empilhado (Stacked)

#### ANTES (v0):
```csharp
var series = new SeriesCollection
{
    new StackedColumnSeries
    {
        Title = "Tipo A",
        Values = new ChartValues<double> { 10, 20, 30 },
        StackMode = StackMode.Values
    }
};
```

#### DEPOIS (v2):
```csharp
var series = new ISeries[]
{
    new StackedColumnSeries<double>
    {
        Name = "Tipo A",
        Values = new double[] { 10, 20, 30 }
        // StackMode não é necessário - é automático em StackedColumnSeries
    }
};

ClassGraficosV2.ConstruaGraficoStack(
    cartesianChart1, 
    1, 
    dataView, 
    periodos, 
    PeriodosEnum.Anual
);
```

---

### 5. Gráfico com Labels Customizados

#### ANTES (v0):
```csharp
cartesianChart.AxisX.Add(new Axis
{
    Title = "Anos",
    Labels = new[] { "2021", "2022", "2023", "2024" }
});
```

#### DEPOIS (v2):
```csharp
// Já configurado automaticamente no ClassGraficosV2
// Se precisar customizar:
cartesianChart.XAxes = new[]
{
    new Axis
    {
        Name = "Anos",
        Labels = new[] { "2021", "2022", "2023", "2024" },
        NamePaint = new SolidColorPaint(SKColors.Black),
        LabelsPaint = new SolidColorPaint(SKColors.Black)
    }
};
```

---

## 🎨 Conversão de Cores

### Métodos Auxiliares Disponíveis:

```csharp
// Converte automaticamente de System.Windows.Media.Color para SKColor
ClassGraficosV2.CorSetorSK(int cod)      // Cor por código de setor
ClassGraficosV2.CorEstagioSK(int cod)    // Cor por código de estágio
ClassGraficosV2.CorEstagioASK(int cod)   // Cor alternativa de estágio
ClassGraficosV2.CorSetorASK(int cod)     // Cor alternativa de setor
ClassGraficosV2.CorTipoProdSK(string cod) // Cor por tipo de produto
```

### Exemplo de Uso:
```csharp
var columnSeries = new ColumnSeries<double>
{
    Name = "Setor 2",
    Values = dados,
    Fill = new SolidColorPaint(ClassGraficosV2.CorSetorSK(2))
};
```

---

## 🔧 Mudanças no Windows Forms Designer

### Passo a Passo para Atualizar um Form:

1. **Abrir o Form.Designer.cs**
2. **Localizar:**
   ```csharp
   private LiveCharts.WinForms.CartesianChart cartesianChart1;
   ```
3. **Substituir por:**
   ```csharp
   private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChart1;
   ```
4. **No método InitializeComponent(), localizar:**
   ```csharp
   this.cartesianChart1 = new LiveCharts.WinForms.CartesianChart();
   ```
5. **Substituir por:**
   ```csharp
   this.cartesianChart1 = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
   ```

### ⚠️ NOTA:
- Você pode precisar recriar o controle no designer visual
- Ou editar manualmente o `.Designer.cs` e o `.resx`

---

## 📊 Principais Diferenças da API

| LiveCharts v0 | LiveChartsCore 2.0 | Observações |
|---------------|-------------------|-------------|
| `SeriesCollection` | `ISeries[]` | Array ao invés de coleção |
| `ChartValues<T>` | `List<T>` ou `T[]` | Arrays nativos do C# |
| `LineSeries` | `LineSeries<T>` | Genérico tipado |
| `ColumnSeries` | `ColumnSeries<T>` | Genérico tipado |
| `Title` (propriedade) | `Name` (propriedade) | Mudança de nome |
| `Values` (ChartValues) | `Values` (IEnumerable) | Mais flexível |
| `Fill` (Brush) | `Fill` (Paint) | SKPaint ao invés de WPF Brush |
| `Stroke` (Brush) | `Stroke` (Paint) | SKPaint ao invés de WPF Brush |
| `Foreground` | `Stroke` (para linhas) | Nomenclatura mais clara |
| `PointGeometrySize` | `GeometrySize` | Nome simplificado |
| `PointForeground` | `GeometryFill` | Nome mais claro |
| `Separator` | `SeparatorsPaint` | Agora é um Paint |
| `LegendLocation` | `LegendPosition` | Mudança de nome |
| `DefaultLegend` | (Configuração direta) | Sem controle customizado |

---

## 🧪 Testando a Migração

### Checklist de Testes:

- [ ] ✅ Gráficos renderizam corretamente
- [ ] ✅ Cores aplicadas conforme esperado
- [ ] ✅ Legendas aparecem no local correto
- [ ] ✅ Eixos formatados (números, percentuais)
- [ ] ✅ Tooltips funcionando
- [ ] ✅ Interatividade (zoom, pan) funciona
- [ ] ✅ Performance aceitável com dados reais
- [ ] ✅ Labels dos eixos corretos

### Exemplo de Teste Simples:

```csharp
// Crie um form de teste com um CartesianChart (v2)
var testSeries = new ISeries[]
{
    new LineSeries<double>
    {
        Name = "Teste",
        Values = new double[] { 1, 5, 3, 8, 4, 6 },
        Stroke = new SolidColorPaint(SKColors.Blue) { StrokeThickness = 3 }
    }
};

ClassGraficosV2.ConstruaGrafico(cartesianChart1, 1, testSeries);
```

---

## 🚀 Próximos Passos

1. **Criar um form de teste**
   - Adicionar `LiveChartsCore.SkiaSharpView.WinForms.CartesianChart`
   - Testar métodos do `ClassGraficosV2`

2. **Migrar um form real**
   - Começar com o form mais simples
   - Substituir controles
   - Atualizar chamadas para `ClassGraficosV2`

3. **Testar extensivamente**
   - Validar visualmente todos os gráficos
   - Testar com dados reais
   - Verificar performance

4. **Migrar forms restantes**
   - Um por vez
   - Testar cada um antes de continuar

5. **Remover código legado**
   - Após tudo validado, remover:
     - `ClassGraficos.cs` (antigo)
     - Pacotes LiveCharts v0
     - Imports antigos

---

## 📚 Recursos Adicionais

- **Documentação Oficial:** https://livecharts.dev
- **Samples WinForms:** https://lvcharts.com/docs/winforms/2.0.0-rc3.2/gallery
- **Migration Guide:** https://livecharts.dev/docs/migrate-from-live-charts
- **GitHub Issues:** https://github.com/beto-rodriguez/LiveCharts2/issues

---

## ❓ Troubleshooting

### Problema: Gráfico não aparece
**Solução:** Verificar se o controle é `LiveChartsCore.SkiaSharpView.WinForms.CartesianChart`

### Problema: Cores não aplicadas
**Solução:** Usar `SolidColorPaint` com `SKColor`, não `System.Windows.Media.Brush`

### Problema: Séries não aparecem
**Solução:** Verificar se valores estão no formato correto (`double[]` ou `List<double>`)

### Problema: Eixos sem formatação
**Solução:** Usar `Labeler = value => value.ToString("N0")` na configuração do Axis

---

**Última atualização:** Migração inicial concluída
**Status:** ✅ Compilando com sucesso
**Próximo passo:** Criar form de teste
