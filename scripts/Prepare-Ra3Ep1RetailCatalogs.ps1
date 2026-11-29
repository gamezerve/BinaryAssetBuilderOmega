# Reborn: installer-facing read-only game import. Compatible with a fresh SDK before its path file is generated.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$GameDirectory,
    [Parameter(Mandatory)][string]$SdkDirectory,
    [ValidatePattern('^[A-Za-z0-9-]{2,32}$')][string]$Language='English'
)
$ErrorActionPreference='Stop'
$sdk=[IO.Path]::GetFullPath($SdkDirectory)
$game=[IO.Path]::GetFullPath($GameDirectory)
$compiler=Join-Path $sdk 'tools/compiler/BinaryAssetBuilder.ManifestInspector.exe'
if(!(Test-Path -LiteralPath $compiler -PathType Leaf)){throw 'Install the SDK compiler before preparing the local retail catalog.'}
$previousRoot=$env:DOTNET_ROOT_X86
try{
    # Reborn: prefer the SDK's own x86 runtime when provided, without modifying the system configuration.
    $runtime=Join-Path $sdk 'runtime/dotnet-x86'
    if(Test-Path -LiteralPath (Join-Path $runtime 'dotnet.exe') -PathType Leaf){$env:DOTNET_ROOT_X86=$runtime}
    & $compiler sdk-prepare-retail-catalogs $game $sdk $Language
    if($LASTEXITCODE){throw 'Uprising catalog preparation failed. The game and any existing SDK catalog were not replaced.'}
}finally{$env:DOTNET_ROOT_X86=$previousRoot}
