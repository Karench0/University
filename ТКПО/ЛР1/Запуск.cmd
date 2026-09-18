@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo 1 — Демонстрация с сохранением JSON
echo 2 — Демонстрация в памяти
echo 3 — Тесты
set /p labChoice=Выберите 1, 2 или 3: 
if "%labChoice%"=="1" dotnet run --project Faculty/Faculty.csproj
if "%labChoice%"=="2" dotnet run --project Faculty/Faculty.csproj -- --memory
if "%labChoice%"=="3" dotnet run --project Faculty/Faculty.csproj -- --test
pause
