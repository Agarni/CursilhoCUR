# MCC CUR - Solution Completa

## ?? Estrutura da Solution

Esta solution contém duas versões do sistema MCC CUR:

### ?? **Projeto Legacy (.NET Framework 4.8.1)**
?? `MCC_CUR/`
- Projeto original em .NET Framework 4.8.1
- Usa DevExpress para relatórios
- Interface baseada em WPF tradicional
- GalaSoft.MvvmLight para MVVM

### ?? **Projeto Moderno (.NET 9)**
?? `MCC_CUR_NET9/`
- Projeto modernizado para .NET 9
- Usa **QuestPDF** (gratuito) para relatórios
- Interface com **Material Design**
- **CommunityToolkit.Mvvm** para MVVM
- Arquitetura com **Dependency Injection**

## ?? **Objetivo da Migração**

A criação da versão .NET 9 visa:

1. **?? Reduzir Custos**: QuestPDF é gratuito vs DevExpress licenciado
2. **?? Melhorar Performance**: .NET 9 é muito mais rápido
3. **?? Modernizar Interface**: Design Material moderno e atrativo
4. **?? Facilitar Manutenção**: Arquitetura mais limpa e testável
5. **?? Preparar para o Futuro**: Base para possível migração cross-platform

## ? **Comparação Rápida**

| Aspecto | Legacy (.NET Framework) | Moderno (.NET 9) |
|---------|------------------------|-------------------|
| **Framework** | .NET Framework 4.8.1 | .NET 9 |
| **Relatórios** | DevExpress (Licenciado) | QuestPDF (Gratuito) |
| **Interface** | WPF Tradicional | Material Design |
| **MVVM** | GalaSoft.MvvmLight | CommunityToolkit.Mvvm |
| **DI** | Manual | Nativo (.NET) |
| **Performance** | Boa | Excelente |
| **Manutenibilidade** | Média | Alta |

## ?? **Como Executar**

### ??? **Usando Scripts de Desenvolvimento** (Recomendado)

#### Windows (Command Prompt)
```cmd
dev-tools.bat
```

#### Windows (PowerShell)
```powershell
.\dev-tools.ps1
```

### ?? **Execução Manual**

#### Projeto Legacy
```bash
# Na pasta MCC_CUR/
# Abrir no Visual Studio e executar
# Requer .NET Framework 4.8.1
```

#### Projeto Moderno
```bash
# Na pasta MCC_CUR_NET9/MCC_CUR_NET9/
dotnet restore
dotnet run
```

#### Build da Solution Completa
```bash
dotnet build MCC_CUR_Solution.sln
```

## ?? **Status dos Projetos**

### ? Legacy (Completo)
- [x] Todas as funcionalidades implementadas
- [x] Sistema em produção
- [x] Relatórios DevExpress funcionando

### ?? Moderno (Em Desenvolvimento)
- [x] Estrutura base criada
- [x] Modelos migrados
- [x] Relatórios PDF com QuestPDF
- [x] Interface modernizada
- [x] Sistema de navegação
- [x] Injeção de dependência
- [ ] Views de gestão (Candidatos, Responsáveis, etc.)
- [ ] Migração completa dos dados
- [ ] Testes automatizados

## ?? **Estratégia de Migração**

1. **Fase 1**: Manter ambos os projetos na solution ?
2. **Fase 2**: Implementar funcionalidades restantes no projeto moderno
3. **Fase 3**: Migração gradual dos usuários
4. **Fase 4**: Descontinuar projeto legacy

## ?? **Arquivos da Solution**

```
?? MCC_CUR_Solution/
??? ?? MCC_CUR_Solution.sln      # Arquivo da solution
??? ?? README.md                 # Este arquivo
??? ?? .gitignore               # Configuração Git
??? ?? dev-tools.bat            # Script de desenvolvimento (CMD)
??? ?? dev-tools.ps1            # Script de desenvolvimento (PowerShell)
??? ?? MCC_CUR/                 # Projeto Legacy
?   ??? ?? MCC_CUR.csproj
?   ??? ...
??? ?? MCC_CUR_NET9/            # Projeto Moderno
    ??? ?? README.md
    ??? ?? MCC_CUR_NET9/
    ?   ??? ?? MCC_CUR_NET9.csproj
    ?   ??? ...
    ??? ...
```

## ?? **Documentação**

- [README do Projeto Legacy](MCC_CUR/README.md) _(se existir)_
- [README do Projeto Moderno](MCC_CUR_NET9/README.md)

## ?? **Contribuindo**

Para contribuir com qualquer um dos projetos:

1. Faça um fork do repositório
2. Crie uma branch para sua feature
3. Commit suas mudanças
4. Abra um Pull Request

## ??? **Ferramentas de Desenvolvimento**

### Scripts Incluídos

- **dev-tools.bat**: Script para Command Prompt
- **dev-tools.ps1**: Script para PowerShell

### Funcionalidades dos Scripts

- ? Executar projeto Legacy
- ? Executar projeto Moderno
- ? Build completo da solution
- ? Restore de pacotes NuGet
- ? Clean da solution
- ? Abrir no Visual Studio
- ? Executar testes (quando implementados)

## ?? **Suporte**

Para dúvidas ou suporte:
- Abra uma issue no repositório
- Consulte a documentação específica de cada projeto

---

**Nota**: O projeto moderno (.NET 9) é a evolução natural do sistema, oferecendo melhor performance, custos reduzidos e interface mais moderna.