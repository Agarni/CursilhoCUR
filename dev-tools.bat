@echo off
echo ========================================
echo   MCC CUR - Solution Management Script
echo ========================================
echo.

:menu
echo Escolha uma opção:
echo.
echo 1. Executar projeto Legacy (.NET Framework)
echo 2. Executar projeto Moderno (.NET 9)
echo 3. Build completo da Solution
echo 4. Restore pacotes NuGet
echo 5. Clean Solution
echo 6. Abrir no Visual Studio
echo 7. Sair
echo.
set /p choice="Digite sua opção (1-7): "

if "%choice%"=="1" goto run_legacy
if "%choice%"=="2" goto run_modern
if "%choice%"=="3" goto build_solution
if "%choice%"=="4" goto restore_packages
if "%choice%"=="5" goto clean_solution
if "%choice%"=="6" goto open_vs
if "%choice%"=="7" goto exit

echo Opção inválida!
goto menu

:run_legacy
echo.
echo Executando projeto Legacy (.NET Framework)...
cd MCC_CUR
start MCC_CUR.exe 2>nul || echo Projeto precisa ser compilado primeiro
cd ..
goto menu

:run_modern
echo.
echo Executando projeto Moderno (.NET 9)...
cd MCC_CUR_NET9\MCC_CUR_NET9
dotnet run
cd ..\..
goto menu

:build_solution
echo.
echo Compilando Solution completa...
dotnet build MCC_CUR_Solution.sln
if %errorlevel%==0 (
    echo Build realizado com sucesso!
) else (
    echo Erro no build!
)
goto menu

:restore_packages
echo.
echo Restaurando pacotes NuGet...
dotnet restore MCC_CUR_Solution.sln
echo Pacotes restaurados!
goto menu

:clean_solution
echo.
echo Limpando Solution...
dotnet clean MCC_CUR_Solution.sln
echo Solution limpa!
goto menu

:open_vs
echo.
echo Abrindo no Visual Studio...
start MCC_CUR_Solution.sln
goto menu

:exit
echo.
echo Encerrando...
exit