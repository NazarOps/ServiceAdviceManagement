param(
    [string] $PublishDirectory = (Join-Path $PSScriptRoot '../obj/publish'),
    [int] $Port = 5210
)

$ErrorActionPreference = 'Stop'
$publishPath = (Resolve-Path -LiteralPath $PublishDirectory).Path
$indexPath = Join-Path $publishPath 'wwwroot/index.html'
if (!(Test-Path -LiteralPath $indexPath)) { throw 'Publish the API and React frontend first.' }
if (Test-Path -LiteralPath (Join-Path $publishPath 'appsettings.Development.json')) {
    throw 'The published package contains local development settings.'
}

$listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback, $Port)
try { $listener.Start() } finally { $listener.Stop() }

# Only static files and unauthenticated routes are checked. No database is used.
$environment = @{
    ASPNETCORE_ENVIRONMENT = 'Testing'
    ConnectionStrings__ServiceAdviceManagementDb = 'Host=localhost;Database=unused_publish_smoke;Username=unused'
    Jwt__Key = [Convert]::ToBase64String([Guid]::NewGuid().ToByteArray() + [Guid]::NewGuid().ToByteArray() + [Guid]::NewGuid().ToByteArray())
    Database__MigrateOnStartup = 'false'
    Demo__Seed = 'false'
}
$previous = @{}
$server = $null
try {
    try {
        foreach ($key in $environment.Keys) {
            $previous[$key] = [Environment]::GetEnvironmentVariable($key, 'Process')
            [Environment]::SetEnvironmentVariable($key, $environment[$key], 'Process')
        }
        $startOptions = @{
            FilePath = 'dotnet'
            ArgumentList = @('ServiceAdviceManagement.API.dll', '--urls', "http://127.0.0.1:$Port")
            WorkingDirectory = $publishPath
            RedirectStandardOutput = (Join-Path $publishPath '../publish-smoke.stdout.log')
            RedirectStandardError = (Join-Path $publishPath '../publish-smoke.stderr.log')
            PassThru = $true
        }
        if ($env:OS -eq 'Windows_NT') { $startOptions.WindowStyle = 'Hidden' }
        $server = Start-Process @startOptions
    } finally {
        foreach ($key in $previous.Keys) {
            [Environment]::SetEnvironmentVariable($key, $previous[$key], 'Process')
        }
    }

    $baseUrl = "http://127.0.0.1:$Port"
    $ready = $false
    for ($attempt = 0; $attempt -lt 40; $attempt++) {
        if ($server.HasExited) { throw 'Published API exited; inspect obj/publish-smoke.stderr.log.' }
        try {
            $health = Invoke-WebRequest -UseBasicParsing -Uri "$baseUrl/api/health" -TimeoutSec 2
            if ($health.StatusCode -eq 200) { $ready = $true; break }
        } catch { Start-Sleep -Milliseconds 500 }
    }
    if (!$ready) { throw 'Published API did not become ready.' }

    function Assert-Status([string] $Path, [int] $Expected, [string] $Method = 'GET') {
        $response = $null
        try {
            $response = Invoke-WebRequest -UseBasicParsing -Uri "$baseUrl$Path" -Method $Method -TimeoutSec 5
            $status = [int] $response.StatusCode
        } catch {
            if ($null -eq $_.Exception.Response) { throw }
            $status = [int] $_.Exception.Response.StatusCode
        }
        if ($status -ne $Expected) { throw "$Method $Path returned $status; expected $Expected." }
        return $response
    }

    $index = Assert-Status '/' 200
    $indexHtml = [Text.Encoding]::UTF8.GetString($index.RawContentStream.ToArray())
    if ($indexHtml -cne [IO.File]::ReadAllText($indexPath)) { throw 'The published React index was not served.' }
    $assets = [regex]::Matches($indexHtml, '(?:src|href)="(/assets/[^"]+)"')
    if ($assets.Count -lt 2) { throw 'React script and stylesheet references are missing.' }
    foreach ($asset in $assets) {
        $response = Assert-Status $asset.Groups[1].Value 200
        if (!$response.Content) { throw 'An asset is empty.' }
    }
    $fallback = Assert-Status '/advice/demo' 200
    $fallbackHtml = [Text.Encoding]::UTF8.GetString($fallback.RawContentStream.ToArray())
    if ($fallbackHtml -cne $indexHtml) { throw 'SPA navigation did not return the React index.' }
    $null = Assert-Status '/api/unknown-route' 404
    $null = Assert-Status '/api/advice' 401
    $null = Assert-Status '/api/health' 405 'POST'
    Write-Output 'Published API and React passed: index, assets, SPA fallback, API 404, unauthenticated 401 and method 405.'
} finally {
    if ($null -ne $server -and !$server.HasExited) {
        Stop-Process -Id $server.Id
        $server.WaitForExit()
    }
}
