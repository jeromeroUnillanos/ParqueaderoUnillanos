#!/usr/bin/env pwsh
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Write-Host "Starting test Postgres via docker-compose..."
docker compose -f docker-compose.test.yml up -d

Write-Host "Waiting for postgres to be healthy (max ~60s)..."
$max = 60
$i = 0
while ($i -lt $max) {
    $status = docker inspect --format='{{json .State.Health.Status}}' $(docker-compose -f docker-compose.test.yml ps -q db) 2>$null | Out-String
    if ($status -match '"healthy"') { break }
    Start-Sleep -Seconds 1
    $i++
}

if ($i -ge $max) {
    Write-Error "Postgres did not become healthy in time. Check docker logs."
    docker compose -f docker-compose.test.yml logs db
    exit 1
}

Write-Host "Postgres is healthy. Running tests..."

$env:TEST_POSTGRES_CONN = 'Host=localhost;Port=5432;Database=parqueadero_test;Username=postgres;Password=postgres'

dotnet test .\Parqueadero.Tests\Parqueadero.Tests.csproj --logger:"console;verbosity=minimal"
$exitCode = $LASTEXITCODE

Write-Host "Bringing down test services..."
docker compose -f docker-compose.test.yml down -v

exit $exitCode
