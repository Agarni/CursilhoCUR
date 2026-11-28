@echo off
setlocal
pushd "%~dp0"
set "ACAO=%~1"
if "%ACAO%"=="" set "ACAO=executar"
if /i "%ACAO%"=="executar" (
  dotnet run --project "src/CursilhoCUR/CursilhoCUR.csproj"
) else if /i "%ACAO%"=="compilar" (
  dotnet build "CursilhoCUR.slnx"
) else if /i "%ACAO%"=="restaurar" (
  dotnet restore "CursilhoCUR.slnx"
) else if /i "%ACAO%"=="verificar" (
  dotnet run --project "tests/CursilhoCUR.Verificacoes/CursilhoCUR.Verificacoes.csproj"
) else (
  echo Uso: dev-tools.bat [executar^|compilar^|restaurar^|verificar]
  popd
  exit /b 1
)
set "RESULTADO=%ERRORLEVEL%"
popd
exit /b %RESULTADO%
