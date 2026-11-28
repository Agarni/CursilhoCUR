# Script para gerar o instalador Windows do MCC CUR
# Executar no Windows com PowerShell
# Pré-requisito: Inno Setup 6 instalado (https://jrsoftware.org/isdl.php)

param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$RootDir = Split-Path -Parent (Split-Path -Parent $ScriptDir)
$ProjectDir = Join-Path $RootDir "src\CursilhoCUR"
$PublishDir = Join-Path $RootDir "publish\win-x64"
$DistDir = Join-Path $RootDir "dist"
$CsprojPath = Join-Path $ProjectDir "CursilhoCUR.csproj"

# Extrair versão do .csproj
[xml]$csproj = Get-Content $CsprojPath
$Version = $csproj.Project.PropertyGroup.AssemblyVersion | Where-Object { $_ } | Select-Object -First 1
if (-not $Version) { $Version = "1.0.0" }

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  MCC CUR - Build Instalador Windows"    -ForegroundColor Cyan
Write-Host "  Versão: $Version"                       -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# 1. Limpar publicação anterior
Write-Host "[1/3] Limpando publicação anterior..." -ForegroundColor Yellow
if (Test-Path $PublishDir) { Remove-Item -Recurse -Force $PublishDir }
if (!(Test-Path $DistDir)) { New-Item -ItemType Directory -Path $DistDir | Out-Null }

# 2. Publicar aplicação (self-contained, single file)
Write-Host "[2/3] Publicando aplicação (self-contained)..." -ForegroundColor Yellow
dotnet publish "$ProjectDir\CursilhoCUR.csproj" `
    -c $Configuration `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -o $PublishDir

if ($LASTEXITCODE -ne 0) {
    Write-Host "ERRO: Falha ao publicar a aplicação!" -ForegroundColor Red
    exit 1
}

Write-Host "Publicação concluída em: $PublishDir" -ForegroundColor Green

# 3. Gerar instalador com Inno Setup
Write-Host "[3/3] Gerando instalador com Inno Setup..." -ForegroundColor Yellow

$InnoSetupPath = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles}\Inno Setup 6\ISCC.exe",
    "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1

if (-not $InnoSetupPath) {
    Write-Host "ERRO: Inno Setup 6 não encontrado!" -ForegroundColor Red
    Write-Host "Baixe em: https://jrsoftware.org/isdl.php" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "A publicação self-contained está pronta em:" -ForegroundColor Cyan
    Write-Host "  $PublishDir" -ForegroundColor White
    Write-Host "Você pode compactar esta pasta e distribuir manualmente." -ForegroundColor Cyan
    exit 0
}

& $InnoSetupPath "$ScriptDir\setup.iss" /DMyAppVersion="$Version"

if ($LASTEXITCODE -ne 0) {
    Write-Host "ERRO: Falha ao gerar o instalador!" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  Instalador gerado com sucesso!" -ForegroundColor Green
Write-Host "  Arquivo: $DistDir\MCC_CUR_Setup_$Version.exe" -ForegroundColor White
Write-Host "========================================" -ForegroundColor Green

