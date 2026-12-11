@echo off
setlocal EnableExtensions
chcp 65001 >nul
title Assistente de Atalho - TOTVS Protheus
color 0B

rem Variaveis de caminhos do Windows definidas fora de blocos IF.
set "PF86=%ProgramFiles(x86)%"
set "PF64=%ProgramFiles%"

:inicio
cls
echo.
echo  ============================================================
echo                  ASSISTENTE DE ATALHO
echo                       TOTVS PROTHEUS
echo  ============================================================
echo.
echo  Informe os dados para criar o atalho do WebAgent.
echo.

set "AGENT="
set /p "AGENT=  Versao do WebAgent (ex.: web-agent-1.1.1): "
if not defined AGENT goto erro_agent
set "AGENT=%AGENT:"=%"

echo.
set "ERP="
set /p "ERP=  Endereco do ERP (ex.: https://servidor/webapp/): "
if not defined ERP goto erro_erp
set "ERP=%ERP:"=%"

if /i "%ERP:~0,7%"=="http://" goto url_ok
if /i "%ERP:~0,8%"=="https://" goto url_ok
goto erro_url

:url_ok
cls
echo.
echo  ============================================================
echo                     SELECIONE O NAVEGADOR
echo  ============================================================
echo.
echo       [1]  Google Chrome
echo       [2]  Microsoft Edge
echo       [3]  Mozilla Firefox
echo.
set "BROWSER_OPTION="
set /p "BROWSER_OPTION=  Sua escolha (1, 2 ou 3): "

if "%BROWSER_OPTION%"=="1" goto navegador_chrome
if "%BROWSER_OPTION%"=="2" goto navegador_edge
if "%BROWSER_OPTION%"=="3" goto navegador_firefox
goto erro_opcao

:navegador_chrome
set "BROWSER_NAME=Google Chrome"
set "BROWSER=%PF64%\Google\Chrome\Application\chrome.exe"
if exist "%BROWSER%" goto navegador_ok
set "BROWSER=%PF86%\Google\Chrome\Application\chrome.exe"
if exist "%BROWSER%" goto navegador_ok
set "BROWSER=%LOCALAPPDATA%\Google\Chrome\Application\chrome.exe"
if exist "%BROWSER%" goto navegador_ok
goto erro_browser

:navegador_edge
set "BROWSER_NAME=Microsoft Edge"
set "BROWSER=%PF86%\Microsoft\Edge\Application\msedge.exe"
if exist "%BROWSER%" goto navegador_ok
set "BROWSER=%PF64%\Microsoft\Edge\Application\msedge.exe"
if exist "%BROWSER%" goto navegador_ok
set "BROWSER=%LOCALAPPDATA%\Microsoft\Edge\Application\msedge.exe"
if exist "%BROWSER%" goto navegador_ok
goto erro_browser

:navegador_firefox
set "BROWSER_NAME=Mozilla Firefox"
set "BROWSER=%PF64%\Mozilla Firefox\firefox.exe"
if exist "%BROWSER%" goto navegador_ok
set "BROWSER=%PF86%\Mozilla Firefox\firefox.exe"
if exist "%BROWSER%" goto navegador_ok
set "BROWSER=%LOCALAPPDATA%\Mozilla Firefox\firefox.exe"
if exist "%BROWSER%" goto navegador_ok
goto erro_browser

:navegador_ok
set "AGENT_EXE=%LOCALAPPDATA%\Programs\%AGENT%\web-agent.exe"
if not exist "%AGENT_EXE%" goto erro_webagent

rem Usa a localizacao conhecida pelo Windows para a Area de Trabalho,
rem incluindo redirecionamento de pasta e OneDrive.
set "DESKTOP="
for /f "usebackq delims=" %%D in (`powershell -NoProfile -Command "[Environment]::GetFolderPath('Desktop')"`) do set "DESKTOP=%%D"
if not defined DESKTOP goto erro_desktop
if not exist "%DESKTOP%" goto erro_desktop

