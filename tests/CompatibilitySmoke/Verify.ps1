param(
    [string] $Configuration = 'Release',
    [string] $ExpectedVersion = '2.0.1'
)

$ErrorActionPreference = 'Stop'
$repository = Resolve-Path (Join-Path $PSScriptRoot '../..')
$output = Join-Path $repository 'artifacts/compatibility/net10.0/1.2.5'
$client = Join-Path $output 'CompatibilitySmoke.dll'
$library = Join-Path $repository "src/Enaxos.MusicTheory/bin/$Configuration/net10.0/Enaxos.MusicTheory.dll"

Push-Location -LiteralPath $repository
try {
    dotnet build (Join-Path $PSScriptRoot 'CompatibilitySmoke.csproj') --configuration $Configuration --no-incremental --output $output -m:1
    if ($LASTEXITCODE -ne 0) { throw 'The 1.2.5 client could not be built.' }

    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'The API compatibility tool could not be restored.' }

    $assets = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'obj/project.assets.json') -Raw | ConvertFrom-Json
    foreach ($baseline in '1.2.0', '1.2.5') {
        $relativePath = "enaxos.musictheory/$baseline/lib/net8.0/Enaxos.MusicTheory.dll"
        $contract = $assets.packageFolders.PSObject.Properties.Name |
            ForEach-Object { Join-Path $_ $relativePath } |
            Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } |
            Select-Object -First 1
        if (-not $contract) { throw "The published $baseline assembly was not restored." }

        dotnet tool run apicompat -- --left $contract --right $library --enable-rule-cannot-change-parameter-name
        if ($LASTEXITCODE -ne 0) { throw "The public API changed incompatibly from $baseline." }
        Write-Output "The public API is compatible with $baseline."
    }

    dotnet $client '1.2.5'
    if ($LASTEXITCODE -ne 0) { throw 'The client failed against its original library.' }

    Copy-Item -LiteralPath $library -Destination (Join-Path $output 'Enaxos.MusicTheory.dll') -Force
    dotnet $client $ExpectedVersion
    if ($LASTEXITCODE -ne 0) { throw 'The precompiled client failed against the new library.' }
}
finally {
    Pop-Location
}
