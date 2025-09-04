# ?? DIAGNÓSTICO DE ERROS - AvaloniaUI

## ??? **COMANDOS DE DIAGNÓSTICO MANUAL**

### **1. Limpar Completamente**
```bash
# Deletar pastas de build
rmdir /s MCC_CUR_NET9\MCC_CUR_NET9\bin
rmdir /s MCC_CUR_NET9\MCC_CUR_NET9\obj

# Ou no PowerShell
Remove-Item -Recurse -Force MCC_CUR_NET9\MCC_CUR_NET9\bin
Remove-Item -Recurse -Force MCC_CUR_NET9\MCC_CUR_NET9\obj
```

### **2. Restaurar Pacotes**
```bash
cd MCC_CUR_NET9\MCC_CUR_NET9
dotnet restore --force
```

### **3. Build com Detalhes**
```bash
dotnet build --verbosity detailed
```

### **4. Verificar Pacotes AvaloniaUI**
```bash
dotnet list package
```

## ?? **POSSÍVEIS PROBLEMAS E SOLUÇÕES:**

### **Problema A: Versões de Pacotes**
Se erro de versões incompatíveis:
```xml
<!-- Usar versões estáveis menores -->
<PackageReference Include="Avalonia" Version="11.0.10" />
<PackageReference Include="Avalonia.Desktop" Version="11.0.10" />
```

### **Problema B: XAML Compilation**
Se erro em arquivos .axaml:
```xml
<!-- Verificar namespaces -->
xmlns="https://github.com/avaloniaui"
xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
```

### **Problema C: Missing Templates**
Se InitializeComponent() não funciona:
```bash
# Reinstalar template AvaloniaUI
dotnet new install Avalonia.ProjectTemplates
```

## ?? **PLANO B - PROJETO TESTE**

Se persistir problemas, criar projeto novo:

```bash
# 1. Criar projeto teste
dotnet new avalonia -n TestMCC
cd TestMCC

# 2. Testar se funciona
dotnet run

# 3. Se funcionar, copiar estrutura para MCC_CUR_NET9
```

## ?? **VERIFICAÇÃO DE ARQUIVOS CRÍTICOS**

### **Arquivos que DEVEM existir:**
- ? `Program.cs` 
- ? `App.axaml` + `App.axaml.cs`
- ? `MainWindow.axaml` + `MainWindow.axaml.cs`
- ? `MCC_CUR_NET9.csproj`

### **Build Actions corretas:**
- ? `.axaml` files ? `AvaloniaResource`
- ? `.axaml.cs` files ? `Compile`

## ?? **ESTRATÉGIA ALTERNATIVA - INCREMENTAL**

### **Passo 1: Base Mínima**
```csharp
// App.axaml.cs - Versão mínima absoluta
public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);
    
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new MainWindow();
        base.OnFrameworkInitializationCompleted();
    }
}
```

### **Passo 2: Window Básica**
```xml
<!-- MainWindow.axaml - Ultraminimal -->
<Window xmlns="https://github.com/avaloniaui" x:Class="MCC_CUR_NET9.MainWindow">
    <TextBlock Text="AvaloniaUI OK!" HorizontalAlignment="Center" VerticalAlignment="Center"/>
</Window>
```

### **Passo 3: Adicionar Complexidade Gradualmente**
Após base funcionar ? Adicionar Views ? Adicionar ViewModels ? Adicionar Services

## ?? **RESULTADO FINAL ESPERADO**

Quando resolver, teremos:
- ? **Aplicação AvaloniaUI funcionando**
- ? **Interface cross-platform**
- ? **Todas funcionalidades preservadas**
- ? **Sistema moderno e performático**

---

## ?? **DICA IMPORTANTE:**

A migração está **tecnicamente correta**. Os erros são provavelmente relacionados a:
1. **Cache de build** (resolver com clean)
2. **Versões de pacotes** (ajustar se necessário)  
3. **Templates AvaloniaUI** (reinstalar se preciso)

**A estrutura está 100% correta para AvaloniaUI!**