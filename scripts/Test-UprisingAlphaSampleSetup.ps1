# Reborn: prove the EXE alone installs the exact Alpha authoring files and produces a working mod build.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Setup,[Parameter(Mandatory)][string]$GameDirectory,[Parameter(Mandatory)][string]$OutputDirectory)
$ErrorActionPreference='Stop'
$release=Split-Path -Parent $Setup
$manifest=Get-Content -LiteralPath (Join-Path $release 'payload-manifest.json') -Raw|ConvertFrom-Json
if($manifest.Format -cne 'RebornUprisingSdkSetup2' -or !$manifest.EmbeddedAuthoringData -or $manifest.RequiresSidecar -or !$manifest.AlphaSampleFiles){throw 'Expected embedded authoring data and a standalone Setup.'}
foreach($prefix in 'mods/SampleMod/','Art/','Audio/','SageXML/','Schemas/','tools/resources/'){
    if(!($manifest.Files | Where-Object Path -like "$prefix*" | Select-Object -First 1)){throw "Missing embedded SDK files: $prefix"}
}
# Reborn: the test must start without packaged map outputs and verify they are regenerated from the authoring inputs.
$generatedPath='mods/SampleMod/Misc/Data/Maps'
if((Test-Path -LiteralPath (Join-Path $release ('AuthoringPayload/'+$generatedPath))) -or
   ($manifest.Files | Where-Object Path -like "$generatedPath/*")){throw 'The installer must not contain generated SampleMod maps.'}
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
$standalone=Join-Path $output 'Setup-only'
$null=New-Item -ItemType Directory -Path $standalone
$standaloneExe=Join-Path $standalone (Split-Path -Leaf $Setup)
Copy-Item -LiteralPath $Setup -Destination $standaloneExe
# Reborn: launch the exact deliverable where no sidecar, manifest or staging directory is present.
if(@(Get-ChildItem -LiteralPath $standalone -Force).Count -ne 1 -or (Get-FileHash -LiteralPath $standaloneExe).Hash -cne $digest){throw 'Expected one exact Setup EXE before installation.'}

$sdk=Join-Path $output 'Clean SDK with spaces'
$installLog=Join-Path $output 'Setup.log'
if((Invoke-TestSetup $standaloneExe $sdk $installLog)-ne 0){
    Get-Content -LiteralPath $installLog -Tail 18
    if(Test-Path -LiteralPath ($installLog+'.catalog.log')){Get-Content -LiteralPath ($installLog+'.catalog.log') -Tail 20}
    throw 'Standalone Setup failed.'
}
if(@(Get-ChildItem -LiteralPath $standalone -Force).Count -ne 1){throw 'Setup required or produced a companion file beside the EXE.'}
$installedReceipt=Get-Content -LiteralPath (Join-Path $sdk 'local-setup.json') -Raw|ConvertFrom-Json
if(!$installedReceipt.EmbeddedAuthoringData){throw 'Missing embedded data in local setup receipt.'}
foreach($entry in $manifest.Files){
    $stream=[IO.File]::OpenRead((Join-Path $sdk $entry.Path))
    try{$sha=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($stream)); if($sha-cne $entry.Sha256){throw ('Installed bytes differ: '+$entry.Path)}}finally{$stream.Dispose()}
}
$sample=Join-Path $sdk 'mods/SampleMod'
if(Test-Path -LiteralPath (Join-Path $sdk $generatedPath)){throw 'Setup installed generated SampleMod map output.'}
$authoringSample=Join-Path $release 'AuthoringPayload/mods/SampleMod'
foreach($dir in Get-ChildItem -LiteralPath $authoringSample -Recurse -Directory){
    $relativeDir=[IO.Path]::GetRelativePath($authoringSample,$dir.FullName)
    if(!(Test-Path -LiteralPath (Join-Path $sample $relativeDir) -PathType Container)){throw ('Missing SampleMod directory: '+$relativeDir)}
}
$sampleFiles=@(Get-ChildItem -LiteralPath $sample -Recurse -File -Force)
if($sampleFiles.Count-ne $manifest.AlphaSampleFiles){throw 'Installed SampleMod differs from the staged Alpha sample.'}
Write-Output "Reborn: installed from the single EXE and verified $($manifest.Files.Count) embedded files, including $($sampleFiles.Count) exact Alpha SampleMod files."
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
if(($display+"`n"+$raw) -match '(?m)^\s*(?:\[[^\r\n]+\]\s*)?(?:(?:Warning|Error|Critical): ALPHA\d+\b|Warning: (?:LEGACYMODULE|NATIVEWITNESS)\b)'){throw 'Obsolete or developer-only diagnostic reached a normal build.'}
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

