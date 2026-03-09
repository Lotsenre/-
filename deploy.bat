@echo off
chcp 65001 >nul
setlocal EnableDelayedExpansion

:: ═══════════════════════════════════════════════════════════════
::  HAZO — Автоматическое развёртывание
::  Устанавливает: winget, .NET 8 SDK, PostgreSQL (17/18)
:: ═══════════════════════════════════════════════════════════════

:: ─────────────────────────────────────────────
:: Запрос прав администратора (нужны для установки)
:: ─────────────────────────────────────────────
net session >nul 2>&1
if errorlevel 1 (
    echo  Запрашиваю права администратора...
    powershell -NoProfile -Command ^
        "Start-Process cmd.exe -ArgumentList '/c \"%~f0\"' -Verb RunAs -Wait"
    exit /b
)

color 0A
echo.
echo  ╔══════════════════════════════════════════════════════════╗
echo  ║          HAZO — Развёртывание приложения                ║
echo  ║   Логистика готовой продукции промышленного предприятия  ║
echo  ╚══════════════════════════════════════════════════════════╝
echo.

set "SCRIPT_DIR=%~dp0"
set "PROJECT_DIR=%SCRIPT_DIR%Hazo"
set "SQL_SCHEMA=%SCRIPT_DIR%schema.sql"
set "SQL_SEED=%SCRIPT_DIR%seed_data.sql"
set "APP_XAML_CS=%PROJECT_DIR%\App.xaml.cs"
set "CSPROJ=%PROJECT_DIR%\Hazo.csproj"
set "RESET_DIR=%SCRIPT_DIR%ResetPasswords"
set "RESET_CS=%RESET_DIR%\Program.cs"
set "PSQL_EXE="

:: ─────────────────────────────────────────────
:: 0. Предварительная проверка файлов проекта
:: ─────────────────────────────────────────────
if not exist "!PROJECT_DIR!" (
    color 0C
    echo  [ОШИБКА] Папка проекта не найдена: !PROJECT_DIR!
    echo  Убедитесь, что deploy.bat лежит рядом с папкой Hazo.
    pause & exit /b 1
)
if not exist "!CSPROJ!" (
    color 0C
    echo  [ОШИБКА] Файл проекта не найден: !CSPROJ!
    pause & exit /b 1
)
if not exist "!SQL_SCHEMA!" (
    color 0C
    echo  [ОШИБКА] SQL-файл не найден: !SQL_SCHEMA!
    echo  Убедитесь, что schema.sql лежит рядом с deploy.bat.
    pause & exit /b 1
)
if not exist "!APP_XAML_CS!" (
    color 0C
    echo  [ОШИБКА] App.xaml.cs не найден: !APP_XAML_CS!
    pause & exit /b 1
)
echo  ✓ Файлы проекта найдены

:: ─────────────────────────────────────────────
:: 1. Проверка / установка winget
:: ─────────────────────────────────────────────
echo.
echo [1/6] Проверка winget...

winget --version >nul 2>&1
if not errorlevel 1 (
    for /f "tokens=*" %%v in ('winget --version 2^>nul') do echo  ✓ winget: %%v
    set "WINGET_EXE=winget"
    goto :winget_found
)

echo  winget не найден. Скачиваю и устанавливаю...
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
    "try { " ^
    "  $url = 'https://github.com/microsoft/winget-cli/releases/latest/download/Microsoft.DesktopAppInstaller_8wekyb3d8bbwe.msixbundle'; " ^
    "  $tmp = Join-Path $env:TEMP 'winget_installer.msixbundle'; " ^
    "  Write-Host '  Скачиваю winget (~5 МБ)...'; " ^
    "  [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12; " ^
    "  Invoke-WebRequest -Uri $url -OutFile $tmp -UseBasicParsing; " ^
    "  Write-Host '  Устанавливаю...'; " ^
    "  Add-AppxPackage -Path $tmp -ForceApplicationShutdown; " ^
    "  Remove-Item $tmp -Force -ErrorAction SilentlyContinue " ^
    "} catch { Write-Host ('ОШИБКА: ' + $_.Exception.Message); exit 1 }"

if errorlevel 1 (
    color 0C
    echo  [ОШИБКА] Не удалось установить winget.
    echo  Установите App Installer вручную: ms-windows-store://pdp/?ProductId=9NBLGGH4NNS1
    pause & exit /b 1
)

