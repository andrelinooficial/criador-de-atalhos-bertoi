# Executa o Criador de Atalhos TOTVS sem precisar do .exe
# (compila o codigo em memoria usando o PowerShell, que e assinado pela Microsoft).
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$ico  = Join-Path $here 'app.ico'

try {
    $code = [System.IO.File]::ReadAllText((Join-Path $here 'CriadorAtalhosTOTVS.cs'), [System.Text.Encoding]::UTF8)
    Add-Type -TypeDefinition $code -Language CSharp -ReferencedAssemblies System.Drawing, System.Windows.Forms
    [TotvsAtalhos.Program]::IconPath = $ico
    [TotvsAtalhos.Program]::Main()
}
catch {
    Add-Type -AssemblyName System.Windows.Forms
    [System.Windows.Forms.MessageBox]::Show("Nao foi possivel iniciar o Criador de Atalhos - Bertoi Informática.`n`n" + $_.Exception.Message,
        'Criador de Atalhos - Bertoi Informática', 'OK', 'Error') | Out-Null
}
