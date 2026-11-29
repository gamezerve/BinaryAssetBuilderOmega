# Reborn: verify the exact loose Alpha sample and prove the EXE does not install without its external data.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Setup,[Parameter(Mandatory)][string]$GameDirectory,[Parameter(Mandatory)][string]$OutputDirectory)
$ErrorActionPreference='Stop'
$release=Split-Path -Parent $Setup
$manifest=Get-Content -LiteralPath (Join-Path $release 'payload-manifest.json') -Raw|ConvertFrom-Json
if(!$manifest.ExternalAlphaData -or !$manifest.AlphaSampleFiles -or ($manifest.Files | Where-Object Path -match '^(mods/|Art/|Audio/|SageXML/|Schemas/|tools/resources/)')){throw 'Unexpected embedded data or missing Alpha companion inventory.'}
# Reborn: the test must start without packaged map outputs and verify they are regenerated from the authoring inputs.
$generatedPath='mods/SampleMod/Misc/Data/Maps'
if((Test-Path -LiteralPath (Join-Path $release ('SDK-Data/'+$generatedPath))) -or
   ($manifest.ExternalFiles | Where-Object Path -like "$generatedPath/*")){throw 'The loose SDK data must not contain generated SampleMod maps.'}
$output=[IO.Path]::GetFullPath($OutputDirectory)
if(Test-Path -LiteralPath $output){throw 'Use an empty test directory.'}
$null=New-Item -ItemType Directory -Path $output
$gamePaths='ra3ep1_1.1.game','StaticStream.big','GlobalStream.big','WBData.big','EnglishAudio.big','English.big','MapsCampaign.big','Terrain.big' | ForEach-Object {Join-Path $GameDirectory ('Data/'+$_)}
$gameBefore=@($gamePaths|Get-FileHash)
$digest=(Get-FileHash -LiteralPath $Setup).Hash
if(!(Get-Content -LiteralPath ($Setup+'.sha256') -Raw).StartsWith($digest+' ')){throw 'Unexpected Setup binary.'}

#-------------------------------------------------------------------------------------------------
<# Reborn: the same Setup accepts only Uprising and the chosen test destination, with no authoring-kit argument. #>
#-------------------------------------------------------------------------------------------------
function Invoke-TestSetup([string]$Program,[string]$Target,[string]$Log) {
    $arguments=@('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/NOICONS',('/DIR="'+$Target+'"'),('/UPRISINGDIR="'+$GameDirectory+'"'),('/LOG="'+$Log+'"'))
    (Start-Process -FilePath $Program -ArgumentList $arguments -Wait -PassThru -WindowStyle Hidden).ExitCode
}
$standalone=Join-Path $output 'EXE only'
$null=New-Item -ItemType Directory -Path $standalone
$standaloneExe=Join-Path $standalone (Split-Path -Leaf $Setup)
Copy-Item -LiteralPath $Setup -Destination $standaloneExe
$missingTarget=Join-Path $output 'Must not install'
$missingLog=Join-Path $output 'missing-sidecar.log'
if((Invoke-TestSetup $standaloneExe $missingTarget $missingLog)-ne 7 -or (Test-Path -LiteralPath $missingTarget) -or
   !(Select-String -LiteralPath $missingLog -SimpleMatch 'SDK-Data folder is missing or incomplete')){throw 'Setup did not refuse a missing external data tree before writing.'}

