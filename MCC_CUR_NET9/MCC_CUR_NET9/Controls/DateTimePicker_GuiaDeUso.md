# Guia de Uso: DateTimePicker

## Introdução

O `DateTimePicker` é um componente customizado criado para facilitar a entrada e seleção de datas no projeto MCC_CUR_NET9. Ele combina a flexibilidade de um TextBox editável com a praticidade de um calendário visual.

## Instalação

O componente já está disponível na pasta `Controls` do projeto. Para usá-lo em suas Views:

1. Adicione o namespace no seu arquivo AXAML:
```xml
xmlns:controls="using:MCC_CUR_NET9.Controls"
```

2. Use o componente:
```xml
<controls:DateTimePicker />
```

## Exemplos Práticos

### 1. Uso Básico (sem binding)

```xml
<controls:DateTimePicker Width="250" />
```

Este exemplo cria um DateTimePicker simples que inicia com a data atual.

### 2. Binding com ViewModel (Recomendado)

**ViewModel:**
```csharp
public class CandidatoViewModel : ViewModelBase
{
    private DateTime? _dataNascimento;
    
    public DateTime? DataNascimento
    {
        get => _dataNascimento;
        set => this.RaiseAndSetIfChanged(ref _dataNascimento, value);
    }
}
```

**View:**
```xml
<controls:DateTimePicker Width="250" 
                         SelectedDate="{Binding DataNascimento}" />
```

### 3. Formulário Completo

```xml
<StackPanel Spacing="10" Margin="20">
    <!-- Data de Nascimento -->
    <TextBlock Text="Data de Nascimento:" FontWeight="SemiBold" />
    <controls:DateTimePicker Width="250" 
                             HorizontalAlignment="Left"
                             SelectedDate="{Binding DataNascimento}" />
    
    <!-- Data de Inscrição -->
    <TextBlock Text="Data de Inscrição:" FontWeight="SemiBold" Margin="0,10,0,0" />
    <controls:DateTimePicker Width="250" 
                             HorizontalAlignment="Left"
                             SelectedDate="{Binding DataInscricao}" />
    
    <!-- Data do Cursilho (somente leitura) -->
    <TextBlock Text="Data do Cursilho:" FontWeight="SemiBold" Margin="0,10,0,0" />
    <controls:DateTimePicker Width="250" 
                             HorizontalAlignment="Left"
                             IsReadOnly="True"
                             SelectedDate="{Binding DataCursilho}" />
</StackPanel>
```

### 4. Uso em DataGrid

```xml
<DataGrid ItemsSource="{Binding Candidatos}" AutoGenerateColumns="False">
    <DataGrid.Columns>
        <DataGridTextColumn Header="Nome" Binding="{Binding Nome}" Width="200" />
        
        <DataGridTemplateColumn Header="Data de Nascimento" Width="200">
            <DataGridTemplateColumn.CellTemplate>
                <DataTemplate>
                    <TextBlock Text="{Binding DataNascimento, StringFormat='{}{0:dd/MM/yyyy}'}" 
                               VerticalAlignment="Center" />
                </DataTemplate>
            </DataGridTemplateColumn.CellTemplate>
            <DataGridTemplateColumn.CellEditingTemplate>
                <DataTemplate>
                    <controls:DateTimePicker SelectedDate="{Binding DataNascimento}" />
                </DataTemplate>
            </DataGridTemplateColumn.CellEditingTemplate>
        </DataGridTemplateColumn>
    </DataGrid.Columns>
</DataGrid>
```

## Integração com Models Existentes

### Exemplo com o Model Candidato

Se você tem um model como:

```csharp
public class Candidato
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public DateTime? DataNascimento { get; set; }
    public DateTime? DataInscricao { get; set; }
}
```

Você pode usar diretamente:

```xml
<controls:DateTimePicker SelectedDate="{Binding DataNascimento}" />
<controls:DateTimePicker SelectedDate="{Binding DataInscricao}" />
```

## Validação

### Validação no ViewModel

