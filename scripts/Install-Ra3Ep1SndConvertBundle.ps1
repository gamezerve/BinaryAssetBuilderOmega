# Reborn: install the verified encoder as a sibling of compiler, preserving any user override.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Sdk,[Parameter(Mandatory)][string]$BundleDirectory)
$ErrorActionPreference='Stop'
$Sdk=[IO.Path]::GetFullPath($Sdk)
$tools=Join-Path $Sdk 'tools'
$target=Join-Path $tools 'audio'
$bundle=Get-Content -LiteralPath (Join-Path $BundleDirectory 'bundle.json') -Raw|ConvertFrom-Json
$known=@('sndconvert.exe','sndconvert-source.zip','LICENSE','lamelicense.txt','generalslicense.md','SNDConvert-NOTICE.md')
if($bundle.Format-cne 'RebornSndConvertBundle1' -or $bundle.Platform-cne 'Win32' -or @($bundle.Files).Count-ne $known.Count){throw 'Invalid encoder bundle.'}
for($item=Get-Item -LiteralPath $tools;$null-ne $item;$item=$item.Parent){
    if($item.Attributes-band [IO.FileAttributes]::ReparsePoint){throw 'Redirected SDK path refused.'}
}
$lock=[IO.File]::Open((Join-Path $Sdk '.sdk.lock'),[IO.FileMode]::OpenOrCreate,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)
try {
    $same=[IO.File]::Exists((Join-Path $target 'bundle.json'))
    foreach($name in $known){
        $entry=@($bundle.Files | Where-Object Name -ceq $name)
        $source=Join-Path $BundleDirectory $name
        if($entry.Count-ne 1 -or (Get-FileHash -LiteralPath $source).Hash-cne $entry[0].Sha256){throw "Bundle differs: $name"}
        $installed=Join-Path $target $name
        $same=$same -and [IO.File]::Exists($installed) -and (Get-FileHash -LiteralPath $installed).Hash-ceq $entry[0].Sha256
    }
    if($same){return}
    if(Test-Path -LiteralPath $target){throw 'tools/audio already contains a different local encoder. Preserve or move that folder before installing the bundle.'}
    $stage=Join-Path $tools ('.audio-next-'+[Guid]::NewGuid().ToString('N'))
    $null=New-Item -ItemType Directory -Path $stage
    foreach($name in $known+@('bundle.json')){
        Copy-Item -LiteralPath (Join-Path $BundleDirectory $name) -Destination $stage
    }
    foreach($entry in $bundle.Files){
        if((Get-FileHash -LiteralPath (Join-Path $stage $entry.Name)).Hash-cne $entry.Sha256){throw 'Staged encoder bundle changed.'}
    }
    [IO.Directory]::Move($stage,$target)
    Write-Output "Reborn: recommended encoder installed in $target"
} finally { $lock.Dispose() }