:: После Add-AppxPackage PATH не обновился — ищем напрямую
set "WINGET_EXE="
if exist "%LOCALAPPDATA%\Microsoft\WindowsApps\winget.exe" (
    set "WINGET_EXE=%LOCALAPPDATA%\Microsoft\WindowsApps\winget.exe"
)
if not defined WINGET_EXE (
    for /f "delims=" %%i in ('powershell -NoProfile -Command "[Environment]::GetEnvironmentVariable(\"PATH\",\"Machine\")+\";\"+ [Environment]::GetEnvironmentVariable(\"PATH\",\"User\")"') do set "PATH=%%i"
    where winget >nul 2>&1
    if not errorlevel 1 set "WINGET_EXE=winget"
)
if not defined WINGET_EXE (
    echo  winget требует новой сессии. Перезапускаю скрипт...
    powershell -NoProfile -Command "Start-Process cmd.exe -ArgumentList '/c \"%~f0\"' -Verb RunAs -Wait"
    exit /b 0
)
echo  ✓ winget установлен: !WINGET_EXE!

:winget_found

:: ─────────────────────────────────────────────
:: 2. Установка .NET 8 SDK (если нужно)
:: ─────────────────────────────────────────────
echo.
echo [2/6] Проверка .NET 8 SDK...

set "DOTNET_OK=0"
dotnet --version >nul 2>&1
if not errorlevel 1 (
    for /f "tokens=1 delims=." %%m in ('dotnet --version 2^>nul') do (
        if %%m GEQ 8 set "DOTNET_OK=1"
    )
)
if "%DOTNET_OK%"=="1" (
    for /f "tokens=*" %%v in ('dotnet --version 2^>nul') do echo  ✓ .NET SDK уже установлен: v%%v
    goto :dotnet_ok
)

echo  .NET 8 SDK не найден. Устанавливаю через winget...
"!WINGET_EXE!" install --id Microsoft.DotNet.SDK.8 --silent --accept-package-agreements --accept-source-agreements
if errorlevel 1 (
    color 0C
    echo  [ОШИБКА] Не удалось установить .NET 8 SDK.
    echo  Установите вручную: https://dotnet.microsoft.com/download/dotnet/8.0
    pause & exit /b 1
)

:: Обновляем PATH для текущей сессии после установки .NET
set "PATH=C:\Program Files\dotnet;%PATH%"
for /f "delims=" %%i in ('powershell -NoProfile -Command "[Environment]::GetEnvironmentVariable(\"PATH\",\"Machine\")+\";\"+ [Environment]::GetEnvironmentVariable(\"PATH\",\"User\")"') do set "PATH=%%i"

dotnet --version >nul 2>&1
if errorlevel 1 (
    color 0C
    echo  [ОШИБКА] dotnet не найден в PATH после установки.
    echo  Перезапустите компьютер и запустите скрипт снова.
    pause & exit /b 1
)
for /f "tokens=*" %%v in ('dotnet --version 2^>nul') do echo  ✓ .NET SDK установлен: v%%v

:dotnet_ok

:: ─────────────────────────────────────────────
:: 3. Установка PostgreSQL (если нужно)
:: ─────────────────────────────────────────────
echo.
echo [3/6] Проверка PostgreSQL...

call :find_psql
if defined PSQL_EXE (
    echo  ✓ PostgreSQL уже установлен: !PSQL_EXE!
    goto :pg_ok
)

echo  PostgreSQL не найден. Устанавливаю через winget...
echo  Это может занять 3-10 минут. Пожалуйста, подождите...
echo.

:: Пробуем сначала PostgreSQL 17 (стабильная), потом 18
set "PG_INSTALLED=0"
set "PG_VER="
for %%v in (17 18) do (
    if "!PG_INSTALLED!"=="0" (
        echo  Пробую PostgreSQL %%v...
        "!WINGET_EXE!" install --id PostgreSQL.PostgreSQL.%%v --silent --accept-package-agreements --accept-source-agreements --override "--mode unattended --superpassword root --serverport 5432" >nul 2>&1
        if not errorlevel 1 (
            set "PG_INSTALLED=1"
            set "PG_VER=%%v"
        )
    )
)

if "!PG_INSTALLED!"=="0" (
    color 0C
    echo  [ОШИБКА] Не удалось установить PostgreSQL.
    echo  Установите вручную: https://www.postgresql.org/download/windows/
    echo  При установке задайте пароль суперпользователя: root
    pause & exit /b 1
)

echo.
echo  Жду запуска сервиса PostgreSQL...
timeout /t 8 /nobreak >nul

:: Пробуем запустить сервис — имя зависит от версии
for %%s in (
    "postgresql-x64-!PG_VER!"
    "postgresql-x64-18"
    "postgresql-x64-17"
    "postgresql-x64-16"
    "postgresql"
) do (
    sc query %%s >nul 2>&1
    if not errorlevel 1 (
        sc start %%s >nul 2>&1
    )
)
timeout /t 3 /nobreak >nul