# Reborn: SampleMod has no standalone Global input. Test a separate minimal mod to verify both Global output and the no-map skip.
$probe=Join-Path $sdk 'mods/SdkNoMapsProbe/Data'
$extra=Join-Path $probe 'AdditionalMaps'
$null=New-Item -ItemType Directory -Path $extra -Force
[IO.File]::WriteAllText((Join-Path $probe 'Static_Mod.xml'),'<AssetDeclaration xmlns="uri:ea.com:eala:asset"><ArmorTemplate id="UprisingSdkInstallerProbeArmor" Default="100%" /></AssetDeclaration>')
[IO.File]::WriteAllText((Join-Path $extra 'MapMetaData_Probe.xml'),'<AssetDeclaration xmlns="uri:ea.com:eala:asset"><Video id="UprisingSdkInstallerGlobalProbe" Filename="clean-probe.vp6" Volume="80" /></AssetDeclaration>')
$probeLog=Join-Path $output 'GlobalAndNoMaps.log'
& $pwsh -NoProfile -NonInteractive -File (Join-Path $sdk 'scripts/Invoke-Ra3Ep1DevAlphaBuild.ps1') -ModName SdkNoMapsProbe -ModVersion 1.00 -BuildStaticData 1 -BuildGlobalData 1 -BuildAptUI 0 -BuildMaps 1 -CreateBigFiles 1 -SilentMode 1 -FinalModsRoot $final *> $probeLog
if($LASTEXITCODE){Get-Content -LiteralPath $probeLog -Tail 30;throw 'Global/no-maps build failed.'}
foreach($needle in 'Global streams compiled: 1','Skipped: [No input] Official maps directory not found:'){
    if(!(Select-String -LiteralPath $probeLog -SimpleMatch $needle)){throw "Missing global or no-map evidence: $needle"}
}
$probeStem=Join-Path $final 'SdkNoMapsProbe/SdkNoMapsProbe_1.00'
if(!(Select-String -LiteralPath ($probeStem+'.skudef') -SimpleMatch 'SdkNoMapsProbe_1.00_Streams.big')){throw 'Missing packaged global stream link.'}
& $inspector verify ($probeStem+'_Streams.big') --entry 'data\additionalmaps\mapmetadata_probe.manifest' *> (Join-Path $output 'Global-readback.log')
if($LASTEXITCODE){throw 'Global stream readback failed.'}

$gameAfter=@($gamePaths|Get-FileHash)
if(Compare-Object $gameBefore $gameAfter -Property Path,Hash){throw 'Installed game bytes changed.'}
$receipt=[ordered]@{Format='RebornStandaloneSetupVerification1';SetupSha256=$digest;StandaloneExe=$standaloneExe;InstalledFromSingleExe=$true;EmbeddedFilesVerified=$manifest.Files.Count;AlphaSampleFiles=$sampleFiles.Count;ShippedGeneratedSampleMaps=$false;StaticTitanBuilt=$true;AptUiBuilt=$true;GlobalBuilt=$true;MaplessPackageBuilt=$true;RomaniaRebuiltAndVerified=$true;GameFilesUnchanged=$true;GameLaunched=$false;FinalPackage=$stem}
[IO.File]::WriteAllText((Join-Path $output 'report.json'),($receipt|ConvertTo-Json -Depth 5))
Write-Output 'Reborn: standalone Setup verified through Static, AptUI, Global and Maps. SampleMod and the mapless probe both published verified packages. Game files unchanged.'
