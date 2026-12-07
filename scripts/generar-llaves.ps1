[CmdletBinding()]
param([switch]$Forzar)

$ErrorActionPreference = 'Stop'

$secrets = Join-Path (Split-Path -Parent $PSScriptRoot) 'secrets'
$privada = Join-Path $secrets 'jwt-privada.pem'
$publica = Join-Path $secrets 'jwt-publica.pem'

if ((Test-Path $privada) -and -not $Forzar) {
    Write-Host "Las llaves ya existen en $secrets. Usa -Forzar para regenerarlas."
    return
}

$openssl = (Get-Command openssl -ErrorAction SilentlyContinue).Source
if (-not $openssl) {
    $openssl = Join-Path $env:ProgramFiles 'Git\usr\bin\openssl.exe'
    if (-not (Test-Path $openssl)) { throw 'No se encontró openssl. Instala Git para Windows o agrega openssl al PATH.' }
}

New-Item -ItemType Directory -Force -Path $secrets | Out-Null

& $openssl genpkey -algorithm RSA -pkeyopt rsa_keygen_bits:3072 -out $privada
if ($LASTEXITCODE -ne 0) { throw 'openssl no pudo generar la llave privada.' }

& $openssl pkey -in $privada -pubout -out $publica
if ($LASTEXITCODE -ne 0) { throw 'openssl no pudo extraer la llave pública.' }

Write-Host "Llaves generadas:`n  $privada`n  $publica"
