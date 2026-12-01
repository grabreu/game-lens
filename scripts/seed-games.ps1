param(
    [Parameter(Mandatory)]
    [string]$BaseUrl,

    [string]$Path = (Join-Path $PSScriptRoot '..\data\games.json')
)

$ErrorActionPreference = 'Stop'
$BaseUrl = $BaseUrl.TrimEnd('/')

function Invoke-Api($Method, $Uri, $Body = $null) {
    $params = @{ Method = $Method; Uri = $Uri; ContentType = 'application/json; charset=utf-8' }
    if ($null -ne $Body) {
        $params.Body = [System.Text.Encoding]::UTF8.GetBytes($Body)
    }

    for ($attempt = 1; ; $attempt++) {
        try {
            return Invoke-RestMethod @params
        }
        catch {
            if ($attempt -ge 5) { throw }
            Start-Sleep -Seconds (2 * $attempt)
        }
    }
}

$existing = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
$cursor = $null

do {
    $uri = "$BaseUrl/games?pageSize=100"
    if ($cursor) { $uri += "&cursor=$cursor" }

    $page = Invoke-Api 'GET' $uri
    foreach ($item in $page.items) { [void]$existing.Add($item.title) }
    $cursor = $page.nextCursor
} while ($cursor)

$games = Get-Content -Raw -Encoding UTF8 $Path | ConvertFrom-Json
$created = 0
$skipped = 0

foreach ($game in $games) {
    if ($existing.Contains($game.title)) {
        $skipped++
        continue
    }

    [void](Invoke-Api 'POST' "$BaseUrl/games" ($game | ConvertTo-Json -Depth 5))
    $created++

    if (($created % 50) -eq 0) { Write-Host "Created $created (skipped $skipped)" }
}

Write-Host "Done: created $created, skipped $skipped already present."
