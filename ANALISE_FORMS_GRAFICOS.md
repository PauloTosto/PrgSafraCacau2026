# 📊 Análise de Forms com Gráficos - Priorização de Migração

**Data:** $(Get-Date -Format "dd/MM/yyyy HH:mm")  
**Branch:** test/livechartcore-poc  
**Análise:** Forms que usam LiveCharts v0

---

## 🎯 Forms Identificados com Gráficos

### ✅ **1. FrmPrevisao.cs** ⭐ RECOMENDADO PARA COMEÇAR

**Localização:** `PrjSafraCacau_NOVO\FrmPrevisao.cs`

**Características:**
- ✅ Usa `LiveCharts.WinForms.CartesianChart`
- ✅ Tem método `ConstruaGraficos()` (linha 912)
- ✅ Usa lista de gráficos: `lstGraphicos`
- ✅ 2 gráficos principais
- ✅ Insere gráficos dinamicamente em TabControl

**Uso de Gráficos:**
```csharp
// Linha 939
lstGraphicos.Add(new LiveCharts.WinForms.CartesianChart());

// Linha 941
tabControl2.Controls[...].Controls.Add((lstGraphicos[0] as CartesianChart));

// Linha 946
ReconstruaGraficos0();
```

**Complexidade:** 🟢 BAIXA  
**Motivo:** Poucos gráficos (2), código isolado no método `ConstruaGraficos()`

**Esforço Estimado:** 1-2 horas  
**Risco:** BAIXO

---

### ⚠️ **2. ClassProducaoTipo.cs**

**Localização:** `PrjSafraCacau_NOVO\ClassProducaoTipo.cs`

**Características:**
- ⚠️ Classe auxiliar (não é form)
- ⚠️ Usa `ElementHost` para WPF interop
- ⚠️ Tem métodos complexos de série:
  - `SeriesTipoProduto_Outro()` (linha 464, 589)
- ⚠️ Lógica de negócio misturada com apresentação
- ⚠️ Usa listas: `lstGraphicos` e `lstGraphicos_Outro`

**Uso de Gráficos:**
```csharp
// Linha 245-249
(lstGraphicos[i] as LiveCharts.WinForms.CartesianChart).Series = ...
(lstGraphicos_Outro[i] as CartesianChart), true);
(lstGraphicos_Outro[i] as CartesianChart).AxisY[0].Title = "Produção...";
```

**Complexidade:** 🟡 MÉDIA-ALTA  
**Motivo:** Múltiplos gráficos, lógica complexa de séries, interop WPF

**Esforço Estimado:** 4-6 horas  
**Risco:** MÉDIO

---

### ⚠️ **3. WinFrmTipoProduto.cs**

**Localização:** `PrjSafraCacau_NOVO\WinFrmTipoProduto.cs`

**Características:**
- ⚠️ Form Windows Forms
- ⚠️ Tem método `ConstruaGraficos()` (comentado - linha 72-100)
- ⚠️ Código parcialmente comentado (pode estar desabilitado)
- ⚠️ Usa TabControl2 com múltiplos gráficos

**Código Encontrado:**
```csharp
// Linha 79-85 (COMENTADO)
/* 
foreach (Control ocontrol in otab.Controls)
{
    if (ocontrol is LiveCharts.WinForms.CartesianChart)
    {
        otab.Controls.Remove(ocontrol);
    }
}
*/
```

**Complexidade:** 🔵 INDETERMINADA  
**Motivo:** Código de gráficos está comentado - pode não estar em uso

**Esforço Estimado:** 2-3 horas (se ativar) ou 0 horas (se desabilitado)  
**Risco:** MÉDIO (precisa investigar se está em uso)

---

### ℹ️ **4. ClassProducaoMensal.cs**

**Localização:** `PrjSafraCacau_NOVO\ClassProducaoMensal.cs`

**Características:**
- ℹ️ Classe auxiliar (não é form)
- ℹ️ NÃO encontrei uso direto de gráficos
- ℹ️ Foca em DataGridView e StatusStrip
- ℹ️ Pode ser que gráficos sejam criados em outro lugar

**Complexidade:** 🟢 NENHUMA (não usa gráficos diretamente)  
**Esforço:** 0 horas

---

