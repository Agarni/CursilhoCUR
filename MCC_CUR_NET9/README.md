# MCC CUR .NET 9 - Sistema de Gerenciamento de Cursilhos

## Visão Geral

Este é um projeto modernizado do sistema MCC CUR, migrado do .NET Framework 4.8.1 para .NET 9, com substituição dos relatórios DevExpress por **QuestPDF** (biblioteca gratuita) e interface modernizada com **Material Design**.

## Principais Melhorias

### ?? Tecnologias Atualizadas

- **.NET 9** - Framework mais recente com melhor performance e recursos
- **QuestPDF** - Geração de PDFs gratuita e poderosa, substituindo DevExpress
- **Material Design** - Interface moderna e responsiva
- **CommunityToolkit.Mvvm** - MVVM framework moderno substituindo GalaSoft
- **Entity Framework Core 9** - ORM atualizado
- **Dependency Injection** - Arquitetura mais limpa e testável

### ?? Relatórios em PDF

O sistema agora gera relatórios em PDF usando QuestPDF:

- **Crachás**: Layout moderno com configuração de cores
- **Quadrante**: Listagem completa de participantes
- **Grupos**: Relatório organizado por grupos
- **Capas de Pastas**: Layout personalizado com imagens

### ?? Interface Modernizada

- Design Material Design
- Navegação lateral intuitiva
- Cores e tipografia modernas
- Responsividade melhorada

## Estrutura do Projeto

```
MCC_CUR_NET9/
??? Models/              # Entidades do banco de dados
??? Data/               # Context do Entity Framework
??? Services/           # Serviços (PDF, Data)
??? ViewModels/         # ViewModels com CommunityToolkit.Mvvm
??? Views/              # Views WPF com Material Design
??? Helpers/            # Utilitários e conversores
??? Reports/            # Classes de relatórios (futuro)
```

## Funcionalidades Implementadas

### ? Concluído

- [x] Migração dos modelos principais
- [x] Contexto do banco de dados (Entity Framework Core)
- [x] Serviço de geração de PDFs com QuestPDF
- [x] ViewModels modernizados com CommunityToolkit.Mvvm
- [x] Interface com Material Design
- [x] Injeção de dependência
- [x] Configuração moderna (appsettings.json)

### ?? Em Desenvolvimento

- [ ] Views para gestão de Candidatos
- [ ] Views para gestão de Responsáveis
- [ ] Views para gestão de Grupos
- [ ] Views para gestão de Cursilhos
- [ ] Migração completa dos dados
- [ ] Testes unitários

## Como Executar

### Pré-requisitos

- .NET 9 SDK
- Visual Studio 2022 ou VS Code

### Executando o Projeto

1. Clone o repositório
2. Navegue até a pasta `MCC_CUR_NET9/MCC_CUR_NET9`
3. Execute:

```bash
dotnet restore
dotnet run
```

## Comparação: Antes vs Depois

### Geração de Relatórios

**Antes (DevExpress):**
```csharp
rptCrachas rptImpressaoCrachas = new rptCrachas();
rptImpressaoCrachas.DataSource = cursilhistas;
rptImpressaoCrachas.ShowPreview();
```

**Depois (QuestPDF):**
```csharp
var pdfBytes = _pdfReportService.GerarRelatorioCrachas(cursilhistas);
await SalvarEAbrirPdfAsync(pdfBytes, "Crachas");
```

### MVVM Framework

**Antes (GalaSoft.MvvmLight):**
```csharp
public class ViewModel : ViewModelBase
{
    private bool _propriedade;
    public bool Propriedade
    {
        get => _propriedade;
        set
        {
            if (_propriedade != value)
            {
                _propriedade = value;
                RaisePropertyChanged(() => Propriedade);
            }
        }
    }
}
```

**Depois (CommunityToolkit.Mvvm):**
```csharp
public partial class ViewModel : ObservableObject
{
    [ObservableProperty]
    private bool propriedade;
    
    [RelayCommand]
    private async Task ExecutarComandoAsync()
    {
        // Implementação
    }
}
```

## Vantagens da Migração

1. **Custo Zero**: QuestPDF é gratuito vs DevExpress que é licenciado
2. **Performance**: .NET 9 oferece melhor performance
3. **Modernidade**: Interface mais atual e atrativa
4. **Manutenibilidade**: Código mais limpo e testável
5. **Flexibilidade**: PDFs podem ser salvos, enviados por email, etc.
6. **Cross-platform**: Possibilidade futura de executar em Linux/Mac

## Licenças

- **QuestPDF**: Community License (gratuita para uso não-comercial)
- **Material Design**: MIT License
- **CommunityToolkit.Mvvm**: MIT License

## Contribuindo

Para contribuir com o projeto:

1. Faça um fork
2. Crie uma branch para sua feature
3. Commit suas mudanças
4. Abra um Pull Request

## Próximos Passos

1. Implementar views restantes
2. Adicionar validações de dados
3. Implementar sistema de configurações
4. Adicionar testes automatizados
5. Documentação completa da API
6. Tutoriais de uso

## Documentacao atual

Consulte [DOCUMENTACAO_ATUAL.md](DOCUMENTACAO_ATUAL.md) para os ajustes recentes e proximos passos.
