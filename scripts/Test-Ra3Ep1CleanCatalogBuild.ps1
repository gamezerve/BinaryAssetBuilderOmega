# Reborn: verify the clean SDK import and all real BuildStudio stages without using any saved mod or catalog output.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$GameDirectory,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [string]$Repository = (Split-Path -Parent $PSScriptRoot),
    [string]$MapName = 'CAMP_EP01_Y01_Facility_Rao',
    [string]$SetupExecutable,
    [string]$StudioDirectory,
    [string]$SourceKitDirectory,
    [string]$MapFixtureSageXmlDirectory,
    [string]$PayloadManifest
)
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath($Repository)
$reference=Join-Path $repo 'alpha'
$output=[IO.Path]::GetFullPath($OutputDirectory)
if(Test-Path -LiteralPath $output){throw 'Use a fresh test directory.'}
$null=New-Item -ItemType Directory -Path $output
$sdk=Join-Path $output 'Clean SDK with spaces'
$gameFiles=@('Data/ra3ep1_1.1.game','Data/StaticStream.big','Data/GlobalStream.big','Data/WBData.big','Data/EnglishAudio.big','Data/English.big','Data/MapsCampaign.big','Data/Terrain.big')|ForEach-Object {Join-Path $GameDirectory $_}
$before=@($gameFiles | Get-FileHash)