## 📋 Recomendação de Ordem de Migração

### 🥇 **Fase 1: FrmPrevisao.cs** ⭐ COMECE AQUI

**Por quê:**
- ✅ Form isolado
- ✅ Poucos gráficos (2)
- ✅ Método `ConstruaGraficos()` bem definido
- ✅ Baixa complexidade
- ✅ Baixo risco

**Plano:**
1. Trocar `LiveCharts.WinForms.CartesianChart` → `LiveChartsCore.SkiaSharpView.WinForms.CartesianChart`
2. Atualizar método `ReconstruaGraficos0()`
3. Converter séries de `SeriesCollection` → `ISeries[]`
4. Testar com dados reais

**Tempo Estimado:** 1-2 horas

---

### 🥈 **Fase 2: Investigar WinFrmTipoProduto.cs**

**Por quê:**
- ⚠️ Código de gráficos está comentado
- ⚠️ Precisa verificar se está em uso
- ⚠️ Se não estiver, pode pular

**Plano:**
1. Verificar se `ConstruaGraficos()` é chamado
2. Se sim: migrar
3. Se não: remover código morto

**Tempo Estimado:** 0-3 horas (dependendo do status)

---

### 🥉 **Fase 3: ClassProducaoTipo.cs**

**Por quê:**
- ⚠️ Mais complexo
- ⚠️ Múltiplos gráficos
- ⚠️ Lógica de negócio misturada
- ⚠️ Requer mais testes

**Plano:**
1. Migrar métodos `SeriesTipoProduto_Outro()`
2. Atualizar listas de gráficos
3. Testar cada tipo de série
4. Validar com dados reais

**Tempo Estimado:** 4-6 horas

---

## 🔍 Análise Detalhada - FrmPrevisao.cs

### Estrutura de Gráficos:

```csharp
// ATUAL (v0)
lstGraphicos.Add(new LiveCharts.WinForms.CartesianChart());
tabControl2.Controls[...].Controls.Add((lstGraphicos[0] as CartesianChart));

// MIGRADO (v2)
lstGraphicos.Add(new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart());
tabControl2.Controls[...].Controls.Add((lstGraphicos[0] as CartesianChart));
```

### Métodos a Migrar:

1. **ConstruaGraficos()** (linha 912)
   - Cria 2 gráficos
   - Adiciona em TabControl
   - Chama `ReconstruaGraficos0()`

2. **ReconstruaGraficos0()** (linha 946)
   - Popula séries do gráfico 0
   - Usa `SeriesCollection`
   - Precisa converter para `ISeries[]`

### Imports a Atualizar:

```csharp
// REMOVER
using LiveCharts.Wpf;
using LiveCharts;

// ADICIONAR
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.WinForms;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
```

---

## 📊 Estatísticas Gerais

| Form/Classe | Gráficos | Complexidade | Esforço | Risco | Prioridade |
|-------------|----------|--------------|---------|-------|------------|
| **FrmPrevisao** | 2 | 🟢 Baixa | 1-2h | Baixo | 🥇 Alta |
| **WinFrmTipoProduto** | ? | 🔵 ? | 0-3h | Médio | 🥈 Média |
| **ClassProducaoTipo** | Vários | 🟡 Média-Alta | 4-6h | Médio | 🥉 Baixa |
| **ClassProducaoMensal** | 0 | 🟢 Nenhuma | 0h | Nenhum | ❌ N/A |

**Total Estimado:** 5-11 horas de trabalho

---

## ✅ Próximo Passo Recomendado

### **Migrar FrmPrevisao.cs AGORA**

**Etapas:**
1. ✅ Abrir `FrmPrevisao.cs`
2. ✅ Atualizar imports
3. ✅ Trocar tipo de `lstGraphicos`
4. ✅ Migrar método `ReconstruaGraficos0()`
5. ✅ Testar compilação
6. ✅ Executar e validar visualmente

**Posso começar a migração agora?** 🚀

Quer que eu:
- **Opção A:** Migre o FrmPrevisao.cs automaticamente
- **Opção B:** Crie um guia passo a passo para você fazer manualmente
- **Opção C:** Investigue WinFrmTipoProduto primeiro (verificar se está em uso)

**Qual opção prefere?** 😊
