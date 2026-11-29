# Reborn: exercise the real Studio driver in a fresh SDK copy with no native audio DLL.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$OutputDirectory,
    [Parameter(Mandatory)][string]$EncoderPath,
    [string]$Repository = (Split-Path -Parent $PSScriptRoot)
)
$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSVersion.Major -lt 7) { throw 'Use PowerShell 7.' }
$repo = [IO.Path]::GetFullPath($Repository)
$reference = Join-Path $repo 'alpha'
$encoder = (Get-Item -LiteralPath $EncoderPath).FullName
$sdk = [IO.Path]::GetFullPath($OutputDirectory)
if (Test-Path -LiteralPath $sdk) { throw 'Use a fresh SDK test directory.' }
$null = New-Item -ItemType Directory -Path $sdk
$runtime = (Get-Process -Id $PID).Path
$compiler = Join-Path $sdk 'tools/compiler'
$source = Join-Path $repo 'source/BinaryAssetBuilder.ManifestInspector/bin/x86/Release/net8.0'
$null = New-Item -ItemType Directory -Path $compiler
$inventory = @(foreach ($entry in (Get-Content -Raw (Join-Path $reference 'toolchain.json') | ConvertFrom-Json).Files) {
    if ($entry.Name -ieq 'audio.dll') { continue }
    Copy-Item -LiteralPath (Join-Path $source $entry.Name) -Destination $compiler
    [pscustomobject]@{ Name = $entry.Name; Sha256 = (Get-FileHash -LiteralPath (Join-Path $compiler $entry.Name)).Hash }
})
[IO.File]::WriteAllText((Join-Path $sdk 'toolchain.json'),([pscustomobject]@{Files=$inventory}|ConvertTo-Json -Depth 4))
$catalog = Join-Path $sdk 'catalogs/ra3ep1'
$null = New-Item -ItemType Directory -Path $catalog
foreach($leaf in 'static.manifest','global.manifest','audio.manifest','worldbuilder.manifest'){
    Copy-Item -LiteralPath (Join-Path $reference ('catalogs/ra3ep1/'+$leaf)) -Destination $catalog
}
# Reborn: provision only required sources and SDK-side metadata. Native baseline streams stay read-only in the parent SDK.
& (Join-Path $repo 'scripts/Sync-Ra3Ep1PortableSupport.ps1') -Repository $repo -Sdk $sdk
$static = Join-Path $reference 'catalogs/ra3ep1/streams/static/static.manifest'
$globalManifest = Join-Path $reference 'catalogs/ra3ep1/streams/global/global.manifest'
$stockXml = Join-Path $reference 'SageXML'
[IO.File]::WriteAllLines((Join-Path $sdk 'uprising-alpha.paths'),@(
    "PowerShell7=$runtime","StaticManifest=$static","GlobalManifest=$globalManifest",
    'Driver=scripts/Invoke-Ra3Ep1DevAlphaBuild.ps1','CompilerDirectory=tools/compiler',"UprisingXmlRoot=$stockXml","SdkDataRoot=$stockXml",'WorldBuilderManifest=catalogs/ra3ep1/worldbuilder.manifest'
))
# Reborn: call an encoder in a directory containing spaces to exercise Windows argument handling.
$exedir=Join-Path $sdk 'External Audio Tool'
$null=New-Item -ItemType Directory -Path $exedir
$external=Join-Path $exedir 'sndconvert.exe'
Copy-Item -LiteralPath $encoder -Destination $external
$selection=Join-Path $sdk 'uprising-audio-encoder.path'
$defs=Join-Path $sdk 'mods/EncProbe/Data'
$audio=Join-Path $sdk 'mods/EncProbe/Audio/Sounds'
$null=New-Item -ItemType Directory -Path $defs,$audio -Force
$wav=Join-Path $audio 'pulse.wav'
# Reborn: generate an owned stereo PCM16 fixture with a sample rate accepted by all three requested codecs.
$frames=12000
$writer=[IO.BinaryWriter]::new([IO.File]::Open($wav,[IO.FileMode]::CreateNew))
try {
    $writer.Write([Text.Encoding]::ASCII.GetBytes('RIFF'));$writer.Write([int](36+$frames*4))
    $writer.Write([Text.Encoding]::ASCII.GetBytes('WAVEfmt '));$writer.Write([int]16);$writer.Write([uint16]1);$writer.Write([uint16]2)
    $writer.Write([int]48000);$writer.Write([int]192000);$writer.Write([uint16]4);$writer.Write([uint16]16)
    $writer.Write([Text.Encoding]::ASCII.GetBytes('data'));$writer.Write([int]($frames*4))
    for($i=0;$i -lt $frames;$i++){
        $writer.Write([short](2400*[Math]::Sin($i*0.071)))
        $writer.Write([short](1700*[Math]::Sin(($i+17)*0.071)))
    }
} finally { $writer.Dispose() }
$sourceHash=(Get-FileHash -LiteralPath $wav).Hash
$ready=Join-Path $audio 'ready.easnd'
$null=& (Join-Path $repo 'scripts/Convert-Ra3Ep1ExternalAudio.ps1') -EncoderPath $external -InputWav $wav -OutputEaSnd $ready -PlayLocation stream
$wavRows=foreach($codec in @('NONE','XAS','EALAYER3')){
    foreach($streamed in @('true','false')) {
        "<AudioFile id='RebornExternal$codec$streamed' File='AUDIO:Sounds/pulse.wav' PCCompression='$codec' IsStreamedOnPC='$streamed'/>"
    }
}
$wavRows+= "<AudioFile id='RebornExternalResample' File='AUDIO:Sounds/pulse.wav' PCCompression='XAS' PCSampleRate='24000' IsStreamedOnPC='false'/>"
$readyRow="<AudioFile id='RebornExternalReady' File='AUDIO:Sounds/ready.easnd' SubtitleStringName=''/>"
$entry=Join-Path $defs 'Static_Mod.xml'
$driver=Join-Path $sdk 'scripts/Invoke-Ra3Ep1DevAlphaBuild.ps1'
$publish=Join-Path $sdk 'FinalMods'
$originalEncoder=$env:REBORN_EXTERNAL_AUDIO_ENCODER
$originalDotnet=$env:DOTNET_ROOT_X86
$originalPortable=$env:REBORN_PORTABLE_SDK_ROOT
$originalTmp=$env:TMP
$originalTemp=$env:TEMP
$env:REBORN_EXTERNAL_AUDIO_ENCODER=$null
$env:DOTNET_ROOT_X86=Join-Path $reference 'runtime/dotnet-x86'
$env:REBORN_PORTABLE_SDK_ROOT=$sdk
$env:TEMP=$sdk;$env:TMP=$sdk
try {
    # Reborn: use the same CLI backend as the Build button, preserving the first output on an encoder failure.
    foreach($mode in 'Mixed','Bundled','Preencoded','Missing','Stale'){
        $rows=switch($mode){ {$_ -in 'Mixed','Bundled'} { $readyRow; $wavRows }; 'Preencoded' { $readyRow }; default { $wavRows[0] } }
        if($mode -eq 'Mixed'){ [IO.File]::WriteAllText($selection,$external) }
        elseif($mode -eq 'Stale') { [IO.File]::WriteAllText($selection,(Join-Path $exedir 'missing.exe')) }
        else{ [IO.File]::Delete($selection) }
        [IO.File]::WriteAllLines($entry, @('<!-- Reborn: isolated WAV and pre-encoded route tests. -->','<AssetDeclaration xmlns="uri:ea.com:eala:asset">') + $rows + '</AssetDeclaration>')
        $log=Join-Path $sdk ($mode+'.log')
        # Reborn: prove that a relocated package works with a sibling encoder and no personal settings.
        $bundledDir=Join-Path $sdk 'tools/audio'
        $bundledExe=Join-Path $bundledDir 'sndconvert.exe'
        if($mode -eq 'Bundled') {
            $null=New-Item -ItemType Directory -Path $bundledDir
            Copy-Item -LiteralPath $external -Destination $bundledExe
        } elseif ([IO.File]::Exists($bundledExe)) { [IO.File]::Delete($bundledExe) }
        $version=switch($mode){'Preencoded'{'1.01'} 'Bundled'{'1.02'} default{'1.00'}}
        & $runtime -NoProfile -File $driver -ModName EncProbe -ModVersion $version -BuildGlobalData 0 -SilentMode 1 -FinalModsRoot $publish *> $log
        $rc=$LASTEXITCODE
        $output=Get-Content -LiteralPath $log -Raw
        $required=switch($mode){
            {$_ -in 'Mixed','Bundled'} { 'via external sndconvert' }
            'Preencoded' { 'Publication completed' }
            'Missing' { 'uses WAV but no audio encoder is configured' }
            'Stale' { 'External WAV encoding failed for AudioFile:RebornExternalNONEtrue' }
        }
        $ok=$mode -in 'Mixed','Bundled','Preencoded'
        if($ok -ne ($rc -eq 0) -or !$output.Contains($required) -or ($mode -eq 'Preencoded' -and $output.Contains('via external sndconvert'))){
            Get-Content -LiteralPath $log -Tail 30
            throw "$mode audio build gave an unexpected result."
        }
        $primary=Join-Path $publish 'EncProbe/EncProbe_1.00_Streams.big'
        $actualHash=(Get-FileHash -LiteralPath $primary).Hash
        if($mode -eq 'Mixed'){ $firstHash=$actualHash }
        elseif($actualHash -ne $firstHash){throw 'Last good audio package changed.'}
        if($mode -eq 'Bundled' -and (Get-FileHash -LiteralPath (Join-Path $publish 'EncProbe/EncProbe_1.02_Streams.big')).Hash -ne $firstHash){throw 'Bundled default output differs from the explicit encoder test.'}
        Write-Output "Reborn: $mode build passed its expected outcome (exit $rc)."
    }
    if ((Get-FileHash -LiteralPath $wav).Hash -ne $sourceHash) { throw 'Source WAV was altered.' }
    if(Test-Path -LiteralPath (Join-Path $compiler 'audio.dll')){throw 'The test accidentally used audio.dll.'}
    Write-Output "Reborn: external audio integration passed without audio.dll. Outputs: $sdk"
} finally {
    $env:REBORN_EXTERNAL_AUDIO_ENCODER=$originalEncoder
    $env:DOTNET_ROOT_X86=$originalDotnet
    $env:REBORN_PORTABLE_SDK_ROOT=$originalPortable
    $env:TEMP=$originalTemp;$env:TMP=$originalTmp
}
