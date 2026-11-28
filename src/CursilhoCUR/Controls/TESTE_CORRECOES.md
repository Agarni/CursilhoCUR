# Teste do CustomCard - Bordas e Sombras

## Problemas Corrigidos:

### 1. BorderBrush não aparecendo
**Problema**: O container externo estava sobrepondo a borda
**Solução**: Movido o BoxShadow e BorderBrush para o mesmo Border

### 2. Sombra aparecendo apenas nas extremidades
**Problema**: Sombra não tinha espaço suficiente para se expandir
**Solução**: 
- Adicionado container externo com Padding="6"
- Ajustada a sombra para ser mais uniforme (Blur=10, OffsetY=2)
- Cor da sombra mais suave (#25000000 - 15% de opacidade)

## Estrutura Corrigida:

```xml
<!-- Container externo com padding para a sombra -->
<Border Background="Transparent" Padding="6">
    <!-- Card principal com sombra e borda -->
    <Border 
        Background="{TemplateBinding Background}"
        BorderBrush="{TemplateBinding BorderBrush}"
        BorderThickness="{TemplateBinding BorderThickness}"
        CornerRadius="{TemplateBinding CornerRadius}"
        BoxShadow="{TemplateBinding BoxShadow}">
        <!-- Conteúdo aqui -->
    </Border>
</Border>
```

## Valores Atualizados:

- **BorderThickness padrão**: 0.5px
- **BorderBrush padrão**: #E0E0E0
- **BoxShadow**: Blur=10, OffsetY=2, Color=15% preto
- **Container Padding**: 6px (espaço para sombra)

## Teste no ResponsaveisView:

O card agora deve mostrar:
✅ Borda suave visível
✅ Sombra uniforme ao redor do card
✅ Cantos arredondados com CornerRadius=12
✅ Cores personalizadas funcionando

## Para testar sem sombra:
```xml
<controls:CustomCard HasShadow="False">
```