@echo off
chcp 65001 >nul
if exist "%LOCALAPPDATA%\GameBoosterPro\Uninstall.exe" (
    start "" "%LOCALAPPDATA%\GameBoosterPro\Uninstall.exe" --uninstall
    exit /b 0
)
echo Desinstalador grafico nao encontrado. Removendo atalhos e registro...
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\PCBoosterPro" /f >nul 2>&1
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Run" /v "PCBoosterPro" /f >nul 2>&1
if exist "%USERPROFILE%\Desktop\PC Booster Pro.lnk" del /f /q "%USERPROFILE%\Desktop\PC Booster Pro.lnk"
if exist "%USERPROFILE%\Desktop\PC Booster.lnk" del /f /q "%USERPROFILE%\Desktop\PC Booster.lnk"
if exist "%APPDATA%\Microsoft\Windows\Start Menu\Programs\PC Booster Pro.lnk" del /f /q "%APPDATA%\Microsoft\Windows\Start Menu\Programs\PC Booster Pro.lnk"
echo PC Booster Pro removido do sistema.
pause
exit /b 0
