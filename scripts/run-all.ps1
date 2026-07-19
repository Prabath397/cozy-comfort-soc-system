# Start both API and PHP client in separate windows
# Usage: powershell -ExecutionPolicy Bypass -File scripts/run-all.ps1

$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path

Write-Host "Starting Cozy Comfort full stack..." -ForegroundColor Green
Write-Host ""

# Start API in a new window
Write-Host "Starting .NET API on http://localhost:5088..." -ForegroundColor Cyan
$apiScript = Join-Path $scriptPath "run-api.ps1"
$apiArgs = "-NoExit", "-ExecutionPolicy", "Bypass", "-File", $apiScript
Start-Process -FilePath pwsh -ArgumentList $apiArgs

# Wait a moment for API to start
Start-Sleep -Seconds 3

# Start PHP Client in a new window
Write-Host "Starting PHP client on http://localhost:8080..." -ForegroundColor Cyan
$clientScript = Join-Path $scriptPath "run-client.ps1"
$clientArgs = "-NoExit", "-ExecutionPolicy", "Bypass", "-File", $clientScript
Start-Process -FilePath pwsh -ArgumentList $clientArgs

Write-Host ""
Write-Host "Both servers are starting in separate windows" -ForegroundColor Green
Write-Host ""
Write-Host "Customer website:" -ForegroundColor Yellow
Write-Host "  http://localhost:8080/customer-site/index.php"
Write-Host ""
Write-Host "Seller dashboard:" -ForegroundColor Yellow
Write-Host "  http://localhost:8080/seller-admin/login.php"
Write-Host "  Username: seller | Password: seller123"
Write-Host ""
Write-Host "Distributor dashboard:" -ForegroundColor Yellow
Write-Host "  http://localhost:8080/distributor-admin/login.php"
Write-Host "  Username: distributor | Password: distributor123"
Write-Host ""
Write-Host "Manufacturer dashboard:" -ForegroundColor Yellow
Write-Host "  http://localhost:8080/manufacturer-admin/login.php"
Write-Host "  Username: manufacturer | Password: manufacturer123"
Write-Host ""
Write-Host "API Documentation:" -ForegroundColor Yellow
Write-Host "  http://localhost:5088/api/docs"