call :find_psql
if not defined PSQL_EXE (
    color 0C
    echo  [ОШИБКА] psql.exe не найден после установки.
    echo  Перезапустите компьютер и запустите скрипт снова.
    pause & exit /b 1
)
echo  ✓ PostgreSQL установлен: !PSQL_EXE!

:pg_ok

:: ─────────────────────────────────────────────
:: 4. Параметры подключения
:: ─────────────────────────────────────────────
echo.
echo [4/6] Настройка подключения к PostgreSQL...
echo.
echo  Нажмите Enter чтобы использовать значение по умолчанию.
echo.

set /p "PG_HOST=  PostgreSQL host [localhost]: "
if "!PG_HOST!"=="" set "PG_HOST=localhost"

set /p "PG_PORT=  PostgreSQL port [5432]: "
if "!PG_PORT!"=="" set "PG_PORT=5432"

set /p "PG_USER=  Пользователь [postgres]: "
if "!PG_USER!"=="" set "PG_USER=postgres"

set /p "PG_PASS=  Пароль [root]: "
if "!PG_PASS!"=="" set "PG_PASS=root"

set "PG_DB=logiflow"
set "PGPASSWORD=!PG_PASS!"

echo.
echo  Проверяю подключение к PostgreSQL...
"!PSQL_EXE!" -h !PG_HOST! -p !PG_PORT! -U !PG_USER! -c "SELECT 1;" postgres >nul 2>&1
if errorlevel 1 (
    color 0C
    echo  [ОШИБКА] Не удалось подключиться к PostgreSQL.
    echo  Проверьте: запущен ли сервис, верны ли хост/порт/пароль.
    echo.
    echo  Попробуйте запустить сервис вручную:
    echo    sc start postgresql-x64-17   ^(или -18^)
    echo    net start postgresql
    pause & exit /b 1
)
echo  ✓ Подключение успешно

:: ─────────────────────────────────────────────
:: 5. Создание базы данных и накат схемы
:: ─────────────────────────────────────────────
echo.
echo [5/6] Подготовка базы данных...

"!PSQL_EXE!" -h !PG_HOST! -p !PG_PORT! -U !PG_USER! -lqt 2>nul | findstr /i "logiflow" >nul 2>&1
if not errorlevel 1 (
    echo.
    echo  База данных 'logiflow' уже существует.
    set /p "RECREATE=  Пересоздать (все данные будут удалены)? [Y/N]: "
    if /i "!RECREATE!"=="Y" (
        "!PSQL_EXE!" -h !PG_HOST! -p !PG_PORT! -U !PG_USER! -c "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname='logiflow';" postgres >nul 2>&1
        "!PSQL_EXE!" -h !PG_HOST! -p !PG_PORT! -U !PG_USER! -c "DROP DATABASE IF EXISTS logiflow;" postgres >nul 2>&1
        echo  ✓ Старая база удалена
        goto :create_db
    ) else (
        echo  Используем существующую базу.
        goto :update_connstring
    )
)

:create_db
echo  Создаю базу данных 'logiflow'...
"!PSQL_EXE!" -h !PG_HOST! -p !PG_PORT! -U !PG_USER! -c "CREATE DATABASE logiflow WITH ENCODING='UTF8' TEMPLATE=template0;" postgres >nul 2>&1
if errorlevel 1 (
    :: Если не удалось без локали — пробуем с дефолтной
    "!PSQL_EXE!" -h !PG_HOST! -p !PG_PORT! -U !PG_USER! -c "CREATE DATABASE logiflow WITH ENCODING='UTF8';" postgres >nul 2>&1
    if errorlevel 1 (
        color 0C & echo  [ОШИБКА] Не удалось создать базу данных. & pause & exit /b 1
    )
)
echo  ✓ База данных создана

echo  Накатываю схему...
"!PSQL_EXE!" -h !PG_HOST! -p !PG_PORT! -U !PG_USER! -d logiflow -f "!SQL_SCHEMA!" >"!SCRIPT_DIR!deploy_db.log" 2>&1
if errorlevel 1 (
    color 0C
    echo  [ОШИБКА] Ошибка SQL-скрипта. Подробности: !SCRIPT_DIR!deploy_db.log
    pause & exit /b 1
)
echo  ✓ Схема загружена

if exist "!SQL_SEED!" (
    echo  Загружаю тестовые данные...
    "!PSQL_EXE!" -h !PG_HOST! -p !PG_PORT! -U !PG_USER! -d logiflow -f "!SQL_SEED!" >>"!SCRIPT_DIR!deploy_db.log" 2>&1
    if errorlevel 1 (
        color 0C
        echo  [ОШИБКА] Ошибка seed-данных. Подробности: !SCRIPT_DIR!deploy_db.log
        pause & exit /b 1
    )
    echo  ✓ Тестовые данные загружены (17 заказов, 12 маршрутов, 32 позиции)
) else (
    echo  [ВНИМАНИЕ] seed_data.sql не найден — пропускаю тестовые данные.
)

