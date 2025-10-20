# Componentes Customizados

Este diretório contém componentes reutilizáveis desenvolvidos para o projeto MCC_CUR_NET9.

## Componentes Disponíveis

### 1. CustomCard
### 2. DateTimePicker (Novo!)

---

# DateTimePicker Component

## Descrição
O `DateTimePicker` é um componente customizado para seleção de datas que combina um TextBox editável com um calendário visual. Oferece suporte completo a binding bidirecional com `DateTime?` e trata valores nulos usando a data atual como padrão.

## Características
- **Binding com DateTime?**: Suporte completo a valores nullable
- **Data atual como padrão**: Quando o valor é null, usa automaticamente a data atual
- **Entrada manual**: O usuário pode digitar a data diretamente no formato especificado
- **Seleção visual**: Calendário popup para seleção intuitiva da data
- **Formato configurável**: Suporte a diferentes formatos de data (padrão: dd/MM/yyyy)
- **Validação automática**: Valida e corrige automaticamente a entrada do usuário
- **Cultura configurável**: Suporte a diferentes culturas (padrão: pt-BR)
- **Somente leitura**: Opção para bloquear a edição manual
- **Interface moderna**: Design limpo com ícone de calendário e cores Material Design

## Propriedades

### Principais
- `SelectedDate` (DateTime?): Data selecionada (nullable, padrão: data atual)
  - **Binding Mode**: TwoWay (bidirecional)
  - **Comportamento null**: Automaticamente define como data atual

- `DateFormat` (string): Formato de exibição da data (padrão: "dd/MM/yyyy")
  - Exemplos: "dd/MM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd"

- `Culture` (CultureInfo): Cultura para formatação (padrão: pt-BR)

- `IsReadOnly` (bool): Define se o campo é somente leitura (padrão: false)

### Internas
- `DateText` (string): Texto exibido no TextBox (uso interno)

## Exemplo de Uso

### Exemplo Básico
```xml
<!-- DateTimePicker simples -->
<controls:DateTimePicker Width="250" />
```

### Exemplo com Binding
```xml
<!-- Binding com propriedade DateTime? no ViewModel -->
<controls:DateTimePicker Width="250" 
                         SelectedDate="{Binding DataNascimento}" />
```

### Exemplo Somente Leitura
```xml
<!-- Campo não editável -->
<controls:DateTimePicker Width="250" 
                         IsReadOnly="True"
                         SelectedDate="{Binding DataAtual}" />
```

### Exemplo com Formato Customizado
```xml
<!-- Formato americano -->
<controls:DateTimePicker Width="250" 
                         DateFormat="MM/dd/yyyy"
                         SelectedDate="{Binding DataEvento}" />
```

### Exemplo Completo em C#
```csharp
public class MeuViewModel : ViewModelBase
{
    private DateTime? _dataNascimento = new DateTime(1990, 5, 15);
    
    public DateTime? DataNascimento
    {
        get => _dataNascimento;
        set => this.RaiseAndSetIfChanged(ref _dataNascimento, value);
    }
}
```

```xml
<UserControl xmlns:controls="using:MCC_CUR_NET9.Controls"
             DataContext="{Binding MeuViewModel}">
    <StackPanel Spacing="10">
        <TextBlock Text="Data de Nascimento:" />
        <controls:DateTimePicker Width="250" 
                                 SelectedDate="{Binding DataNascimento}" />
        <TextBlock Text="{Binding DataNascimento, StringFormat='Selecionado: {0:dd/MM/yyyy}'}" />
    </StackPanel>
</UserControl>
```

## Comportamento

### Entrada Manual
1. O usuário pode clicar no campo e digitar a data
2. Ao sair do campo (LostFocus), a data é validada
3. Se válida, atualiza a propriedade `SelectedDate`
4. Se inválida, restaura o valor anterior

### Seleção por Calendário
1. Clicar no botão do calendário abre o popup
2. O calendário é posicionado na data atual do campo
3. Ao selecionar uma data, o popup fecha automaticamente
4. A data selecionada é atualizada no campo e no binding

### Tratamento de Null
- Se `SelectedDate` for definido como `null`, o componente automaticamente define como `DateTime.Now`
- Isso garante que sempre há uma data válida no campo

## Formatos de Data Suportados

O componente tenta fazer o parsing em múltiplos formatos:
1. Formato especificado em `DateFormat`
2. Formatos comuns: "dd/MM/yyyy", "dd/MM/yy", "d/M/yyyy", "d/M/yy"
3. Parse genérico usando a cultura especificada

## Personalização Visual

O componente pode ser estilizado através de estilos Avalonia:

```xml
<Style Selector="controls|DateTimePicker TextBox">
    <Setter Property="Background" Value="LightBlue"/>
</Style>

<Style Selector="controls|DateTimePicker Button">
    <Setter Property="Background" Value="DarkBlue"/>
</Style>
```

## Arquivos do Componente

- `DateTimePicker.axaml.cs`: Lógica do componente
- `DateTimePicker.axaml`: Template visual e estilos
- `DateTimePickerExample.axaml`: Exemplo de uso
- `DateTimePickerExample.axaml.cs`: ViewModel de exemplo

## Dependências

- Avalonia UI 11.x
- .NET 9.0

---

