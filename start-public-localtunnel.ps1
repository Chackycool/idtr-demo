param(
    [Parameter(Mandatory = $false)]
    [string]$AccessCode
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = "IDTR.Demo\IDTR.Demo.csproj"
$logs = Join-Path $root "logs"
$npx = "D:\node.js\npx.cmd"

if (-not (Test-Path -LiteralPath $npx)) {
    $npxCommand = Get-Command npx.cmd -ErrorAction SilentlyContinue
    if (-not $npxCommand) {
        throw "npx.cmd was not found. Install Node.js 18 or newer."
    }
    $npx = $npxCommand.Source
}

if ([string]::IsNullOrWhiteSpace($AccessCode)) {
    $AccessCode = Read-Host "Enter a shared room access code"
}

if ($AccessCode.Length -lt 10) {
    throw "The room access code must contain at least 10 characters."
}

New-Item -ItemType Directory -Path $logs -Force | Out-Null

$env:DOTNET_CLI_HOME = Join-Path $root ".dotnet-cli"
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:Collaboration__AccessCode = $AccessCode

$app = Start-Process dotnet `
    -ArgumentList @("run", "--project", $project, "--no-build", "--urls", "http://127.0.0.1:5160") `
    -WorkingDirectory $root `
    -RedirectStandardOutput (Join-Path $logs "app.log") `
    -RedirectStandardError (Join-Path $logs "app-error.log") `
    -WindowStyle Hidden `
    -PassThru

try {
    $started = $false
    for ($attempt = 0; $attempt -lt 30; $attempt++) {
        if ($app.HasExited) {
            throw "IDTR.Demo exited. Check logs\app-error.log."
        }

        if (Test-NetConnection -ComputerName 127.0.0.1 -Port 5160 -InformationLevel Quiet -WarningAction SilentlyContinue) {
            $started = $true
            break
        }
        Start-Sleep -Seconds 1
    }

    if (-not $started) {
        throw "IDTR.Demo did not open port 5160 within 30 seconds."
    }

    Write-Host "IDTR.Demo is running. Keep this window open." -ForegroundColor Green
    Write-Host "LocalTunnel will print a public HTTPS URL below." -ForegroundColor Cyan
    Write-Host "Share the URL and room code. Every participant must use a unique name." -ForegroundColor Cyan
    Write-Host "On the LocalTunnel warning page, enter the host IP displayed on that page." -ForegroundColor Cyan
    Write-Host "Press Ctrl+C to stop the tunnel and the app." -ForegroundColor Yellow

    & $npx --yes localtunnel@2.0.2 --port 5160 --local-host 127.0.0.1
}
finally {
    if (-not $app.HasExited) {
        Stop-Process -Id $app.Id -Force
    }
}