$sdk=Join-Path $output 'Clean SDK with spaces'
$installLog=Join-Path $output 'Setup.log'
if((Invoke-TestSetup $Setup $sdk $installLog)-ne 0){
    Get-Content -LiteralPath $installLog -Tail 18
    if(Test-Path -LiteralPath ($installLog+'.catalog.log')){Get-Content -LiteralPath ($installLog+'.catalog.log') -Tail 20}
    throw 'Setup failed.'
}
foreach($entry in ($manifest.Files+$manifest.ExternalFiles)){
    $stream=[IO.File]::OpenRead((Join-Path $sdk $entry.Path))
    try{$sha=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($stream)); if($sha-cne $entry.Sha256){throw ('Installed bytes differ: '+$entry.Path)}}finally{$stream.Dispose()}
}
$sample=Join-Path $sdk 'mods/SampleMod'
if(Test-Path -LiteralPath (Join-Path $sdk $generatedPath)){throw 'Setup installed generated SampleMod map output.'}
$looseSample=Join-Path $release 'SDK-Data/mods/SampleMod'
foreach($dir in Get-ChildItem -LiteralPath $looseSample -Recurse -Directory){
    $relativeDir=[IO.Path]::GetRelativePath($looseSample,$dir.FullName)
    if(!(Test-Path -LiteralPath (Join-Path $sample $relativeDir) -PathType Container)){throw ('Missing SampleMod directory: '+$relativeDir)}
}
$sampleFiles=@(Get-ChildItem -LiteralPath $sample -Recurse -File -Force)
if($sampleFiles.Count-ne $manifest.AlphaSampleFiles){throw 'Installed SampleMod differs from the staged Alpha sample.'}
Write-Output "Reborn: verified $($sampleFiles.Count) exact Alpha SampleMod files in the clean install."
$map='CAMP_EP01_S01_Romania_Stewart'
$originalMapXml=Join-Path $sample "Data/Maps/Official/$map/map.xml"
$mapXmlHash=(Get-FileHash -LiteralPath $originalMapXml).Hash
$build=Join-Path $output 'SampleMod.log'
$final=Join-Path $output 'Private Mods'
$pwsh=Join-Path $sdk 'runtime/powershell/pwsh.exe'
& $pwsh -NoProfile -NonInteractive -File (Join-Path $sdk 'scripts/Invoke-Ra3Ep1DevAlphaBuild.ps1') -ModName SampleMod -ModVersion 1.00 -BuildStaticData 1 -BuildGlobalData 1 -BuildAptUI 1 -BuildMaps 1 -ForceRebuildMaps 1 -CreateBigFiles 1 -SilentMode 0 -FinalModsRoot $final *> $build
if($LASTEXITCODE){Get-Content -LiteralPath $build -Tail 37;throw 'Exact Alpha SampleMod did not build.'}
# Reborn: a normal build exposes eight real phases, but keeps validation success chatter and digests out of the readable log.
$display=Get-Content -LiteralPath $build -Raw
# Reborn: run with advisories enabled and check the raw backend too, so filtering cannot mask retired diagnostics.
$raw=Get-Content -LiteralPath (Join-Path $sdk '.work/last-detail.log') -Raw
if(($display+"`n"+$raw) -match '(?m)^\s*(?:\[[^\r\n]+\]\s*)?Warning: (?:ALPHA00[1-6]|LEGACYMODULE|NATIVEWITNESS)\b'){throw 'Obsolete or developer-only warning reached a normal build.'}
$phases=@([regex]::Matches($display,'(?m)^Step (\d+):[^\r\n]+') | ForEach-Object {$_.Groups[1].Value})
if(($phases -join ',') -cne '1,2,3,4,5,6,7,8' -or $display -notmatch '(?m)^Publication completed\r?$' -or
   $display -notmatch '(?m)^Verified backend receipt and package location; native stream qualification ran during static-data compilation\.\r?$' -or
   $display -match '(?m)^(?:Build mode: Fast\b|Step \d+: (?:Clearing (?:build|session) cache|Merging assets)\b|Saved stream links verified:|[0-9A-F]{64}\r?$)'){throw 'Unexpected readable build log.'}
foreach($needle in 'GameObject:SteelTalonsTitan','AptUI compiled:','Maps compiled: 1; reused: 0'){
    if(!(Select-String -LiteralPath $build -SimpleMatch $needle)){throw "Expected SampleMod build evidence is missing: $needle"}
}
# Reborn: compare the regenerated map binaries and preview images against the untouched authoring files.
$rebuilt=Join-Path $sdk "$generatedPath/Official/$map"
foreach($leaf in "$map.map","$map.tga","${map}_Art.tga"){
    if((Get-FileHash -LiteralPath (Join-Path $rebuilt $leaf)).Hash -cne
       (Get-FileHash -LiteralPath (Join-Path (Split-Path -Parent $originalMapXml) $leaf)).Hash){throw "Rebuilt map output differs from its source: $leaf"}
}
$stem=Join-Path $final 'SampleMod/SampleMod_1.00'
foreach($suffix in '_Streams.big','_Misc.big','.skudef'){if(!(Test-Path -LiteralPath ($stem+$suffix) -PathType Leaf)){throw "Missing final sample output: $suffix"}}
# Reborn: real Studio-driver output must contain only the game package, with shared metadata beside the final root.
if(@(Get-ChildItem -LiteralPath (Split-Path -Parent $stem) -Force | Where-Object Extension -notin '.big','.skudef').Count){throw 'Private publication data reached the mod output.'}
$state=Join-Path $output '.mod-publish/Private Mods/SampleMod'
foreach($name in 'mod-publish.lock','.SampleMod_1.00.package.json'){if(!(Test-Path -LiteralPath (Join-Path $state $name) -PathType Leaf)){throw "Missing separate publication metadata: $name"}}
$env:DOTNET_ROOT_X86=Join-Path $sdk 'runtime/dotnet-x86'
$inspector=Join-Path $sdk 'tools/compiler/BinaryAssetBuilder.ManifestInspector.exe'
& $inspector verify ($stem+'_Misc.big') --entry "data\maps\official\$map\map_mod.manifest" *> (Join-Path $output 'Map-readback.log')
if($LASTEXITCODE){throw 'Romania map manifest did not verify.'}
if((Get-FileHash -LiteralPath $originalMapXml).Hash-cne $mapXmlHash){throw 'Map source XML was edited.'}
$gameAfter=@($gamePaths|Get-FileHash)
if(Compare-Object $gameBefore $gameAfter -Property Path,Hash){throw 'Installed game bytes changed.'}
$receipt=[ordered]@{Format='RebornExternalAlphaSampleSetup1';SetupSha256=$digest;RefusedMissingDataBeforeWrite=$true;AlphaSampleFiles=$sampleFiles.Count;ExternalDataVerified=$true;ShippedGeneratedSampleMaps=$false;StaticTitanBuilt=$true;AptUiBuilt=$true;RomaniaRebuiltAndVerified=$true;GameFilesUnchanged=$true;GameLaunched=$false;FinalPackage=$stem}
[IO.File]::WriteAllText((Join-Path $output 'report.json'),($receipt|ConvertTo-Json -Depth 5))
Write-Output 'Reborn: exact Alpha SampleMod produced verified Streams/Misc BIGs and SKUDef. Game files unchanged.'
