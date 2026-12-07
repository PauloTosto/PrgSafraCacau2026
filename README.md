# 🌱 SafraCacau ML - Sistema de Análise e Previsão de Safra de Cacau

Sistema avançado de análise estatística e Machine Learning para gerenciamento e previsão de safras de cacau.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=.net)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/github/license/PauloTosto/PrgSafraCacau2026)](LICENSE)

## 📋 Sobre o Projeto

Sistema desktop desenvolvido em **C# .NET 8** para análise de produção mensal de cacau, utilizando técnicas de Machine Learning para previsão de safras e estatísticas avançadas.

### ✨ Principais Funcionalidades

- 📊 **Análise Estatística** - Análise completa de dados de produção mensal
- 🤖 **Machine Learning** - Previsão de safras usando ML.NET (FastTree e Time Series)
- 📈 **Visualização de Dados** - Gráficos interativos com LiveCharts e Plotly.NET
- 📑 **Geração de Relatórios** - Exportação para Excel (EPPlus)
- 🗄️ **Integração com SQL Server** - Gerenciamento de dados via Stored Procedures
- 🎨 **Interface Moderna** - WinForms + WPF com MVVM (CommunityToolkit.Mvvm)

## 🏗️ Arquitetura da Solução

```
PrgSafraCacau2026/
├── PrjSafraCacau_NOVO/         # Aplicação principal (WinForms/WPF)
│   ├── ML/                      # Módulos de Machine Learning
│   ├── Models/                  # Modelos de dados
│   ├── Graphics/                # Componentes de gráficos
│   ├── ExcelApp/                # Integração com Excel
│   └── Servicos/                # Camada de serviços
├── AcessoSqlSPLib/             # Biblioteca de acesso a dados SQL
├── ClassFiltroEdite/           # Biblioteca de filtros e edição
├── SafraEstatisticaLibSql/     # Biblioteca de estatísticas
├── MLModel1_AdultoKgs/         # Modelo ML - Adulto (Kg)
└── MLModel_MedioAdulto_120/    # Modelo ML - Médio Adulto
```

## 🚀 Tecnologias Utilizadas

### Frameworks e Plataformas
- **.NET 8** (Windows Desktop)
- **.NET 6** (Bibliotecas de suporte)
- **.NET Framework 4.8** (Componentes legados)

### Machine Learning
- **Microsoft.ML** 3.0.1
- **Microsoft.ML.FastTree** 3.0.1
- **Microsoft.ML.TimeSeries** 3.0.1

### Visualização de Dados
- **LiveCharts** 0.9.7 (WinForms/WPF)
- **Plotly.NET** 4.2.0

### Banco de Dados
- **Microsoft.Data.SqlClient** 5.1.5
- **System.Data.SqlClient** 4.8.6

### Produtividade
- **EPPlus** 7.5.2 (Excel)
- **Newtonsoft.Json** 13.0.3
- **CommunityToolkit.Mvvm** 8.2.2

## 📦 Pré-requisitos

- **Visual Studio 2022/2026** ou superior
- **.NET 8 SDK** ([download](https://dotnet.microsoft.com/download/dotnet/8.0))
- **SQL Server** (2016 ou superior)
- **Windows 7** ou superior

## 🔧 Instalação e Configuração

### 1. Clonar o Repositório

```bash
git clone https://github.com/PauloTosto/PrgSafraCacau2026.git
cd PrgSafraCacau2026
```

### 2. Restaurar Pacotes NuGet

```bash
dotnet restore
```

### 3. Configurar Banco de Dados

Edite o arquivo `AcessoSqlSPLib/appsettings.json` com sua connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=SEU_SERVIDOR;Database=SafraCacau;Integrated Security=true;"
  }
}
```

### 4. Compilar a Solução

```bash
dotnet build
```

### 5. Executar a Aplicação

```bash
dotnet run --project PrjSafraCacau_NOVO
```

Ou abra a solução `SafraCacauMLSA.sln` no Visual Studio e pressione **F5**.

## 📊 Modelos de Machine Learning

O sistema utiliza dois modelos principais:

### MLModel1 - Previsão de Produção Adulta
- **Algoritmo:** FastTree Regression
- **Objetivo:** Prever produção em kg de plantas adultas
- **Arquivo:** `MLModel1.mlnet`

### MLModel2 - Previsão Média de Produção
- **Algoritmo:** Time Series (SSA)
- **Objetivo:** Análise temporal e previsão de médias
- **Arquivo:** `MLModel2.mlnet`

## 🔒 Segurança

Este projeto utiliza as versões mais recentes dos pacotes de segurança:

- ✅ **Azure.Identity** 1.11.4
- ✅ **System.Security.Cryptography.Xml** 8.0.3
- ✅ **System.IO.Packaging** 8.0.1

## 🤝 Contribuindo

Contribuições são bem-vindas! Por favor:

1. Faça um **Fork** do projeto
2. Crie uma **Branch** para sua feature (`git checkout -b feature/MinhaFeature`)
3. **Commit** suas mudanças (`git commit -m 'Adiciona MinhaFeature'`)
4. Faça **Push** para a Branch (`git push origin feature/MinhaFeature`)
5. Abra um **Pull Request**

## 📝 Estrutura de Commits

Seguimos o padrão de commits semânticos:

- `feat:` Nova funcionalidade
- `fix:` Correção de bug
- `docs:` Documentação
- `refactor:` Refatoração de código
- `perf:` Melhorias de performance
- `test:` Testes
- `chore:` Manutenção

## 📄 Licença

Este projeto está sob a licença especificada no arquivo [LICENSE](LICENSE).

## 👤 Autor

**Paulo Tosto**
- GitHub: [@PauloTosto](https://github.com/PauloTosto)
- Repositório: [PrgSafraCacau2026](https://github.com/PauloTosto/PrgSafraCacau2026)

## 📞 Suporte

Para reportar bugs ou solicitar funcionalidades, abra uma [Issue](https://github.com/PauloTosto/PrgSafraCacau2026/issues).

---

**⭐ Se este projeto foi útil para você, considere dar uma estrela!**
