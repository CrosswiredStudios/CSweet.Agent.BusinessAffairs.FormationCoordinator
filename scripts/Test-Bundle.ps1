param([string]$PackageSource)
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    $manifest = Get-Content -LiteralPath csweet-plugin.json -Raw | ConvertFrom-Json
    $project = $manifest.runtime.projectPath
    $version = $manifest.version
    $name = [IO.Path]::GetFileNameWithoutExtension($project)
    if (([xml](Get-Content -LiteralPath $project -Raw)).Project.PropertyGroup.Version -ne $version) { throw 'Project version mismatch' }
    if ((Get-Content -LiteralPath "releases/$version.md" -First 1) -ne "# $version") { throw 'Release heading mismatch' }
    $feed = @()
    if ($PackageSource) { $feed = @("-p:RestoreSources=$PackageSource", '-p:NuGetAudit=false') }
    dotnet test -c Release @feed
    if ($LASTEXITCODE) { throw 'Agent tests failed' }
    dotnet run --project $project -c Release --no-build -- --self-test
    if ($LASTEXITCODE) { throw 'Manifest self-test failed' }
    $output = "artifacts/publish-$([guid]::NewGuid().ToString('N'))"
    dotnet publish $project -c Release -r linux-x64 --self-contained false -o $output @feed
    if ($LASTEXITCODE) { throw 'Publish failed' }
    $published = Join-Path $output 'csweet-plugin.json'
    if ((Get-FileHash $published).Hash -ne (Get-FileHash csweet-plugin.json).Hash) { throw 'Bundled manifest differs' }
    $bundle = "artifacts/$name-$version-linux-x64.csab"
    python scripts/pack-csab.py pack --manifest csweet-plugin.json --publish-dir $output --out $bundle
    if ($LASTEXITCODE) { throw 'Pack failed' }
    python scripts/pack-csab.py verify --bundle $bundle
    if ($LASTEXITCODE) { throw 'Bundle verification failed' }
    (Get-FileHash $bundle).Hash.ToLowerInvariant() + '  ' + (Split-Path $bundle -Leaf) |
        Set-Content -Encoding ascii -LiteralPath "$bundle.sha256"
} finally {
    Pop-Location
}
