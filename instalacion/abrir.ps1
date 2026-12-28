<#
.SYNOPSIS
    Abre SiMaVeh en su propia ventana. Lo ejecutan los accesos directos. Si todavia no responde (la PC recien arranca, o
    Docker esta cerrado), inicia lo que falte y espera.
#>
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms, System.Drawing

$puerto = 8090
foreach ($linea in [IO.File]::ReadAllLines((Join-Path $PSScriptRoot '.env'))) {
    if ($linea -match '^PUERTO=(\d+)') { $puerto = [int]$Matches[1] }
}

function Test-SiMaVeh {
    try { return (Invoke-RestMethod "http://127.0.0.1:$puerto/version" -TimeoutSec 2).aplicacion -eq 'SiMaVeh' }
    catch { return $false }
}

function Open-Ventana {
    $url = "http://localhost:$puerto"
    $edge = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe", "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe" |
        Where-Object { Test-Path $_ } | Select-Object -First 1
    if ($edge) { Start-Process $edge "--app=$url" } else { Start-Process $url }
}

function Invoke-Docker([string]$Argumentos) {
    Start-Process docker $Argumentos -WindowStyle Hidden -WorkingDirectory $PSScriptRoot -PassThru
}

# Sin congelar el aviso mientras se espera.
function Wait-Segundos([double]$Segundos) {
    $fin = (Get-Date).AddSeconds($Segundos)
    while ((Get-Date) -lt $fin) { [Windows.Forms.Application]::DoEvents(); Start-Sleep -Milliseconds 100 }
}

if (Test-SiMaVeh) { Open-Ventana; exit }

$aviso = New-Object Windows.Forms.Form -Property @{
    Text = 'SiMaVeh'; ClientSize = New-Object Drawing.Size(340, 80); StartPosition = 'CenterScreen'
    FormBorderStyle = 'FixedDialog'; MaximizeBox = $false; MinimizeBox = $false
    Icon = New-Object Drawing.Icon (Join-Path $PSScriptRoot 'simaveh.ico')
}
$aviso.Controls.Add((New-Object Windows.Forms.Label -Property @{
    Text = 'Iniciando SiMaVeh. Puede tardar un par de minutos.'; Dock = 'Fill'; TextAlign = 'MiddleCenter'
}))
$aviso.Show()

$listo = $false
try {
    # "desktop start" no hace nada si Docker ya esta abierto. "up" cubre que la aplicacion se haya detenido a mano.
    [void](Invoke-Docker 'desktop start')
    $limite = (Get-Date).AddMinutes(3)
    $arranque = $null
    while ((Get-Date) -lt $limite -and $aviso.Visible) {
        if (Test-SiMaVeh) { $listo = $true; break }
        if (-not $arranque -or ($arranque.HasExited -and $arranque.ExitCode -ne 0)) { $arranque = Invoke-Docker 'compose up --detach' }
        Wait-Segundos 2
    }
    $cancelado = -not $aviso.Visible
}
finally { $aviso.Close() }

if ($listo) { Open-Ventana }
elseif (-not $cancelado) {
    [void][Windows.Forms.MessageBox]::Show(
        "SiMaVeh no respondio en 3 minutos.`n`nAbrir Docker Desktop, esperar a que diga que esta en ejecucion y volver a intentar.",
        'SiMaVeh', 'OK', 'Warning')
}
