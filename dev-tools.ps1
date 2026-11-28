# Comandos de desenvolvimento do CursilhoCUR
param(
    [ValidateSet("executar", "compilar", "restaurar", "verificar")]
    [string]$Acao = "executar"
)
$ErrorActionPreference = "Stop"
Push-Location $PSScriptRoot
try {
    switch ($Acao) {
        "executar" { dotnet run --project "src/CursilhoCUR/CursilhoCUR.csproj" }
        "compilar" { dotnet build "CursilhoCUR.slnx" }
        "restaurar" { dotnet restore "CursilhoCUR.slnx" }
        "verificar" { dotnet run --project "tests/CursilhoCUR.Verificacoes/CursilhoCUR.Verificacoes.csproj" }
    }
    exit $LASTEXITCODE
} finally { Pop-Location }
