param(
    [string]$ConfigDirectory = 'D:\free-folder'
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$compose = @(
    'compose', '--project-name', 'free-folder',
    '--project-directory', $projectRoot,
    '--env-file', (Join-Path $ConfigDirectory '.env'),
    '-f', (Join-Path $ConfigDirectory 'docker-compose.yml'),
    '-f', (Join-Path $projectRoot 'docker-compose.yml')
)

& docker @compose up -d --wait postgres
if ($LASTEXITCODE -ne 0) { throw 'Failed to start local PostgreSQL.' }

& docker @compose run --rm migrate
if ($LASTEXITCODE -ne 0) { throw 'Database migration failed.' }

& docker @compose up -d --no-build api
if ($LASTEXITCODE -ne 0) { throw 'Failed to start API.' }