cls
echo.
echo  ============================================================
echo                       NOME DO ATALHO
echo  ============================================================
echo.
set "SHORTCUT_NAME="
set /p "SHORTCUT_NAME=  Digite o nome do atalho: "
if not defined SHORTCUT_NAME goto erro_nome
set "SHORTCUT_NAME=%SHORTCUT_NAME:"=%"

set "BAT_AGENT_EXE=%AGENT_EXE%"
set "BAT_ERP=%ERP%"
set "BAT_SHORTCUT=%DESKTOP%\%SHORTCUT_NAME%.lnk"
set "BAT_BROWSER=%BROWSER%"

cls
echo.
echo  ============================================================
echo                       CONFIRME OS DADOS
echo  ============================================================
echo.
echo   WebAgent : %AGENT%
echo   ERP      : %ERP%
echo   Navegador: %BROWSER_NAME%
echo   Atalho   : %SHORTCUT_NAME%
echo   Destino  : Area de Trabalho do usuario atual
echo.
set "CONFIRM="
set /p "CONFIRM=  Criar o atalho agora? (S/N): "
if /i not "%CONFIRM%"=="S" goto cancelado

rem PowerShell cria o .lnk e preserva as aspas exigidas pelo WebAgent.
powershell -NoProfile -ExecutionPolicy Bypass -Command "$ErrorActionPreference='Stop'; $ws=New-Object -ComObject WScript.Shell; $s=$ws.CreateShortcut($env:BAT_SHORTCUT); $s.TargetPath=$env:BAT_AGENT_EXE; $s.Arguments='launch ' + [char]34 + $env:BAT_ERP + [char]34 + ' --browser=' + [char]34 + $env:BAT_BROWSER + [char]34; $s.WorkingDirectory=Split-Path -Parent $env:BAT_AGENT_EXE; $s.Description='TOTVS Protheus - ' + $env:BAT_ERP; $s.Save()"

if errorlevel 1 goto erro_criacao
if not exist "%BAT_SHORTCUT%" goto erro_criacao

cls
echo.
echo  ============================================================
echo                   ATALHO CRIADO COM SUCESSO
echo  ============================================================
echo.
echo   Nome      : %SHORTCUT_NAME%
echo   Navegador : %BROWSER_NAME%
echo   Local     : Area de Trabalho
echo.
echo  O atalho esta pronto para uso.
goto finalizar

:erro_agent
call :mensagem_erro "Informe a versao do WebAgent."
goto finalizar

:erro_erp
call :mensagem_erro "Informe o endereco do ERP."
goto finalizar

:erro_url
call :mensagem_erro "A URL deve comecar com http:// ou https://."
goto finalizar

:erro_opcao
call :mensagem_erro "Opcao invalida. Escolha 1, 2 ou 3."
goto finalizar

:erro_browser
call :mensagem_erro "%BROWSER_NAME% nao foi encontrado nos caminhos padrao."
goto finalizar

:erro_webagent
call :mensagem_erro "WebAgent nao encontrado na pasta do usuario atual: %AGENT_EXE%"
goto finalizar

:erro_desktop
call :mensagem_erro "Nao foi possivel localizar a Area de Trabalho do usuario."
goto finalizar

:erro_nome
call :mensagem_erro "Informe o nome que deseja dar ao atalho."
goto finalizar

:erro_criacao
call :mensagem_erro "O Windows nao conseguiu criar o arquivo de atalho."
goto finalizar

:cancelado
cls
echo.
echo  Operacao cancelada. Nenhum atalho foi criado.
goto finalizar

:mensagem_erro
cls
echo.
echo  ============================================================
echo                           ATENCAO
echo  ============================================================
echo.
echo   %~1
echo.
exit /b

:finalizar
echo.
echo  Pressione qualquer tecla para fechar...
pause >nul
endlocal
