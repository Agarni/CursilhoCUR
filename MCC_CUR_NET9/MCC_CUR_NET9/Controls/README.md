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