$tool=Join-Path $sdk 'tools/compiler'
if($SetupExecutable){
    if(!$PayloadManifest){throw 'Installer mode needs its payload manifest.'}
    $payload=Get-Content -LiteralPath $PayloadManifest -Raw|ConvertFrom-Json
    $bundledStudio=[bool]$payload.BundlesStudio
    $bundledSchemas=[bool]$payload.BundlesSchemas -and [bool]$payload.BundlesComparison
    if(!$bundledSchemas -and !$SourceKitDirectory){throw 'This older Setup requires a local schema kit.'}
    if(!$bundledStudio -and !$StudioDirectory){throw 'This older Setup requires a local Studio directory.'}
    foreach($path in (@($SetupExecutable,$PayloadManifest,$GameDirectory,$output)+@($(if(!$bundledStudio){$StudioDirectory};if(!$bundledSchemas){$SourceKitDirectory})))){
        if(![IO.Path]::IsPathFullyQualified($path) -or $path.Contains('"')){throw 'Installer test paths must be absolute.'}
    }
    $installLog=Join-Path $output 'Setup.log'
    $setupHash=(Get-FileHash -LiteralPath $SetupExecutable).Hash
    if(!(Get-Content -LiteralPath ($SetupExecutable+'.sha256') -Raw).StartsWith($setupHash+' ')){throw 'Setup executable differs from release checksum.'}
    $argsList=@('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/NOICONS',
        ('/DIR="'+$sdk+'"'),('/UPRISINGDIR="'+$GameDirectory+'"'),
        ('/LOG="'+$installLog+'"'))
    if(!$bundledSchemas){$argsList+=@(('/SOURCEKIT="'+$SourceKitDirectory+'"'),'/ARCHIVELANGUAGE=English')}
    if(!$bundledStudio){$argsList+=('/STUDIODIR="'+$StudioDirectory+'"')}
    $setup=Start-Process -FilePath $SetupExecutable -ArgumentList $argsList -Wait -PassThru -WindowStyle Hidden
    if($setup.ExitCode -or !(Test-Path -LiteralPath (Join-Path $sdk 'local-setup.json'))){
        foreach($logPath in $installLog,($installLog+'.catalog.log')){if(Test-Path -LiteralPath $logPath){Get-Content -LiteralPath $logPath -Tail 28}}
        throw ('Setup did not configure the SDK. Exit code '+$setup.ExitCode)
    }
    if($bundledSchemas){
        $setupReceipt=Get-Content -LiteralPath (Join-Path $sdk 'local-setup.json') -Raw|ConvertFrom-Json
        if(!$setupReceipt.BundledSchemas -or !$setupReceipt.BundledComparison -or $setupReceipt.ArchiveLanguage-ine 'English'){throw 'Expected bundled setup and auto-detected English archives.'}
    }
    foreach($entry in $payload.Files){
        if((Get-FileHash -LiteralPath (Join-Path $sdk $entry.Path)).Hash-cne $entry.Sha256){throw ('Installed payload differs: '+$entry.Path)}
    }
    foreach($leaf in 'EALAModStudio.exe','EALABuild.dll'){
        if($bundledStudio){
            if(@($payload.Files | Where-Object Path -ceq $leaf).Count-ne 1){throw ('Studio file is not in the payload inventory: '+$leaf)}
        }elseif((Get-FileHash -LiteralPath (Join-Path $sdk $leaf)).Hash-cne (Get-FileHash -LiteralPath (Join-Path $StudioDirectory $leaf)).Hash){throw ('Local Studio copy differs: '+$leaf)}
    }
    if(Test-Path -LiteralPath (Join-Path $tool 'audio.dll')){throw 'Setup contains the legacy audio.dll.'}
    if((Get-ChildItem -LiteralPath (Join-Path $sdk 'mods') -Directory).Name -ne 'SampleMod'){throw 'Setup did not install its standalone sample.'}
    if((Test-Path -LiteralPath (Join-Path $sdk 'builtmods')) -or (Test-Path -LiteralPath (Join-Path $sdk '.work'))){throw 'Setup includes prior build state.'}
    Write-Output 'Reborn: the actual installer completed and every installed payload file matched its release inventory.'
}else{
$null=New-Item -ItemType Directory -Path $sdk
$bin=Join-Path $repo 'source/BinaryAssetBuilder.ManifestInspector/bin/x86/Release/net8.0'
$null=New-Item -ItemType Directory -Path $tool
$targetNames=@(foreach($entry in (Get-Content -Raw (Join-Path $reference 'toolchain.json') | ConvertFrom-Json).Files){
    if($entry.Name-ieq 'audio.dll'){continue}
    $entry.Name
})
$compilers=@(foreach($name in $targetNames){
    Copy-Item -LiteralPath (Join-Path $bin $name) -Destination $tool
    [pscustomobject]@{Name=$name;Sha256=(Get-FileHash -LiteralPath (Join-Path $tool $name)).Hash}
})
[IO.File]::WriteAllText((Join-Path $sdk 'toolchain.json'),([ordered]@{Format='RebornDevSdk1';Files=$compilers}|ConvertTo-Json -Depth 4))

#-------------------------------------------------------------------------------------------------
<# Reborn: copy only explicitly supplied SDK input trees into this new test workspace; no retail catalog is copied. #>
#-------------------------------------------------------------------------------------------------
function Copy-InputTree([string]$Relative,[string]$Destination=$Relative) {
    $target=Join-Path $sdk $Destination
    $null=New-Item -ItemType Directory -Path (Split-Path -Parent $target) -Force
    & robocopy (Join-Path $reference $Relative) $target /E /XJ /R:0 /W:0 /NFL /NDL /NJH /NJS /NP *> (Join-Path $output ('copy-'+($Relative -replace '[/\\]','-')+'.log'))
    if($LASTEXITCODE -ge 8){throw "SDK input copy failed: $Relative"}
}
Copy-InputTree 'runtime'
Copy-InputTree 'SageXML'
Copy-InputTree 'Schemas'
Copy-InputTree 'tools/audio'
Copy-InputTree 'tools/studio'
foreach($name in 'EALAModStudio.exe','EALABuild.dll','EALAModStudio.exe.config','defaultscript.cs','defaultscript.cs.guidata'){
    Copy-Item -LiteralPath (Join-Path $reference $name) -Destination $sdk
}
& (Join-Path $repo 'scripts/Sync-Ra3Ep1PortableSupport.ps1') -Repository $repo -Sdk $sdk
[IO.File]::WriteAllLines((Join-Path $sdk 'uprising-alpha.paths'),@(
    '# Reborn: fresh installer-shaped, entirely SDK-relative configuration.',
    'PowerShell7=runtime/powershell/pwsh.exe','Driver=scripts/Invoke-Ra3Ep1DevAlphaBuild.ps1','CompilerDirectory=tools/compiler',
    'StaticManifest=catalogs/ra3ep1/streams/static/static.manifest','GlobalManifest=catalogs/ra3ep1/streams/global/global.manifest',
    'UprisingXmlRoot=SageXML','WorldBuilderManifest=catalogs/ra3ep1/worldbuilder.manifest'
))
}
$pwsh=Join-Path $sdk 'runtime/powershell/pwsh.exe'
$driver=Join-Path $sdk 'scripts/Invoke-Ra3Ep1DevAlphaBuild.ps1'
$catalog=Join-Path $sdk 'catalogs/ra3ep1'
if(!$SetupExecutable){
if(Test-Path -LiteralPath $catalog){throw 'The clean SDK accidentally contains stock catalogs.'}

& $pwsh -NoProfile -NonInteractive -File (Join-Path $sdk 'scripts/Prepare-Ra3Ep1RetailCatalogs.ps1') -GameDirectory $GameDirectory -SdkDirectory $sdk *> (Join-Path $output 'catalog-import.log')
if($LASTEXITCODE){
    Get-Content (Join-Path $output 'catalog-import.log') -Tail 30
    throw 'Clean SDK local game import failed.'
}
}
$receipt=Join-Path $catalog 'retail-catalog.json'
$import=Get-Content -LiteralPath $receipt -Raw | ConvertFrom-Json
$terrainCount=@($import.Files | Where-Object Archive -eq 'Terrain.big').Count
if($terrainCount -eq 0 -or (Test-Path -LiteralPath (Join-Path $sdk 'Art/Terrain'))){throw 'Retail terrain must be available from the imported fallback, not from SDK Art.'}
$catalogHash=(Get-FileHash -LiteralPath $receipt).Hash
$expected=@{
    'GameObject:AlliedConstructionYard'='C50064A27A75AE4351EA7BDF34B8C0C4AFF0AD1C65DF6CC9B61205388899DA33'
    'GameObject:SovietAntiInfantryInfantry'='FCDCC0E49891D6231B1D68F4E1AF260D1DEFC060D1D582D08DEA7C2490F0EA2C'
}
foreach($record in $import.VerificationRecords){
    if($record.Sha256-cne $expected[$record.Name]){throw "Imported witness differs from its old embedded bytes: $($record.Name)"}
    $expected.Remove($record.Name)
}
if($expected.Count-ne 0){throw 'Both imported native witnesses are required.'}
Write-Output "Reborn: $(@($import.Files).Count) imported catalog files; both witnesses match old embedded data."

