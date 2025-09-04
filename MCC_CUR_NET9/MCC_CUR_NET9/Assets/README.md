# Assets Directory

Esta pasta contém os recursos da aplicação AvaloniaUI, como imagens, ícones e outros arquivos estáticos.

## Estrutura

- **Icons/** - Ícones da aplicação
- **Images/** - Imagens e logotipos
- **Fonts/** - Fontes personalizadas (se necessário)

## Uso

Os recursos são incluídos automaticamente no projeto através da configuração:

```xml
<AvaloniaResource Include="Assets\**" />
```

Para referenciar um recurso no XAML:

```xml
<Image Source="avares://MCC_CUR_NET9/Assets/Images/logo.png" />
```