```csharp
public class CandidatoViewModel : ViewModelBase, INotifyDataErrorInfo
{
    private DateTime? _dataNascimento;
    private Dictionary<string, List<string>> _errors = new();
    
    public DateTime? DataNascimento
    {
        get => _dataNascimento;
        set
        {
            this.RaiseAndSetIfChanged(ref _dataNascimento, value);
            ValidateDataNascimento();
        }
    }
    
    private void ValidateDataNascimento()
    {
        ClearErrors(nameof(DataNascimento));
        
        if (!DataNascimento.HasValue)
        {
            AddError(nameof(DataNascimento), "Data de nascimento é obrigatória");
        }
        else if (DataNascimento.Value > DateTime.Now)
        {
            AddError(nameof(DataNascimento), "Data de nascimento não pode ser futura");
        }
        else if (DataNascimento.Value.Year < 1900)
        {
            AddError(nameof(DataNascimento), "Data de nascimento inválida");
        }
    }
    
    // Implementação de INotifyDataErrorInfo...
}
```

## Personalização

### Alterando o Formato da Data

```xml
<!-- Formato Americano -->
<controls:DateTimePicker DateFormat="MM/dd/yyyy" 
                         SelectedDate="{Binding Data}" />

<!-- Formato ISO -->
<controls:DateTimePicker DateFormat="yyyy-MM-dd" 
                         SelectedDate="{Binding Data}" />
```

### Estilização Customizada

Crie um estilo em seu arquivo de recursos ou no App.axaml:

```xml
<Style Selector="controls|DateTimePicker">
    <Style Selector="^ TextBox">
        <Setter Property="Background" Value="#F5F5F5"/>
        <Setter Property="BorderBrush" Value="#2196F3"/>
        <Setter Property="BorderThickness" Value="2"/>
    </Style>
    
    <Style Selector="^ Button">
        <Setter Property="Background" Value="#4CAF50"/>
    </Style>
    
    <Style Selector="^ Button:pointerover">
        <Setter Property="Background" Value="#45A049"/>
    </Style>
</Style>
```

## Dicas e Boas Práticas

### 1. Sempre use binding bidirecional

```xml
✅ Correto:
<controls:DateTimePicker SelectedDate="{Binding Data}" />

❌ Evite:
<controls:DateTimePicker SelectedDate="{Binding Data, Mode=OneWay}" />
```

### 2. Tratamento de valores null

O componente já trata valores null automaticamente, mas você pode querer um comportamento diferente:

```csharp
// No ViewModel, se quiser permitir null:
public DateTime? DataOpcional
{
    get => _dataOpcional;
    set => this.RaiseAndSetIfChanged(ref _dataOpcional, value);
}

// Se quiser garantir sempre uma data:
public DateTime? DataObrigatoria
{
    get => _dataObrigatoria ?? DateTime.Now;
    set => this.RaiseAndSetIfChanged(ref _dataObrigatoria, value ?? DateTime.Now);
}
```

### 3. Feedback visual

Adicione feedback visual ao usuário:

```xml
<StackPanel>
    <controls:DateTimePicker SelectedDate="{Binding DataNascimento}" />
    <TextBlock Text="{Binding DataNascimento, StringFormat='Idade: {0:yyyy} anos'}"
               Foreground="Gray"
               FontSize="12"
               Margin="0,4,0,0"/>
</StackPanel>
```

### 4. Desabilitar quando necessário

```xml
<controls:DateTimePicker SelectedDate="{Binding Data}" 
                         IsEnabled="{Binding !IsProcessando}" />
```

## Troubleshooting

### Problema: A data não está sendo atualizada

**Solução:** Verifique se sua propriedade no ViewModel está implementando `INotifyPropertyChanged` corretamente.

### Problema: O formato da data não está correto

**Solução:** Defina explicitamente a propriedade `DateFormat`:

```xml
<controls:DateTimePicker DateFormat="dd/MM/yyyy" />
```

### Problema: O calendário não abre

**Solução:** Verifique se não há elementos sobrepondo o componente (z-index).

## Comparação com DatePicker Padrão

| Recurso | DateTimePicker (Custom) | DatePicker (Padrão) |
|---------|-------------------------|---------------------|
| Entrada Manual | ✅ Sim | ❌ Não |
| Calendário Visual | ✅ Sim | ✅ Sim |
| Binding com DateTime? | ✅ Sim | ⚠️ Limitado |
| Tratamento de Null | ✅ Automático | ❌ Não |
| Formato Configurável | ✅ Sim | ⚠️ Limitado |
| Cultura pt-BR | ✅ Padrão | ⚠️ Requer configuração |
| Validação Automática | ✅ Sim | ❌ Não |

## Suporte

Para reportar bugs ou sugerir melhorias, abra uma issue no repositório do projeto.