:: Сброс паролей (пароль = логин, BCrypt)
if exist "!RESET_DIR!" (
    echo  Сбрасываю пароли пользователей (пароль = логин)...
    powershell -NoProfile -ExecutionPolicy Bypass -Command "$f='!RESET_CS!'; $conn='Host=!PG_HOST!;Port=!PG_PORT!;Database=logiflow;Username=!PG_USER!;Password=!PG_PASS!'; $c=[IO.File]::ReadAllText($f); $q=[char]34; $c=[regex]::Replace($c,'Host=[^'+$q+']+', $conn); [IO.File]::WriteAllText($f,$c,(New-Object Text.UTF8Encoding $true))"
    dotnet run --project "!RESET_DIR!\ResetPasswords.csproj" >nul 2>&1
    if errorlevel 1 (
        echo  [ВНИМАНИЕ] Не удалось сбросить пароли. Используйте пароль: Test1234
    ) else (
        echo  ✓ Пароли сброшены (пароль = логин)
    )
) else (
    echo  [ВНИМАНИЕ] Папка ResetPasswords не найдена. Пароль по умолчанию: Test1234
)

:update_connstring
echo  Обновляю строку подключения в App.xaml.cs...
set "NEW_CONN=Host=!PG_HOST!;Port=!PG_PORT!;Database=logiflow;Username=!PG_USER!;Password=!PG_PASS!"
powershell -NoProfile -ExecutionPolicy Bypass -Command "$f='!APP_XAML_CS!'; $conn='!NEW_CONN!'; $c=[IO.File]::ReadAllText($f); $q=[char]34; $c=[regex]::Replace($c,'Host=[^'+$q+']+', $conn); [IO.File]::WriteAllText($f,$c,(New-Object Text.UTF8Encoding $true))"
if errorlevel 1 (
    color 0C
    echo  [ОШИБКА] Не удалось обновить строку подключения.
    echo  Откройте !APP_XAML_CS! и вручную замените строку подключения на:
    echo  !NEW_CONN!
    pause & exit /b 1
)
echo  ✓ Строка подключения обновлена

:: ─────────────────────────────────────────────
:: 6. Сборка и запуск
:: ─────────────────────────────────────────────
echo.
echo [6/6] Сборка проекта...
echo  Первая сборка может занять 1-3 минуты (скачивание NuGet-пакетов)...
echo.

cd /d "!PROJECT_DIR!"

dotnet restore --verbosity quiet
if errorlevel 1 (
    color 0C
    echo  [ОШИБКА] Не удалось восстановить NuGet-пакеты.
    echo  Проверьте подключение к интернету.
    pause & exit /b 1
)

dotnet build --configuration Release --verbosity quiet
if errorlevel 1 (
    color 0C & echo  [ОШИБКА] Ошибка компиляции. & pause & exit /b 1
)

echo  ✓ Сборка успешна
echo.
echo  ════════════════════════════════════════════════════════════
echo   Развёртывание завершено! Запускаю HAZO...
echo  ════════════════════════════════════════════════════════════
echo.
echo   Данные для входа (пароль = логин):
echo   ──────────────────────────────────────────────
echo     Администратор  :  admin       /  admin
echo     Логист         :  logist1     /  logist1
echo     Логист         :  logist2     /  logist2
echo     Кладовщик      :  warehouse1  /  warehouse1
echo     Кладовщик      :  warehouse2  /  warehouse2
echo.

set "PGPASSWORD="
dotnet run --configuration Release --project "!PROJECT_DIR!\Hazo.csproj"

echo.
echo  Приложение завершило работу.
pause
endlocal
exit /b 0

:: ─────────────────────────────────────────────
:: Подпрограмма: поиск psql.exe
:: ─────────────────────────────────────────────
:find_psql
set "PSQL_EXE="
for %%v in (18 17 16 15 14) do (
    if exist "C:\Program Files\PostgreSQL\%%v\bin\psql.exe" (
        if not defined PSQL_EXE set "PSQL_EXE=C:\Program Files\PostgreSQL\%%v\bin\psql.exe"
    )
)
if not defined PSQL_EXE (
    where psql >nul 2>&1
    if not errorlevel 1 (
        for /f "tokens=*" %%p in ('where psql 2^>nul') do if not defined PSQL_EXE set "PSQL_EXE=%%p"
    )
)
exit /b 0
