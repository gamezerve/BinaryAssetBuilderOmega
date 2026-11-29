# Reborn: build the separate Win32 encoder from the exact source archive shipped with it.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$SageToolsCheckout,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [string]$MSBuild
)
$ErrorActionPreference='Stop'
if($PSVersionTable.PSVersion.Major -lt 7){throw 'PowerShell 7 is required.'}
$revision='49373be5e922e8d7ae0b2caa2c74fa6c64d6cf4c'
$checkout=[IO.Path]::GetFullPath($SageToolsCheckout)
$out=[IO.Path]::GetFullPath($OutputDirectory)
if(Test-Path -LiteralPath $out){throw 'Use a fresh encoder bundle directory.'}
for($item=Get-Item -LiteralPath (Split-Path -Parent $out);$null-ne $item;$item=$item.Parent){
    if($item.Attributes-band [IO.FileAttributes]::ReparsePoint){throw 'Redirected encoder output refused.'}
}
if(!$MSBuild){
    $vswhere=Join-Path ([Environment]::GetFolderPath('ProgramFilesX86')) 'Microsoft Visual Studio/Installer/vswhere.exe'
    $MSBuild=& $vswhere -latest -requires Microsoft.Component.MSBuild Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -find 'MSBuild\Current\Bin\MSBuild.exe' | Select-Object -First 1
}
if(!$MSBuild -or !(Test-Path -LiteralPath $MSBuild -PathType Leaf)){throw 'Visual Studio Build Tools with C++ Win32 and a Windows SDK are required.'}
$null=New-Item -ItemType Directory -Path $out
$sourceArchive=Join-Path $out 'sndconvert-source.zip'
$source=Join-Path $out 'source-build'
$bin=Join-Path $out 'built'
# Reborn: archive only the three build projects and their upstream licenses, not binaries or unrelated DirectX/NV tools.
& git -C $checkout archive --format=zip "--output=$sourceArchive" $revision -- audiocore simex sndconvert LICENSE lamelicense.txt generalslicense.md
if($LASTEXITCODE){throw "Required sagetools commit $revision is unavailable."}
[IO.Compression.ZipFile]::ExtractToDirectory($sourceArchive,$source)
$previousLink=$env:LINK
try{
    # Reborn: omit private absolute debug paths from the distributed executable.
    $env:LINK='/PDBALTPATH:sndconvert.pdb'
    & $MSBuild (Join-Path $source 'sndconvert/sndconvert.vcxproj') /nologo /m /v:minimal /p:Configuration=Release /p:Platform=Win32 "/p:SolutionDir=$source/" "/p:OutDir=$bin/" *> (Join-Path $out 'build.log')
    if($LASTEXITCODE){Get-Content (Join-Path $out 'build.log') -Tail 25;throw 'sndconvert build failed.'}
}finally{$env:LINK=$previousLink}
Copy-Item -LiteralPath (Join-Path $bin 'sndconvert.exe') -Destination $out
foreach($name in 'LICENSE','lamelicense.txt','generalslicense.md'){Copy-Item -LiteralPath (Join-Path $source $name) -Destination $out}
@'
# SAGE Tools sndconvert

Copyright 2026 Jonathan Wilson. This is an unmodified build of sndconvert,
simex and audiocore from https://github.com/jonwil/sagetools. See bundle.json for
the source revision and the hashes of the exact files in this bundle.
This is a standalone executable, not linked into the Uprising compiler.

The accompanying sndconvert-source.zip contains the complete sources used for
this build, the original projects and the original license files. Preserve
LICENSE (GNU GPL), lamelicense.txt (GNU Library GPL), and generalslicense.md
(Electronic Arts additional terms as supplied by upstream). There is no EA
endorsement. The source ZIP does not include unrelated tools from sagetools.

To rebuild or modify the encoder, extract sndconvert-source.zip to an empty
directory. In a Visual Studio 2022 Developer PowerShell with the C++ workload
and a Windows SDK installed, run the following from the extracted source:

    msbuild .\sndconvert\sndconvert.vcxproj /m /p:Configuration=Release /p:Platform=Win32 "/p:SolutionDir=$PWD/" "/p:OutDir=$PWD/out/"

The executable uses the Microsoft Visual C++ v14 x86 runtime. Obtain the
runtime separately from Microsoft if Windows does not already have it.
https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist
'@ | Set-Content -LiteralPath (Join-Path $out 'SNDConvert-NOTICE.md') -Encoding utf8
$files=@(foreach($name in 'sndconvert.exe','sndconvert-source.zip','LICENSE','lamelicense.txt','generalslicense.md','SNDConvert-NOTICE.md'){
    [ordered]@{Name=$name;Sha256=(Get-FileHash -LiteralPath (Join-Path $out $name)).Hash}
})
[IO.File]::WriteAllText((Join-Path $out 'bundle.json'),([ordered]@{Format='RebornSndConvertBundle1';Upstream='https://github.com/jonwil/sagetools';Revision=$revision;Configuration='Release';Platform='Win32';Files=$files}|ConvertTo-Json -Depth 4))
Write-Output "Reborn: bundled sndconvert and its corresponding source from $revision in $out"
