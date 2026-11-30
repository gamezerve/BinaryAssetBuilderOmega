# Reborn: prepare only the SDK selected by Setup, from read-only local game and EA authoring inputs.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$SdkDirectory,
    [Parameter(Mandatory)][string]$GameDirectory,
    [Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9-]{2,32}$')][string]$Language,
    [Parameter(Mandatory)][string]$SetupLog
)
$ErrorActionPreference='Stop'

#-------------------------------------------------------------------------------------------------
<# Reborn: accept only existing, physical directories before deriving any local copy target. #>
#-------------------------------------------------------------------------------------------------
function Get-PhysicalRoot([string]$Path) {
    if(![IO.Path]::IsPathFullyQualified($Path)){throw 'Setup paths must be absolute.'}
    $first=Get-Item -LiteralPath $Path -Force
    if(!$first.PSIsContainer){throw "Not a directory: $Path"}
    for($item=$first;$null-ne $item;$item=$item.Parent){
        if($item.Attributes-band [IO.FileAttributes]::ReparsePoint){throw "Redirected source or destination: $Path"}
    }
    return $first.FullName.TrimEnd('\')
}

Start-Transcript -LiteralPath $SetupLog -Force | Out-Null
try {
    $sdk=Get-PhysicalRoot $SdkDirectory
    $game=Get-PhysicalRoot $GameDirectory
    if(($game+'\').StartsWith($sdk+'\',[StringComparison]::OrdinalIgnoreCase) -or
       ($sdk+'\').StartsWith($game+'\',[StringComparison]::OrdinalIgnoreCase)){
        throw 'The SDK installation must be separate from the game.'
    }
    $settings=Join-Path $sdk 'uprising-alpha.paths'
    $receipt=Join-Path $sdk 'local-setup.json'
    foreach($leaf in 'uprising-alpha.paths','local-setup.json','catalogs/ra3ep1'){
        if(Test-Path -LiteralPath (Join-Path $sdk $leaf)){throw "Local SDK input already exists: $leaf"}
    }
    # Reborn: verify the bundled Studio binaries and authoring source without executing them.
    foreach($leaf in 'EALAModStudio.exe','EALABuild.dll'){
        $item=Get-Item -LiteralPath (Join-Path $sdk $leaf) -Force
        if($item.PSIsContainer -or ($item.Attributes-band [IO.FileAttributes]::ReparsePoint)){throw "Invalid Studio file: $leaf"}
        # Reborn: read CLI metadata only. Never execute the user's Studio dependency as part of setup.
        $identity=[Reflection.AssemblyName]::GetAssemblyName($item.FullName)
        if($identity.Name-cne [IO.Path]::GetFileNameWithoutExtension($leaf)){throw "Wrong Studio assembly: $leaf"}
    }
    if(!(Test-Path -LiteralPath (Join-Path $sdk 'SageXML/Soviet/Units/SovietAntiInfantryInfantry.xml') -PathType Leaf)){throw 'Bundled SageXML is incomplete.'}
    # Reborn: the AptUI authoring schema and pinned native baseline are intentionally distinct.
    foreach($leaf in 'Schemas/CnC3Types.xsd','tools/resources/schemas/ra3ep1/xsd/CnC3Types.xsd','tools/resources/tests/fixtures/live-alpha/ConscriptBuildTime1/data/mod.xml'){
        $file=Get-Item -LiteralPath (Join-Path $sdk $leaf) -Force
        if($file.PSIsContainer -or ($file.Attributes-band [IO.FileAttributes]::ReparsePoint)){throw "Invalid bundled compiler input: $leaf"}
    }
    $env:DOTNET_ROOT_X86=Join-Path $sdk 'runtime/dotnet-x86'
    $env:REBORN_PORTABLE_SDK_ROOT=$sdk
    $compiler=Join-Path $sdk 'tools/compiler/BinaryAssetBuilder.ManifestInspector.exe'
    $schemaCheck=& $compiler sdk-reviewed-schema-candidate 2>&1
    if($LASTEXITCODE){Write-Host ($schemaCheck -join [Environment]::NewLine);throw 'The bundled native compiler schema baseline did not validate.'}
    Write-Host 'Reborn: bundled authoring schemas accepted.'
    & (Join-Path $sdk 'scripts/Prepare-Ra3Ep1RetailCatalogs.ps1') -GameDirectory $game -SdkDirectory $sdk -Language $Language
    # Reborn: record the self-contained installer layout separately from catalogs made from the local game.
    [IO.File]::WriteAllText($receipt,([ordered]@{Format='RebornLocalSdkSetup1';ArchiveLanguage=$Language;Catalog='catalogs/ra3ep1/retail-catalog.json';BundledStudio=$true;EmbeddedAuthoringData=$true;InstallsSageXml=$true;InstallsSchemas=$true;InstallsComparison=$true}|ConvertTo-Json))
    # Reborn: install the Studio configuration last so a failed import cannot look like a ready SDK.
    [IO.File]::WriteAllLines($settings,@(
        '# Reborn: paths are relative to the installed SDK. No lookup uses the developer workspace.',
        'PowerShell7=runtime/powershell/pwsh.exe','Driver=scripts/Invoke-Ra3Ep1DevAlphaBuild.ps1','CompilerDirectory=tools/compiler',
        'StaticManifest=catalogs/ra3ep1/streams/static/static.manifest','GlobalManifest=catalogs/ra3ep1/streams/global/global.manifest',
        'UprisingXmlRoot=SageXML','WorldBuilderManifest=catalogs/ra3ep1/worldbuilder.manifest'
    ))
    Write-Host 'Reborn: installation and read-only Uprising catalog preparation complete.'
    exit 0
} catch {
    Write-Host ($_ | Out-String)
    exit 1
} finally { Stop-Transcript | Out-Null }
