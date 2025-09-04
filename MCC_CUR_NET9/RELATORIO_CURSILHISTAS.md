# Relatório de Cursilhistas - QuestPDF

## Descrição

Este documento descreve a implementação do relatório de Cursilhistas no projeto MCC_CUR_NET9, que substitui o relatório DevExpress `RptCusilhistas` por uma versão em QuestPDF.

## Funcionalidades Implementadas

### 1. Novo Método no PdfReportService

**Método:** `GerarRelatorioCursilhistas(IEnumerable<Candidato> candidatos, bool imprimirCracha = false)`

Este método gera um relatório em PDF que replica exatamente o layout do relatório DevExpress original.

#### Características:

- **Layout:** A4 Portrait (retrato)
- **Margens:** Similares ao DevExpress original
- **Fonte:** Arial/Trebuchet MS (tamanho 8-20pt conforme seção)

#### Estrutura do Relatório:

1. **Cabeçalho (Header):**
   - Logo MCC (placeholder)
   - Título do Cursilho
   - Período (formatado: "dd a dd de mês de yyyy")
   - Diocese de Jaboticabal/SP

2. **Cabeçalho da Tabela:**
   - Nome / Grupos
   - Cidade
   - Telefone (ou Crachá se `imprimirCracha = true`)
   - Aniv. (aniversário)
   - E-mail (oculto quando `imprimirCracha = true`)

3. **Dados Agrupados por Grupo:**
   - Cabeçalho do grupo com responsáveis e auxiliares
   - Lista de candidatos do grupo com todas as informações

4. **Rodapé (Footer):**
   - Linha separadora
   - Texto: "Movimento de Cursilhos de Cristandade - MCC - Diocese de Jaboticabal"

### 2. Atualização do ViewModel

**Classe:** `ImpressoesViewModel`

#### Novas Propriedades:
```csharp
[ObservableProperty]
private bool cursilhistasNormal = true;

[ObservableProperty]
private bool cursilhistasCracha = false;
```

#### Novo Comando:
```csharp
[RelayCommand]
private async Task ImprimirCursilhistasAsync()
```

### 3. Atualização da Interface

**Arquivo:** `ImpressoesView.xaml`

#### Novos Elementos:

1. **Seção CURSILHISTAS** com opções:
   - Lista de Cursilhistas (normal)
   - Lista com Crachás

2. **Botão Dedicado:**
   - "Gerar Cursilhistas PDF" (aparece apenas quando uma opção de cursilhistas está selecionada)

3. **Descrições Contextuais:**
   - Textos explicativos para cada tipo de relatório
   - Ícones ilustrativos diferentes para cada opção

## Modo de Funcionamento

### Relatório Normal (`imprimirCracha = false`)
- Mostra telefones na coluna correspondente
- Exibe coluna de e-mail
- Ideal para contato com candidatos

### Relatório com Crachás (`imprimirCracha = true`)
- Mostra nomes de crachá na coluna correspondente
- Oculta coluna de e-mail
- Ideal para identificação durante o cursilho

## Comparação: DevExpress vs QuestPDF

| Aspecto | DevExpress Original | QuestPDF Nova Versão |
|---------|---------------------|----------------------|
| **Layout** | xrTableCell, xrLabel | Table().Cell() |
| **Agrupamento** | groupHeaderBand1 | GroupBy() + foreach |
| **Estilos** | XRControlStyle | Element() functions |
| **Condicionais** | BeforePrint events | Parâmetro boolean |
| **Fontes** | Font properties | FontFamily(), FontSize() |
| **Bordas** | Border properties | Border(), BorderColor() |

## Vantagens da Nova Implementação

1. **Custo Zero:** QuestPDF é gratuito
2. **Manutenibilidade:** Código mais limpo e legível
3. **Flexibilidade:** Fácil modificação de layouts
4. **Performance:** Melhor performance de renderização
5. **Portabilidade:** Funciona em qualquer plataforma .NET

## Como Usar

1. Abra a tela de "Relatórios e Impressões"
2. Selecione uma das opções na seção "CURSILHISTAS":
   - "Lista de Cursilhistas" para relatório normal
   - "Lista com Crachás" para versão com crachás
3. Clique em "Gerar Cursilhistas PDF"
4. O PDF será gerado e aberto automaticamente

## Estrutura de Arquivos

```
MCC_CUR_NET9/
??? Services/
?   ??? PdfReportService.cs (método GerarRelatorioCursilhistas)
??? ViewModels/
?   ??? ImpressoesViewModel.cs (comando ImprimirCursilhistasAsync)
??? Views/
    ??? ImpressoesView.xaml (interface atualizada)
```

## Dependências

- **QuestPDF** (Community License)
- **CommunityToolkit.Mvvm** (para ViewModels)
- **MaterialDesignThemes** (para interface)

## Futuras Melhorias

1. Implementar seleção de logo personalizada
2. Adicionar opções de formatação personalizadas
3. Permitir filtros por grupo específico
4. Implementar exportação em outros formatos