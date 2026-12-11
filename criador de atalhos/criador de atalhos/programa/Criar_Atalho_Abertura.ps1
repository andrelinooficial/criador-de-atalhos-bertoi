# Cria o atalho portavel "Criador de Atalhos TOTVS.lnk" ao lado da pasta "programa".
# Usa caminho relativo, "Iniciar em" vazio e icone nativo do Windows (%SystemRoot%\System32\shell32.dll,14),
# para funcionar e manter o icone mesmo se a pasta for movida ou copiada para outro computador.
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$lnkPath = Join-Path (Split-Path -Parent $here) 'Criador de Atalhos TOTVS.lnk'
$ws = New-Object -ComObject WScript.Shell
$s = $ws.CreateShortcut($lnkPath)
$s.TargetPath = '%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe'
$s.Arguments = '-NoProfile -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File "programa\Iniciar.ps1"'
$s.WorkingDirectory = ''
$s.WindowStyle = 7
$s.IconLocation = '%SystemRoot%\System32\shell32.dll,14'
$s.Description = 'Criador de Atalhos TOTVS (WebAgent)'
$s.Save()
Write-Host "Atalho portavel criado: $lnkPath"
