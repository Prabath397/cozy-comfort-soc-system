$php = "C:\wamp64\bin\php\php8.4.15\php.exe"
$clientRoot = Join-Path $PSScriptRoot "../client"

if (-not (Test-Path $php)) {
    Write-Error "PHP executable not found at $php. Update this script with your PHP path."
    exit 1
}

& $php -S localhost:8080 -t $clientRoot
