<#
.SYNOPSIS
    Instala SiMaVeh en esta PC, con Docker, o actualiza la instalacion existente. Se puede repetir sin riesgo.
.DESCRIPTION
    Construye la imagen con el codigo commiteado de la API y del front (no con los cambios sin commitear), y la levanta
    junto con su base y sus backups. Los datos y los secretos de una instalacion anterior se conservan.
.PARAMETER RamaApi
    Rama, tag o commit del repositorio de la API (simaveh) a instalar.
.PARAMETER RamaUi
    Rama, tag o commit del repositorio del front (simaveh-ui) a instalar.
.PARAMETER RepoUi
    Carpeta del repositorio del front. Por defecto, la hermana de la API.
.PARAMETER Destino
    Carpeta de la instalacion: configuracion, secretos, scripts y backups.
.PARAMETER Puerto
    Puerto local. Solo se usa en la primera instalacion; despues vale el del .env.
.EXAMPLE
    powershell -ExecutionPolicy Bypass -File instalacion\instalar.ps1
#>
[CmdletBinding()]
param(
    [string]$RamaApi = 'main',
    [string]$RamaUi = 'main',
    [string]$RepoUi,
    [string]$Destino = (Join-Path $env:USERPROFILE 'SiMaVeh'),
    [int]$Puerto = 8090
)

$ErrorActionPreference = 'Stop'
$volumenDatos = 'simaveh-app-datos'
$repoApi = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
# No va como valor por defecto del parametro: Windows PowerShell 5.1 todavia no tiene ahi $PSScriptRoot.
if (-not $RepoUi) { $RepoUi = Join-Path $repoApi '..\simaveh-ui' }
$repoFront = (Resolve-Path $RepoUi).Path
$archivoEnv = Join-Path $Destino '.env'
$archivoCompose = Join-Path $Destino 'compose.yaml'

function Write-Paso([string]$Texto) { Write-Host "==> $Texto" -ForegroundColor Cyan }

function Invoke-Programa([string]$Programa, [string[]]$Argumentos) {
    & $Programa @Argumentos
    if ($LASTEXITCODE -ne 0) { throw "Fallo: $Programa $($Argumentos -join ' ') (codigo $LASTEXITCODE)" }
}

function Invoke-Compose([string[]]$Argumentos) {
    Invoke-Programa 'docker' (@('compose', '--project-directory', $Destino, '-f', $archivoCompose) + $Argumentos)
}

# Sin caracteres especiales: el valor va tal cual en el .env y en la cadena de conexion.
function New-Secreto([int]$Bytes) {
    $datos = New-Object byte[] $Bytes
    $generador = [Security.Cryptography.RandomNumberGenerator]::Create()
    try { $generador.GetBytes($datos) } finally { $generador.Dispose() }
    return -join ($datos | ForEach-Object { $_.ToString('x2') })
}

function Read-Env {
    $valores = @{}
    foreach ($linea in [IO.File]::ReadAllLines($archivoEnv)) {
        if ($linea -match '^\s*([A-Z_]+)=(.*)$') { $valores[$Matches[1]] = $Matches[2].Trim() }
    }
    return $valores
}

function Set-VersionInstalada([string]$Version) {
    $lineas = [IO.File]::ReadAllLines($archivoEnv) | ForEach-Object { if ($_ -match '^VERSION=') { "VERSION=$Version" } else { $_ } }
    [IO.File]::WriteAllLines($archivoEnv, [string[]]$lineas)
}

function Export-Codigo([string]$Repo, [string]$Rama, [string]$Carpeta) {
    $zip = "$Carpeta.zip"
    Invoke-Programa 'git' @('-C', $Repo, 'archive', '--format=zip', '-o', $zip, $Rama)
    Expand-Archive -Path $zip -DestinationPath $Carpeta
    Remove-Item $zip
}

function New-Acceso([string]$Carpeta) {
    $acceso = (New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path $Carpeta 'SiMaVeh.lnk'))
    $acceso.TargetPath = Join-Path $PSHOME 'powershell.exe'
    $acceso.Arguments = "-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$(Join-Path $Destino 'abrir.ps1')`""
    $acceso.WorkingDirectory = $Destino
    $acceso.IconLocation = Join-Path $Destino 'simaveh.ico'
    $acceso.WindowStyle = 7
    $acceso.Description = 'Mantenimientos vehiculares'
    $acceso.Save()
}

Write-Paso 'Verificando Docker'
Invoke-Programa 'docker' @('version', '--format', 'Docker {{.Server.Version}}')

$volumenes = @(& docker volume ls --quiet)
if ($LASTEXITCODE -ne 0) { throw 'No se pudieron consultar los volumenes de Docker.' }
$hayDatos = $volumenes -contains $volumenDatos
$hayEnv = Test-Path $archivoEnv
if ($hayDatos -and -not $hayEnv) {
    throw "Existe la base de una instalacion anterior (volumen $volumenDatos), pero falta su configuracion: $archivoEnv. Recuperar ese archivo: tiene la contrasena de la base."
}