# Reborn: prove the importer refuses the installation as a target and will not replace the published catalog.
$exe=Join-Path $tool 'BinaryAssetBuilder.ManifestInspector.exe'
$assembly=[IO.File]::OpenRead((Join-Path $tool 'BinaryAssetBuilder.ManifestInspector.dll'))
$reader=[Reflection.PortableExecutable.PEReader]::new($assembly)
try{
    # Reborn: inspect the x86 assembly without loading it into the PowerShell process.
    $metadata=[Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($reader)
    $resources=@(foreach($entry in $metadata.ManifestResources){$metadata.GetString($metadata.GetManifestResource($entry).Name)})
    if($resources.Count-ne 1 -or $resources[0]-cne 'Ep1MetadataRules.json'){throw 'The compiler resource inventory changed. Verify that it does not contain retail records.'}
}finally{$reader.Dispose();$assembly.Dispose()}
$previousDotnet=$env:DOTNET_ROOT_X86
$env:DOTNET_ROOT_X86=Join-Path $sdk 'runtime/dotnet-x86'
try{
    foreach($case in @(@{Target=$GameDirectory;Label='game-target';Expected='separate writable SDK folder'},@{Target=$sdk;Label='occupied-catalog';Expected='catalog already exists and was preserved'})){
        $refusal=Join-Path $output ($case.Label+'.log')
        & $exe sdk-prepare-retail-catalogs $GameDirectory $case.Target English *> $refusal
        if($LASTEXITCODE-eq 0 -or !(Select-String -LiteralPath $refusal -SimpleMatch $case.Expected)){throw "Expected import refusal was not observed: $($case.Label)"}
    }
    if((Get-FileHash -LiteralPath $receipt).Hash-cne $catalogHash){throw 'A refused import changed the published catalog receipt.'}
} finally { $env:DOTNET_ROOT_X86=$previousDotnet }

$data=Join-Path $sdk 'mods/RebornTest/Data'
$null=New-Item -ItemType Directory -Path (Join-Path $data 'AdditionalMaps'),(Join-Path $data 'AptUI/Probe'),(Join-Path $data 'Maps/Official') -Force
# Reborn: compile a real full GameObject to exercise local comparison data in fast builds, not only an empty static stream.
# Reborn: the official source is read-only. Build the audio test from an independently written fixture.
$unitSource=Join-Path $sdk 'SageXML/Soviet/Units/SovietAntiInfantryInfantry.xml'
if(!$SetupExecutable){Copy-Item -LiteralPath $unitSource -Destination (Join-Path $data 'Static_Mod.xml')}
if($SetupExecutable){
    # Reborn: add an original PCM fixture so this installed Static build must actually invoke bundled sndconvert.
    $audio=Join-Path $sdk 'mods/RebornTest/Audio/Sounds'
    $null=New-Item -ItemType Directory -Path $audio -Force
    $frames=12000
    $writer=[IO.BinaryWriter]::new([IO.File]::Open((Join-Path $audio 'pulse.wav'),[IO.FileMode]::CreateNew))
    try{
        $writer.Write([Text.Encoding]::ASCII.GetBytes('RIFF'));$writer.Write([int](36+$frames*4))
        $writer.Write([Text.Encoding]::ASCII.GetBytes('WAVEfmt '));$writer.Write([int]16);$writer.Write([uint16]1);$writer.Write([uint16]2)
        $writer.Write([int]48000);$writer.Write([int]192000);$writer.Write([uint16]4);$writer.Write([uint16]16)
        $writer.Write([Text.Encoding]::ASCII.GetBytes('data'));$writer.Write([int]($frames*4))
        for($i=0;$i-lt $frames;$i++){$writer.Write([short](2400*[Math]::Sin($i*0.071)));$writer.Write([short](1700*[Math]::Sin(($i+17)*0.071)))}
    }finally{$writer.Dispose()}
    $entry=Join-Path $data 'Static_Mod.xml'
    $xml=[xml](Get-Content -LiteralPath $unitSource -Raw)
    $probe=$xml.CreateElement('AudioFile',$xml.DocumentElement.NamespaceURI)
    foreach($pair in @{id='RebornInstallerSound';File='AUDIO:Sounds/pulse.wav';PCCompression='EALAYER3';IsStreamedOnPC='true'}.GetEnumerator()){$probe.SetAttribute($pair.Key,$pair.Value)}
    $null=$xml.DocumentElement.AppendChild($probe)
    $xml.Save($entry)
    $env:REBORN_EXTERNAL_AUDIO_ENCODER=$null
}
[IO.File]::WriteAllText((Join-Path $data 'AdditionalMaps/MapMetaData_Probe.xml'),
    '<AssetDeclaration xmlns="uri:ea.com:eala:asset"><!-- Reborn: owned standalone global compile probe. --><Video id="RebornCleanGlobal" Filename="clean-probe.vp6" Volume="80" /></AssetDeclaration>')
[IO.File]::WriteAllText((Join-Path $data 'AptUI/Probe.xml'),
    '<AssetDeclaration xmlns="uri:ea.com:eala:asset"><!-- Reborn: exercise normal AptUI source closure. --><Includes><Include type="all" source="Probe/Probe.xml" /></Includes></AssetDeclaration>')
[IO.File]::WriteAllText((Join-Path $data 'AptUI/Probe/Probe.xml'),
    '<AssetDeclaration xmlns="uri:ea.com:eala:asset"><!-- Reborn: owned AptUI custom-data packaging probe. --><AptDatData id="RebornCleanApt" File="Probe.dat" /></AssetDeclaration>')
[IO.File]::WriteAllText((Join-Path $data 'AptUI/Probe/Probe.dat'),'Reborn clean SDK AptUI payload')
# Reborn: copy the existing stock map source verbatim. Never regenerate or edit map.xml in this test.
$stockMap=Join-Path $sdk ('SageXML/Maps/Official/'+$MapName)
$map=Join-Path $data ('Maps/Official/'+$MapName)
Copy-Item -LiteralPath $stockMap -Destination $map -Recurse
if($payload.BundlesSageXml -and !$payload.EmbeddedAuthoringData){
    # Reborn: add existing map binary/art only to the isolated test mod, never to installed SageXML or the EXE.
    if(!$MapFixtureSageXmlDirectory){$MapFixtureSageXmlDirectory=Join-Path $SourceKitDirectory 'SageXML'}
    $testMap=Join-Path $MapFixtureSageXmlDirectory ('Maps/Official/'+$MapName)
    foreach($file in Get-ChildItem -LiteralPath $testMap -File | Where-Object Extension -in '.map','.tga'){
        if(Test-Path -LiteralPath (Join-Path $stockMap $file.Name)){throw 'Retail map binary/art must not be bundled with the authoring XML.'}
        Copy-Item -LiteralPath $file.FullName -Destination $map
    }
    if(!(Test-Path -LiteralPath (Join-Path $map ($MapName+'.map')) -PathType Leaf)){throw 'The isolated Maps test requires a local binary map fixture.'}
}
$mapSourceHash=(Get-FileHash -LiteralPath (Join-Path $map 'map.xml')).Hash
$final=Join-Path $output 'Private Mods'
$cases=@(
    @{Name='Static';Version='1.00';Toggle='-BuildStaticData';Marker='data\mod.manifest'},
    @{Name='Global';Version='1.01';Toggle='-BuildGlobalData';Marker='data\additionalmaps\mapmetadata_probe.manifest'},
    @{Name='AptUI';Version='1.02';Toggle='-BuildAptUI';Marker='data\aptui\probe.manifest'},
    @{Name='Maps';Version='1.03';Toggle='-BuildMaps';Marker="data\maps\official\$MapName\map_mod.manifest"}
)
$results=@()
$sampleWithoutMaps=$null
Push-Location $env:WINDIR
try{
    # Reborn: newer installers use their actual Alpha sample; the single-EXE regression has a separate no-maps probe.
    if($SetupExecutable -and $payload.NoInputMapsFixed -and !$payload.EmbeddedAuthoringData){
        # Reborn: this release's unmodified sample has no map directory or Global/AptUI content.
        $sample=Join-Path $sdk 'mods/SampleMod/Data'
        if(Test-Path -LiteralPath (Join-Path $sample 'Maps/Official')){throw 'The installed SampleMod must not contain maps for this regression.'}
        $sampleLog=Join-Path $output 'SampleMod-maps-on.log'
        & $pwsh -NoProfile -NonInteractive -File $driver -ModName SampleMod -ModVersion 1.00 -BuildStaticData 1 -BuildGlobalData 1 -BuildAptUI 1 -BuildMaps 1 -CreateBigFiles 1 -SilentMode 1 -FinalModsRoot $final *> $sampleLog
        if($LASTEXITCODE){Get-Content $sampleLog -Tail 30;throw 'Packaged SampleMod failed with Build Maps enabled.'}
        $sampleBig=Join-Path $final 'SampleMod/SampleMod_1.00_Streams.big'
        $sampleSku=Join-Path $final 'SampleMod/SampleMod_1.00.skudef'
        if(!(Select-String -LiteralPath $sampleLog -SimpleMatch 'Skipped: [No input] Official maps directory not found:') -or
           !(Select-String -LiteralPath $sampleSku -SimpleMatch 'SampleMod_1.00_Streams.big') -or
           (Test-Path -LiteralPath (Join-Path $sdk 'builtmods/SampleMod/Maps'))){throw 'SampleMod no-map skip or publication differed.'}
        $sampleReadback=Join-Path $output 'SampleMod-readback.log'
        $siblingEnv=$env:DOTNET_ROOT_X86;$env:DOTNET_ROOT_X86=Join-Path $sdk 'runtime/dotnet-x86'
        try{
            & $exe verify $sampleBig --entry 'data\mod.manifest' *> $sampleReadback
            if($LASTEXITCODE -or !(Select-String -LiteralPath $sampleReadback -SimpleMatch 'ArmorTemplate')){throw 'SampleMod Streams BIG has no verified ArmorTemplate stream.'}
        }finally{$env:DOTNET_ROOT_X86=$siblingEnv}
        $sampleWithoutMaps=[pscustomobject]@{BuildMaps=$true;Skipped=$true;CacheCreated=$false;StreamsBig=$sampleBig;SkuDef=$sampleSku;StreamsSha256=(Get-FileHash -LiteralPath $sampleBig).Hash}
        Write-Output 'Reborn: installed SampleMod skipped Maps with Build Maps enabled and published verified BIG and SKUDef.'
    }
    foreach($case in $cases){
        $log=Join-Path $output ($case.Name+'.log')
        $argsList=@('-NoProfile','-NonInteractive','-File',$driver,'-ModName','RebornTest','-ModVersion',$case.Version,'-FinalModsRoot',$final,'-CreateBigFiles',1,'-SilentMode',1)
        foreach($toggle in '-BuildStaticData','-BuildGlobalData','-BuildAptUI','-BuildMaps'){
            $argsList+=@($toggle,[int]($toggle -eq $case.Toggle))
        }
        if($case.Name-eq 'Maps'){$argsList+=@('-OfficialMapDirectory',$map,'-ForceRebuildMaps',1)}
        & $pwsh @argsList *> $log
        $rc=$LASTEXITCODE
        if($rc){
            Get-Content -LiteralPath $log -Tail 30
            throw "Clean SDK $($case.Name) compile failed."
        }
        if($SetupExecutable -and $case.Name-eq 'Static' -and !(Select-String -LiteralPath $log -SimpleMatch 'via external sndconvert')){
            throw 'Static build did not use the installed sndconvert encoder.'
        }
        $stem=Join-Path $final ('RebornTest/RebornTest_'+$case.Version)
        $published=[pscustomobject]@{Stage=$case.Name;StreamsSha256=(Get-FileHash -LiteralPath ($stem+'_Streams.big')).Hash;SkuDef=$stem+'.skudef'}
        if(!(Test-Path -LiteralPath $published.SkuDef -PathType Leaf)){throw "$($case.Name) did not publish a SKUDef."}
        $archive=$stem+'_Streams.big'
        if($case.Name-eq 'Maps'){
            $misc=Join-Path $sdk ('mods/RebornTest/Misc/Data/Maps/Official/'+$MapName)
            foreach($expectedFile in "$MapName.map",'map.version','map_mod.manifest','map_mod.bin','map_mod.relo','map_mod.imp'){
                if(!(Test-Path -LiteralPath (Join-Path $misc $expectedFile) -PathType Leaf)){throw "Map was skipped or incompletely staged: $expectedFile"}
            }
            $archive=$stem+'_Misc.big'
            $published | Add-Member -NotePropertyName MapArchiveSha256 -NotePropertyValue ((Get-FileHash -LiteralPath $archive).Hash)
        }
        $siblingEnv=$env:DOTNET_ROOT_X86;$env:DOTNET_ROOT_X86=Join-Path $sdk 'runtime/dotnet-x86'
        try{
            & $exe verify $archive --entry $case.Marker *> (Join-Path $output ($case.Name+'-readback.log'))
            if($LASTEXITCODE){throw "Expected stream absent or invalid after $($case.Name)."}
        }finally{$env:DOTNET_ROOT_X86=$siblingEnv}
        $results+=$published
        Write-Output "Reborn: clean SDK $($case.Name) stage built and published."
    }
}finally{Pop-Location}
if((Get-FileHash -LiteralPath (Join-Path $map 'map.xml')).Hash-cne $mapSourceHash){throw 'Map source XML changed.'}
$after=@($gameFiles | Get-FileHash)
for($i=0;$i -lt $before.Count;$i++){if($before[$i].Hash-cne $after[$i].Hash){throw 'Game-file hash differs after catalog preparation or compilation.'}}
[IO.File]::WriteAllText((Join-Path $output 'report.json'),([ordered]@{Format='RebornCleanSdkStages1';ImportedCatalogFiles=@($import.Files).Count;ImportedTerrainTextures=$terrainCount;SampleModWithoutMaps=$sampleWithoutMaps;WitnessHashesMatched=$true;GameFilesUnchanged=$true;GameFilesChecked=@($after | ForEach-Object {Split-Path -Leaf $_.Path});Maps=@($MapName);Stages=$results;GameLaunched=$false;CleanSdkOnCurrentWindows=$true;InstalledFromSetup=[bool]$SetupExecutable;InstalledWithoutSchemaKit=[bool]$bundledSchemas;StudioAndSageXmlBundled=[bool]$payload.BundlesSageXml;SetupSha256=$setupHash;BundledSndConvertExercised=[bool]$SetupExecutable}|ConvertTo-Json -Depth 6))
Write-Output "Reborn: all clean SDK stages verified; installed game hashes unchanged. Evidence: $output"
