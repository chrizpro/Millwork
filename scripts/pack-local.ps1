<#
.SYNOPSIS
Builds Millwork into a local NuGet feed and verifies the package consumer.
.EXAMPLE
.\scripts\pack-local.ps1 -RunPlayground
#>
[CmdletBinding()]
param(
    [string] $FeedPath = (Join-Path ([Environment]::GetFolderPath('UserProfile')) '.nuget\local-feed'),
    [switch] $SkipVerification,
    [switch] $RunPlayground
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Invoke-DotNet {
    param([string[]] $Arguments)
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet $($Arguments[0]) failed (exit code $LASTEXITCODE)."
    }
}

$repoRoot = Split-Path $PSScriptRoot -Parent
$millworkProject = Join-Path $repoRoot 'Millwork\Millwork.csproj'
$desktopProject = Join-Path $repoRoot 'Millwork.Playground.Desktop\Millwork.Playground.Desktop.csproj'
[xml] $buildProps = Get-Content -LiteralPath (Join-Path $repoRoot 'Directory.Build.props') -Raw
$baseVersion = [string] $buildProps.Project.PropertyGroup.Version
# Keep local consumers pinned to one version; refresh its cache after replacing the package.
$version = "$baseVersion-local"
if ($version -notmatch '^\d+\.\d+\.\d+-local$') {
    throw 'Expected a major.minor.patch version in Directory.Build.props.'
}
$outputPath = Join-Path $repoRoot "artifacts\nuget\$version"
$FeedPath = [IO.Path]::GetFullPath($FeedPath)
$null = New-Item -ItemType Directory -Path $outputPath, $FeedPath -Force
$packageName = "Millwork.$version.nupkg"

Write-Host "Packing Millwork $version (Release)..."
Invoke-DotNet -Arguments @('pack', $millworkProject, '--configuration', 'Release', '--output', $outputPath, "-p:PackageVersion=$version")
$packagePath = Join-Path $outputPath $packageName
if (-not (Test-Path -LiteralPath $packagePath)) {
    throw "Pack did not produce the expected package: $packagePath"
}
Get-ChildItem -LiteralPath $outputPath -File | Where-Object { $_.Extension -in '.nupkg', '.snupkg' } |
    ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination $FeedPath -Force }

# NuGet otherwise reuses the extracted DLL for this same ID/version, even after a force restore.
# Resolve the configured cache rather than assuming the default user-profile location.
$cacheOutput = & dotnet nuget locals global-packages --list --force-english-output
if ($LASTEXITCODE -ne 0) { throw 'Could not locate the NuGet global packages cache.' }
$cacheLine = $cacheOutput | Where-Object { $_ -match '^global-packages:\s*(.+)$' } | Select-Object -First 1
if (-not $cacheLine -or $cacheLine -notmatch '^global-packages:\s*(.+)$') {
    throw 'Could not parse the NuGet global packages cache location.'
}
$cacheRoot = [IO.Path]::GetFullPath($Matches[1].Trim())
$packageCacheRoot = [IO.Path]::GetFullPath((Join-Path $cacheRoot 'millwork'))
$cachedVersion = [IO.Path]::GetFullPath((Join-Path $packageCacheRoot $version))
$expectedPrefix = $packageCacheRoot.TrimEnd('\', '/') + [IO.Path]::DirectorySeparatorChar
if (-not $cachedVersion.StartsWith($expectedPrefix, [StringComparison]::OrdinalIgnoreCase)) {
    throw "Refusing to clear a cache path outside $packageCacheRoot"
}
if (Test-Path -LiteralPath $cachedVersion) {
    Write-Host "Refreshing package cache: $cachedVersion"
    try {
        Remove-Item -LiteralPath $cachedVersion -Recurse -Force
    } catch {
        throw "Could not refresh $cachedVersion. Close any running app using the package and rerun the script. $($_.Exception.Message)"
    }
}

# Register at user level so Rider and projects outside this repository can use the feed.
$configDirectory = Join-Path ([Environment]::GetFolderPath('ApplicationData')) 'NuGet'
$configPath = Join-Path $configDirectory 'NuGet.Config'
$null = New-Item -ItemType Directory -Path $configDirectory -Force
if (-not (Test-Path -LiteralPath $configPath)) {
    Set-Content -LiteralPath $configPath -Value '<?xml version="1.0" encoding="utf-8"?><configuration />' -Encoding UTF8
}
[xml] $config = Get-Content -LiteralPath $configPath -Raw
$sourceName = 'Millwork Local'
$existingSource = $config.SelectSingleNode("/configuration/packageSources/add[@key='$sourceName']")
if ($null -eq $existingSource) {
    Invoke-DotNet -Arguments @('nuget', 'add', 'source', $FeedPath, '--name', $sourceName, '--configfile', $configPath)
} else {
    Invoke-DotNet -Arguments @('nuget', 'update', 'source', $sourceName, '--source', $FeedPath, '--configfile', $configPath)
    Invoke-DotNet -Arguments @('nuget', 'enable', 'source', $sourceName, '--configfile', $configPath)
}

if (-not $SkipVerification -or $RunPlayground) {
    Write-Host 'Building the desktop playground against the NuGet package...'
    Invoke-DotNet -Arguments @('restore', $desktopProject, '--force', '-p:Configuration=Release', "-p:LocalMillworkPackageVersion=$version")
    Invoke-DotNet -Arguments @('build', $desktopProject, '--configuration', 'Release', '--no-restore', '--no-incremental', "-p:LocalMillworkPackageVersion=$version")
    # Fail if an accidental project reference bypassed the package under test.
    $assetsPath = Join-Path $repoRoot 'Millwork.Playground\obj\project.assets.json'
    $assets = Get-Content -LiteralPath $assetsPath -Raw | ConvertFrom-Json
    $library = $assets.libraries.PSObject.Properties | Where-Object { $_.Name -eq "Millwork/$version" }
    if ($null -eq $library -or $library.Value.type -ne 'package') {
        throw 'Verification failed: the playground did not restore Millwork as a package.'
    }
    Write-Host 'Verified: the playground consumes Millwork through PackageReference.'
}

Write-Host "`nPackage: $(Join-Path $FeedPath $packageName)"
Write-Host "NuGet source: $sourceName"
Write-Host "Version: $version"
Write-Host "Install in another project: dotnet add package Millwork --version $version"
Write-Host 'Refresh an existing consumer: dotnet restore --force, then dotnet build --no-incremental'
Write-Host "Run this package again: dotnet run --project `"$desktopProject`" -c Release -p:LocalMillworkPackageVersion=$version"

if ($RunPlayground) {
    Invoke-DotNet -Arguments @('run', '--project', $desktopProject, '--configuration', 'Release', '--no-build', "-p:LocalMillworkPackageVersion=$version")
}
