param(
    [Parameter(Mandatory = $false)]
    [string]$AccessCode
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = "IDTR.Demo\IDTR.Demo.csproj"
$logs = Join-Path $root "logs"
$ssh = "C:\Windows\System32\OpenSSH\ssh.exe"
$knownHosts = "tools\pinggy_known_hosts"

Set-Location -LiteralPath $root

if (-not (Test-Path -LiteralPath $ssh)) {
    throw "Windows OpenSSH Client was not found."
}

if ([string]::IsNullOrWhiteSpace($AccessCode)) {
    $AccessCode = Read-Host "Enter a shared room access code"
}

if ($AccessCode.Length -lt 10) {
    throw "The room access code must contain at least 10 characters."
}

New-Item -ItemType Directory -Path $logs -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $root "tools") -Force | Out-Null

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
    Write-Host "Pinggy will print public HTTP and HTTPS URLs below." -ForegroundColor Cyan
    Write-Host "Share the HTTPS URL and room code. Use a unique name per participant." -ForegroundColor Cyan
    Write-Host "If asked for a password, press Enter without typing one." -ForegroundColor Cyan
    Write-Host "Press Ctrl+C to stop the tunnel and the app." -ForegroundColor Yellow

    $sshArguments = @(
        "-T",
        "-p", "443",
        "-o", "StrictHostKeyChecking=accept-new",
        "-o", "UserKnownHostsFile=$knownHosts",
        "-o", "ServerAliveInterval=30",
        "-o", "ExitOnForwardFailure=yes",
        "-l", "tunnel",
        "-R", "0:127.0.0.1:5160",
        "free.pinggy.io"
    )
    & $ssh @sshArguments
}
finally {
    if (-not $app.HasExited) {
        Stop-Process -Id $app.Id -Force
    }
}