$puertoUsado = if ($hayEnv) { [int](Read-Env)['PUERTO'] } else { $Puerto }
$propio = @(& docker ps --quiet --filter 'label=com.docker.compose.project=simaveh-app' --filter 'label=com.docker.compose.service=app')
if ($propio.Count -eq 0 -and (Get-NetTCPConnection -State Listen -LocalPort $puertoUsado -ErrorAction SilentlyContinue)) {
    throw "El puerto $puertoUsado ya lo usa otro programa. Elegir otro con -Puerto (o PUERTO en $archivoEnv, si ya estaba instalado)."
}

$temporal = Join-Path ([IO.Path]::GetTempPath()) ("simaveh-" + [Guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory $temporal | Out-Null
try {
    Write-Paso "Exportando el codigo (API: $RamaApi, front: $RamaUi)"
    $fuenteApi = Join-Path $temporal 'api'
    $fuenteFront = Join-Path $temporal 'front'
    Export-Codigo $repoApi $RamaApi $fuenteApi
    Export-Codigo $repoFront $RamaUi $fuenteFront
    $fuenteInstalacion = Join-Path $fuenteApi 'instalacion'
    if (-not (Test-Path (Join-Path $fuenteInstalacion 'Dockerfile'))) {
        throw "'$RamaApi' es anterior a la 0.23.0: no se puede instalar con Docker."
    }

    $commit = & git -C $repoApi rev-parse "$RamaApi^{commit}"
    $version = ([xml](Get-Content (Join-Path $fuenteApi 'Directory.Build.props') -Raw)).SelectSingleNode('//Version').InnerText
    $versionFront = (Get-Content (Join-Path $fuenteFront 'package.json') -Raw | ConvertFrom-Json).version

    Write-Paso "Construyendo la imagen (API $version, front $versionFront)"
    Invoke-Programa 'docker' @('build', '--tag', "simaveh-app:$version", '--file', (Join-Path $fuenteInstalacion 'Dockerfile'),
        '--build-context', "front-fuente=$fuenteFront", '--build-arg', "COMMIT=$commit",
        '--label', "simaveh.front=$versionFront", $fuenteApi)

    if ($hayDatos) {
        Write-Paso 'Guardando un backup antes de actualizar'
        Invoke-Compose @('up', '--detach', '--wait', 'postgres', 'backup')
        Invoke-Compose @('exec', '-T', 'backup', 'sh', '/datos.sh', 'guardar', 'antes-de-actualizar')
    }

    Write-Paso "Copiando la configuracion a $Destino"
    New-Item -ItemType Directory -Force $Destino, (Join-Path $Destino 'backups') | Out-Null
    foreach ($archivo in 'compose.yaml', 'datos.sh', 'abrir.ps1', 'restaurar.ps1', 'simaveh.ico') {
        Copy-Item (Join-Path $fuenteInstalacion $archivo) $Destino -Force
    }
    if ($hayEnv) {
        Set-VersionInstalada $version
    }
    else {
        [IO.File]::WriteAllLines($archivoEnv, [string[]]@(
            '# Configuracion de SiMaVeh en esta PC. Tiene secretos: no compartirlo ni borrarlo (sin la contrasena no se abre la base).',
            "VERSION=$version",
            "PUERTO=$Puerto",
            "POSTGRES_PASSWORD=$(New-Secreto 24)",
            "JWT_CLAVE=$(New-Secreto 48)",
            '# Carpeta de los backups. Puede ser otra de esta PC (ej. D:/Backups/SiMaVeh).',
            'CARPETA_BACKUPS=./backups'))
    }
    if (-not $hayDatos) { Invoke-Programa 'docker' @('volume', 'create', $volumenDatos) }

    Write-Paso 'Levantando SiMaVeh'
    Invoke-Compose @('up', '--detach', '--remove-orphans')
    # datos.sh es un archivo montado: si cambio, compose no lo nota y el servicio seguiria con el anterior.
    Invoke-Compose @('up', '--detach', '--force-recreate', '--no-deps', 'backup')
}
finally {
    Remove-Item $temporal -Recurse -Force -ErrorAction SilentlyContinue
}

# La primera vez crea la base y carga los datos iniciales.
$instalada = $null
$limite = (Get-Date).AddMinutes(3)
while ((Get-Date) -lt $limite) {
    try {
        $instalada = Invoke-RestMethod "http://127.0.0.1:$puertoUsado/version" -TimeoutSec 3
        break
    }
    catch { Start-Sleep -Seconds 1 }
}
if (-not $instalada) {
    throw "SiMaVeh no respondio en 3 minutos. Ver los logs: docker logs simaveh-app-app-1, y el volumen simaveh-app-logs."
}
if ($instalada.version -ne $version) { throw "Responde la version $($instalada.version), y se esperaba la $version." }

New-Acceso ([Environment]::GetFolderPath('Desktop'))
New-Acceso ([Environment]::GetFolderPath('Programs'))

Write-Host ''
Write-Host "SiMaVeh $($instalada.build) instalado: http://localhost:$puertoUsado (icono 'SiMaVeh' en el escritorio y el menu Inicio)." -ForegroundColor Green
if (-not $hayDatos) { Write-Host 'Entrar con admin / admin y cambiar la contrasena.' -ForegroundColor Yellow }
