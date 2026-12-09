@echo off
chcp 65001 >nul
title Instalador - PC Booster Pro v2.0
color 0B

echo ======================================================================
echo        INSTALADOR DO PC BOOSTER PRO v2.0 (GAMING ^& CS2 EDITION)
echo ======================================================================
echo.

set "INSTALL_DIR=%LOCALAPPDATA%\GameBoosterPro"
set "EXE_PATH=%INSTALL_DIR%\GameBoosterPro.exe"
set "SETUP_PATH=%INSTALL_DIR%\PCBoosterPro_Setup.exe"
set "UNINST_PATH=%INSTALL_DIR%\Uninstall.exe"
set "ICO_PATH=%INSTALL_DIR%\app.ico"
set "DESKTOP_LNK=%USERPROFILE%\Desktop\PC Booster Pro.lnk"
set "START_LNK=%APPDATA%\Microsoft\Windows\Start Menu\Programs\PC Booster Pro.lnk"
set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "WPF=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"

if not exist "%INSTALL_DIR%" mkdir "%INSTALL_DIR%"

echo  [1/5] Encerrando instancia anterior e compilando PC Booster Pro v2.0...
taskkill /IM GameBoosterPro.exe /F >nul 2>&1

if exist "%INSTALL_DIR%\GameBoosterPro.cs" (
    "%CSC%" /t:winexe /optimize+ /codepage:65001 /win32icon:"%ICO_PATH%" /r:"%WPF%\PresentationFramework.dll" /r:"%WPF%\PresentationCore.dll" /r:"%WPF%\WindowsBase.dll" /r:System.Xaml.dll /r:System.Drawing.dll /r:System.Management.dll /out:"%EXE_PATH%" "%INSTALL_DIR%\GameBoosterPro.cs" "%INSTALL_DIR%\SystemEngine.cs" "%INSTALL_DIR%\ViewsExtra.cs"
    if errorlevel 1 (
        echo   [ERRO] Falha ao compilar o executavel!
        if /i not "%~1"=="--silent" pause
        exit /b 1
    )
)

if exist "%EXE_PATH%" echo   [OK] GameBoosterPro.exe compilado com sucesso.
if not exist "%EXE_PATH%" (
    echo   [ERRO] Nao foi possivel localizar o GameBoosterPro.exe.
    if /i not "%~1"=="--silent" pause
    exit /b 1
)

echo.
echo  [2/5] Compilando Instalador Standalone (PCBoosterPro_Setup.exe) e Desinstalador...
if exist "%INSTALL_DIR%\Setup.cs" (
    "%CSC%" /t:winexe /optimize+ /codepage:65001 /win32icon:"%ICO_PATH%" /resource:"%EXE_PATH%",GameBoosterPro.exe /resource:"%ICO_PATH%",app.ico /r:"%WPF%\PresentationFramework.dll" /r:"%WPF%\PresentationCore.dll" /r:"%WPF%\WindowsBase.dll" /r:System.Xaml.dll /out:"%SETUP_PATH%" "%INSTALL_DIR%\Setup.cs"
    if not errorlevel 1 (
        copy /y "%SETUP_PATH%" "%UNINST_PATH%" >nul 2>&1
        echo   [OK] PCBoosterPro_Setup.exe e Uninstall.exe gerados com sucesso.
    ) else (
        echo   [AVISO] Nao foi possivel compilar o instalador grafico.
    )
)

echo.
echo  [3/5] Registrando no Painel de Controle (Programas e Recursos) e atalhos...
if exist "%UNINST_PATH%" (
    "%SETUP_PATH%" --silent
    echo   [OK] Registrado em Programas e Recursos + atalhos criados.
) else (
    powershell -NoProfile -Command "$wsh = New-Object -ComObject WScript.Shell; $s1 = $wsh.CreateShortcut('%DESKTOP_LNK%'); $s1.TargetPath = '%EXE_PATH%'; $s1.WorkingDirectory = '%INSTALL_DIR%'; $s1.IconLocation = '%ICO_PATH%,0'; $s1.Save(); $s2 = $wsh.CreateShortcut('%START_LNK%'); $s2.TargetPath = '%EXE_PATH%'; $s2.WorkingDirectory = '%INSTALL_DIR%'; $s2.IconLocation = '%ICO_PATH%,0'; $s2.Save();"
)

echo.
echo  [4/5] Aplicando otimizacoes base do Windows...
reg add "HKCU\Software\Microsoft\GameBar" /v "AllowAutoGameMode" /t REG_DWORD /d 1 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\GameBar" /v "AutoGameModeEnabled" /t REG_DWORD /d 1 /f >nul 2>&1
echo   [OK] Modo de Jogo ativado.

echo.
echo  [5/5] Finalizando instalacao...
echo ======================================================================
echo           INSTALACAO CONCLUIDA COM SUCESSO!
echo ======================================================================
echo.
echo  - Aparece no Painel de Controle (Programas e Recursos)
echo  - Instalador portavel unico para distribuir: %SETUP_PATH%
echo.
if /i "%~1"=="--silent" exit /b 0
set /p LAUNCH="Deseja iniciar o PC Booster Pro agora? (S/N): "
if /i "%LAUNCH%"=="S" start "" "%EXE_PATH%"
exit /b 0