# CustomCard Component

## Descrição
O `CustomCard` é um componente reutilizável que oferece uma estrutura consistente de card com Header, Content e Footer.

## Características
- **Header, Content e Footer**: Cada seção pode ser customizada independentemente
- **Cores personalizáveis**: Background de cada seção pode ser configurado
- **Cantos arredondados**: Propriedade `CornerRadius` configurável
- **Borda suave**: `BorderThickness` e `BorderBrush` personalizáveis
- **Sombra elegante**: `BoxShadow` configurável com opção de habilitar/desabilitar
- **Content com scroll**: Scroll automático no conteúdo quando necessário
- **Visibilidade condicional**: Header e Footer podem ser ocultados
- **Scroll opcional**: Content pode ter scroll habilitado/desabilitado

## Propriedades

### Conteúdo
- `Header` (object): Conteúdo do cabeçalho
- `Content` (object): Conteúdo principal
- `Footer` (object): Conteúdo do rodapé

### Cores
- `HeaderBackground` (IBrush): Cor de fundo do header (padrão: #2196F3)
- `ContentBackground` (IBrush): Cor de fundo do content (padrão: #FFFFFF)
- `FooterBackground` (IBrush): Cor de fundo do footer (padrão: #F8F9FA)

### Layout
- `CornerRadius` (CornerRadius): Raio dos cantos (padrão: 10)
- `BorderThickness` (Thickness): Espessura da borda (padrão: 0.5)
- `BorderBrush` (IBrush): Cor da borda (padrão: #E0E0E0)
- `BoxShadow` (BoxShadows): Sombra do card (padrão: sombra suave)
- `HasShadow` (bool): Habilita/desabilita sombra (padrão: true)
- `IsHeaderVisible` (bool): Mostra/oculta header (padrão: true)
- `IsFooterVisible` (bool): Mostra/oculta footer (padrão: true)
- `IsContentScrollable` (bool): Habilita scroll no content (padrão: true)

## Exemplo de Uso

### Exemplo Básico
```xml
<controls:CustomCard>
    <controls:CustomCard.Header>
        <TextBlock Text="Meu Card" FontWeight="Bold" Foreground="White" />
    </controls:CustomCard.Header>
    
    <controls:CustomCard.Content>
        <StackPanel>
            <TextBlock Text="Conteúdo do card..." />
            <!-- Mais conteúdo aqui -->
        </StackPanel>
    </controls:CustomCard.Content>
    
    <controls:CustomCard.Footer>
        <Button Content="Ação" />
    </controls:CustomCard.Footer>
</controls:CustomCard>
```

### Exemplo com Estilo Personalizado
```xml
<controls:CustomCard 
    CornerRadius="12"
    BorderThickness="0.5"
    BorderBrush="#D0D7DE"
    HasShadow="True"
    HeaderBackground="#4CAF50"
    ContentBackground="#F1F8E9"
    FooterBackground="#E8F5E8">
    
    <controls:CustomCard.Header>
        <TextBlock Text="Card com Borda e Sombra" FontWeight="Bold" Foreground="White" />
    </controls:CustomCard.Header>
    
    <controls:CustomCard.Content>
        <TextBlock Text="Card com bordas suaves e sombra elegante" />
    </controls:CustomCard.Content>
    
    <controls:CustomCard.Footer>
        <Button Content="Salvar" Classes="AcrylicBlue" />
    </controls:CustomCard.Footer>
</controls:CustomCard>
```

### Exemplo Sem Sombra
```xml
<controls:CustomCard 
    HasShadow="False"
    BorderThickness="1"
    BorderBrush="#CCCCCC">
    
    <controls:CustomCard.Header>
        <TextBlock Text="Card Sem Sombra" FontWeight="Bold" Foreground="White" />
    </controls:CustomCard.Header>
    
    <controls:CustomCard.Content>
        <TextBlock Text="Este card não tem sombra, apenas borda" />
    </controls:CustomCard.Content>
</controls:CustomCard>
```

### Exemplo Sem Footer
```xml
<controls:CustomCard IsFooterVisible="False">
    <controls:CustomCard.Header>
        <TextBlock Text="Só Header e Content" FontWeight="Bold" Foreground="White" />
    </controls:CustomCard.Header>
    
    <controls:CustomCard.Content>
        <TextBlock Text="Este card não tem footer" />
    </controls:CustomCard.Content>
</controls:CustomCard>
```

### Exemplo Sem Scroll
```xml
<controls:CustomCard IsContentScrollable="False">
    <controls:CustomCard.Header>
        <TextBlock Text="Content Fixo" FontWeight="Bold" Foreground="White" />
    </controls:CustomCard.Header>
    
    <controls:CustomCard.Content>
        <TextBlock Text="Este conteúdo não faz scroll" />
    </controls:CustomCard.Content>
</controls:CustomCard>
```

## Namespace
Para usar o componente, adicione o namespace no seu XAML:
```xml
xmlns:controls="clr-namespace:MCC_CUR_NET9.Controls"
```

## Benefícios
1. **Consistência**: Aparência uniforme em toda a aplicação
2. **Reutilização**: Reduz duplicação de código
3. **Manutenibilidade**: Mudanças centralizadas no componente
4. **Flexibilidade**: Múltiplas opções de customização