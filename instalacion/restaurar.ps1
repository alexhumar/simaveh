<#
.SYNOPSIS
    Reemplaza los datos de SiMaVeh por los de un backup. Antes guarda un backup del estado actual.
.PARAMETER Archivo
    Nombre del backup, dentro de la carpeta de backups. Sin indicarlo, muestra los que hay.
.PARAMETER Confirmado
    No pide confirmacion.
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File restaurar.ps1 simaveh-diario-20270115-093000.dump
#>
[CmdletBinding()]
param([string]$Archivo, [switch]$Confirmado)

$ErrorActionPreference = 'Stop'

function Invoke-Compose([string[]]$Argumentos) {
    & docker compose --project-directory $PSScriptRoot -f (Join-Path $PSScriptRoot 'compose.yaml') @Argumentos
    if ($LASTEXITCODE -ne 0) { throw "Fallo: docker compose $($Argumentos -join ' ')" }
}

Invoke-Compose @('up', '--detach', '--wait', 'postgres', 'backup')
if (-not $Archivo) {
    Write-Host 'Backups disponibles (indicar uno: restaurar.ps1 <archivo>):'
    Invoke-Compose @('exec', '-T', 'backup', 'sh', '-c', 'cd /backups && ls -1t *.dump')
    exit
}

$Archivo = Split-Path $Archivo -Leaf
Invoke-Compose @('exec', '-T', 'backup', 'test', '-f', "/backups/$Archivo")
if (-not $Confirmado) {
    Write-Host "Se van a reemplazar TODOS los datos actuales de SiMaVeh por los de $Archivo." -ForegroundColor Yellow
    if ((Read-Host 'Escribir SI para continuar') -cne 'SI') { Write-Host 'Cancelado: no se cambio nada.'; exit }
}

Invoke-Compose @('stop', 'app')
try {
    Invoke-Compose @('exec', '-T', 'backup', 'sh', '/datos.sh', 'guardar', 'antes-de-restaurar')
    Invoke-Compose @('exec', '-T', 'backup', 'sh', '/datos.sh', 'restaurar', $Archivo)
}
finally { Invoke-Compose @('up', '--detach', 'app') }
Write-Host 'Listo: los datos son los del backup. SiMaVeh vuelve a estar disponible en unos segundos.' -ForegroundColor Green
