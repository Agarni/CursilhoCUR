# MCC CUR - Solution Management Script
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  MCC CUR - Solution Management Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host

function Show-Menu {
    Write-Host "Escolha uma opção:" -ForegroundColor Yellow
    Write-Host
    Write-Host "1. Executar projeto Legacy (.NET Framework)" -ForegroundColor White
    Write-Host "2. Executar projeto Moderno (.NET 9)" -ForegroundColor Green
    Write-Host "3. Build completo da Solution" -ForegroundColor Blue
    Write-Host "4. Restore pacotes NuGet" -ForegroundColor Magenta
    Write-Host "5. Clean Solution" -ForegroundColor Red
    Write-Host "6. Abrir no Visual Studio" -ForegroundColor Cyan
    Write-Host "7. Executar Testes" -ForegroundColor DarkYellow
    Write-Host "8. Sair" -ForegroundColor Gray
    Write-Host
}

function Run-Legacy {
    Write-Host "Executando projeto Legacy (.NET Framework)..." -ForegroundColor Yellow
    Set-Location "MCC_CUR"
    if (Test-Path "bin\Debug\MCC_CUR.exe") {
        Start-Process "bin\Debug\MCC_CUR.exe"
    } else {
        Write-Host "Arquivo executável não encontrado. Compile o projeto primeiro." -ForegroundColor Red
    }
    Set-Location ".."
}

function Run-Modern {
    Write-Host "Executando projeto Moderno (.NET 9)..." -ForegroundColor Green
    Set-Location "MCC_CUR_NET9\MCC_CUR_NET9"
    dotnet run
    Set-Location "..\.."
}

function Build-Solution {
    Write-Host "Compilando Solution completa..." -ForegroundColor Blue
    dotnet build MCC_CUR_Solution.sln
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Build realizado com sucesso!" -ForegroundColor Green
    } else {
        Write-Host "Erro no build!" -ForegroundColor Red
    }
}

function Restore-Packages {
    Write-Host "Restaurando pacotes NuGet..." -ForegroundColor Magenta
    dotnet restore MCC_CUR_Solution.sln
    Write-Host "Pacotes restaurados!" -ForegroundColor Green
}

function Clean-Solution {
    Write-Host "Limpando Solution..." -ForegroundColor Red
    dotnet clean MCC_CUR_Solution.sln
    Write-Host "Solution limpa!" -ForegroundColor Green
}

function Open-VisualStudio {
    Write-Host "Abrindo no Visual Studio..." -ForegroundColor Cyan
    Start-Process "MCC_CUR_Solution.sln"
}

function Run-Tests {
    Write-Host "Executando testes..." -ForegroundColor DarkYellow
    dotnet test MCC_CUR_Solution.sln
}

# Loop principal
do {
    Show-Menu
    $choice = Read-Host "Digite sua opção (1-8)"
    
    switch ($choice) {
        "1" { Run-Legacy; break }
        "2" { Run-Modern; break }
        "3" { Build-Solution; break }
        "4" { Restore-Packages; break }
        "5" { Clean-Solution; break }
        "6" { Open-VisualStudio; break }
        "7" { Run-Tests; break }
        "8" { 
            Write-Host "Encerrando..." -ForegroundColor Gray
            exit 
        }
        default { 
            Write-Host "Opção inválida!" -ForegroundColor Red 
        }
    }
    
    Write-Host
    Write-Host "Pressione qualquer tecla para continuar..." -ForegroundColor Gray
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    Clear-Host
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "  MCC CUR - Solution Management Script" -ForegroundColor Cyan
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host
    
} while ($true)