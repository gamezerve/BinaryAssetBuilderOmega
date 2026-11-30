# Reborn: create an Inno Setup executable from an explicit release payload, not by archiving alpha.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$OutputDirectory,
    [Parameter(Mandatory)][string]$SndConvertBundleDirectory,
    [Parameter(Mandatory)][string]$DotNetAppHostPackDirectory,
    [Parameter(Mandatory)][string]$VCRedistDirectory,
    [string]$Repository=(Split-Path -Parent $PSScriptRoot),
    [string]$CompilerDirectory,
    [string]$RuntimeDirectory,
    [string]$StudioSourceDirectory,
    [string]$SageXmlDirectory,
    [string]$InnoCompiler=(Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6/ISCC.exe'),
    [ValidatePattern('^\d+\.\d+(\.\d+)?$')][string]$Version='1.13'
)
$ErrorActionPreference='Stop'
if($PSVersionTable.PSVersion.Major-lt 7){throw 'Build Setup with PowerShell 7.'}
$repo=[IO.Path]::GetFullPath($Repository)
if(!$CompilerDirectory){$CompilerDirectory=Join-Path $repo 'source/BinaryAssetBuilder.ManifestInspector/bin/x86/Release/net8.0'}
if(!$RuntimeDirectory){$RuntimeDirectory=Join-Path $repo 'alpha/runtime'}
if(!$StudioSourceDirectory){$StudioSourceDirectory=Join-Path $repo 'Working RA3 Compiler for Reference'}
if(!$SageXmlDirectory){$SageXmlDirectory=Join-Path $repo 'alpha/SageXML'}
$out=[IO.Path]::GetFullPath($OutputDirectory)
if(Test-Path -LiteralPath $out){throw 'Use a fresh Setup output directory.'}
$null=New-Item -ItemType Directory -Path $out
$stage=Join-Path $out 'Payload'
$null=New-Item -ItemType Directory -Path $stage
$candidate=Join-Path $out 'CompilerDistribution'

# Reborn: reuse the signed-host, private-path and pinned encoder release checks already required by the compiler distribution.
& (Join-Path $repo 'scripts/New-Ra3Ep1CompilerOnlyCandidate.ps1') -CompilerDirectory $CompilerDirectory `
    -DotNetNoticeDirectory (Join-Path $RuntimeDirectory 'dotnet-x86') -DotNetAppHostPackDirectory $DotNetAppHostPackDirectory `
    -SndConvertBundleDirectory $SndConvertBundleDirectory -ProjectLicense (Join-Path $repo 'LICENSE') `
    -ValidationDocument (Join-Path $repo 'docs/UPRISING_SDK_LICENSING_AND_TECHNICAL_VALIDATION.md') -OutputDirectory $candidate | Out-Host

#-------------------------------------------------------------------------------------------------
<# Reborn: copy only confined, physical inputs into fresh relative destinations. #>
#-------------------------------------------------------------------------------------------------
function Add-Payload([string]$Source,[string]$Relative) {
    if([IO.Path]::IsPathRooted($Relative) -or $Relative -match '(^|[/\\])\.\.([/\\]|$)|:') {throw "Unsafe payload destination: $Relative"}
    $file=Get-Item -LiteralPath $Source -Force
    if($file.PSIsContainer){throw "Expected a file: $Source"}
    for($item=$file;$null-ne $item;$item=if($item.PSIsContainer){$item.Parent}else{$item.Directory}){
        if($item.Attributes-band [IO.FileAttributes]::ReparsePoint){throw "Redirected distribution input: $Source"}
    }
    $dest=Join-Path $stage $Relative
    $null=New-Item -ItemType Directory -Path (Split-Path -Parent $dest) -Force
    [IO.File]::Copy($file.FullName,$dest,$false)
}
$inventory=Get-Content -Raw (Join-Path $candidate 'candidate-manifest.json') | ConvertFrom-Json
foreach($entry in $inventory.Files){
    if($entry.Path -notmatch '^(tools/|notices/|scripts/|LICENSE$)'){continue}
    $source=Join-Path $candidate $entry.Path
    if((Get-FileHash -LiteralPath $source).Hash-cne $entry.Sha256){throw "Candidate source mismatch: $($entry.Path)"}
    Add-Payload $source $entry.Path
}

# Reborn: installer runtime inputs are limited to two vendor runtime trees, not runtime/vc-x86 copied from Windows.
foreach($runtime in 'powershell','dotnet-x86'){
    $root=Join-Path $RuntimeDirectory $runtime
    foreach($notice in 'LICENSE.txt','ThirdPartyNotices.txt'){
        if(!(Test-Path -LiteralPath (Join-Path $root $notice) -PathType Leaf)){throw "Vendor notice missing: $runtime/$notice"}
    }
    foreach($file in Get-ChildItem -LiteralPath $root -Recurse -Force -File){
        if($file.Extension-in '.pdb','.nupkg'){continue}
        Add-Payload $file.FullName ('runtime/'+$runtime+'/'+[IO.Path]::GetRelativePath($root,$file.FullName))
    }
}
$vcLeafs=@('msvcp140.dll','msvcp140_1.dll','msvcp140_2.dll','msvcp140_atomic_wait.dll','msvcp140_codecvt_ids.dll','vcruntime140.dll','concrt140.dll')
foreach($arch in 'x86','x64'){
    $dest=if($arch-eq 'x86'){'tools/audio'}else{'tools/compiler'}
    foreach($leaf in $vcLeafs+@($(if($arch-eq 'x64'){'vcruntime140_1.dll'}))){
        Add-Payload (Join-Path $VCRedistDirectory "$arch/Microsoft.VC143.CRT/$leaf") "$dest/$leaf"
    }
    Add-Payload (Join-Path $VCRedistDirectory "$arch/Microsoft.VC143.OPENMP/vcomp140.dll") "$dest/vcomp140.dll"
}
$inno=Get-Item -LiteralPath $InnoCompiler
Add-Payload (Join-Path $inno.DirectoryName 'license.txt') 'notices/inno-setup/LICENSE.txt'
$vcNotice=Join-Path $stage 'notices/vc-redist/README.txt'
$null=New-Item -ItemType Directory -Path (Split-Path -Parent $vcNotice) -Force
[IO.File]::WriteAllLines($vcNotice,@('Reborn: Microsoft Visual C++ app-local x86/x64 Redistributable libraries.','Copyright Microsoft Corporation.','Source: Visual Studio 2022 VC/Redist/MSVC/'+(Split-Path -Leaf $VCRedistDirectory),
    'https://learn.microsoft.com/en-us/cpp/windows/redistributing-visual-cpp-files','https://visualstudio.microsoft.com/license-terms/'))

# Reborn: include exactly the two requested Studio files and the unmodified local SDK terms.
foreach($leaf in 'EALAModStudio.exe','EALABuild.dll'){
    $studioFile=Join-Path $StudioSourceDirectory $leaf
    if([Reflection.AssemblyName]::GetAssemblyName($studioFile).Name-cne [IO.Path]::GetFileNameWithoutExtension($leaf)){
        throw "Unexpected Studio assembly: $leaf"
    }
    Add-Payload $studioFile $leaf
}
Add-Payload (Join-Path $StudioSourceDirectory 'EULA for RA3 MOD SDK.rtf') 'notices/ea-mod-sdk/EULA for RA3 MOD SDK.rtf'
# Reborn: include the project-owned adapter and the CLR4 configuration separately from the Studio binaries.
foreach($leaf in 'EALAModStudio.exe.config','defaultscript.cs'){
    Add-Payload (Join-Path $repo "alpha/studio/$leaf") $leaf
}
$lifecycle=Join-Path $stage 'tools/studio/RebornStudioLifecycle.exe'
$null=New-Item -ItemType Directory -Path (Split-Path -Parent $lifecycle) -Force
$csc=Join-Path $env:WINDIR 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
& $csc /nologo /target:exe /platform:anycpu /codepage:65001 /reference:System.Windows.Forms.dll /reference:System.Drawing.dll ('/out:'+$lifecycle) (Join-Path $repo 'alpha/studio/RebornStudioLifecycle.cs')
if($LASTEXITCODE){throw 'Studio lifecycle build failed.'}
foreach($leaf in 'Invoke-Ra3Ep1DevAlphaBuild.ps1','Invoke-Ra3Ep1ConscriptAlphaBuild.ps1','Invoke-Ra3Ep1AlphaBuild.ps1','New-Ra3Ep1MissingArtPlaceholders.ps1','Ra3Ep1BuildLog.ps1','Ra3Ep1GlobalData.ps1','Ra3Ep1BuildStages.ps1','Ra3Ep1Maps.ps1','Ra3Ep1MapCache.ps1','Ra3Ep1FinalPackage.ps1','Ra3Ep1PortablePaths.ps1'){
    Add-Payload (Join-Path $repo "scripts/$leaf") "scripts/$leaf"
}
Add-Payload (Join-Path $PSScriptRoot 'Installer/Complete-UprisingSdkInstall.ps1') 'scripts/Complete-UprisingSdkInstall.ps1'
# Reborn: maintain a separate audited build-time data root, but compile both payloads into the same installer.
$authoringStage=Join-Path $out 'AuthoringPayload'
$alphaData=& (Join-Path $PSScriptRoot 'New-UprisingAlphaSdkData.ps1') -Repository $repo -Destination $authoringStage -SageXmlDirectory $SageXmlDirectory
Add-Payload (Join-Path $repo 'docs/UPRISING_SDK_SETUP.md') 'README.md' 
Add-Payload (Join-Path $repo 'docs/RA3EP1_LOCAL_RETAIL_CATALOG.md') 'Documentation/RA3EP1_LOCAL_RETAIL_CATALOG.md'
Add-Payload (Join-Path $repo 'docs/AUDIOFILE_AUTHORING.md') 'Documentation/AUDIOFILE_AUTHORING.md'
$compilerFiles=@(Get-ChildItem -LiteralPath (Join-Path $stage 'tools/compiler') -File | ForEach-Object {
    [pscustomobject]@{Name=$_.Name;Sha256=(Get-FileHash -LiteralPath $_.FullName).Hash}
})
[IO.File]::WriteAllText((Join-Path $stage 'toolchain.json'),([ordered]@{Format='RebornDevSdk1';Files=$compilerFiles}|ConvertTo-Json -Depth 4))

# Reborn: keep the tool payload distinct from authoring content and exclude prepared catalogs and installed-game binaries.
$payloadFiles=@(Get-ChildItem -LiteralPath $stage -Recurse -Force -File | ForEach-Object {
    $relative=[IO.Path]::GetRelativePath($stage,$_.FullName).Replace('\','/')
    if($relative -match '^(catalogs/|mods/|SageXML/|Schemas/|Art/|Audio/|tools/resources/)' -or
       $relative -match '(?i)(\.(big|game|csf|bin|map|tga|dds|w3x|wav|bik|vp6|easnd|pdb)$|(^|/)(audio\.dll)$)'){
        throw "Prohibited payload file: $relative"
    }
    [pscustomobject]@{Path=$relative;Bytes=$_.Length;Sha256=(Get-FileHash -LiteralPath $_.FullName).Hash}
})
$receipt=Join-Path $out 'payload-manifest.json'
$embeddedFiles=@($payloadFiles)+@($alphaData.Files)
[IO.File]::WriteAllText($receipt,([ordered]@{Format='RebornUprisingSdkSetup2';Version=$Version;BundlesStudio=$true;BundlesSageXml=$true;BundlesSchemas=$true;BundlesComparison=$true;EmbeddedAuthoringData=$true;RequiresSidecar=$false;AlphaSampleFiles=$alphaData.SampleFiles;NoInputMapsFixed=$true;RequiresLocalSchemas=$false;PublicRedistributionReviewed=$false;IncludesRetailArchives=$false;Files=$embeddedFiles}|ConvertTo-Json -Depth 5))
& $inno.FullName '/Qp' "/DPayloadDir=$stage" "/DAuthoringDir=$authoringStage" "/DBuildStudioVersion=$Version" "/O$out" (Join-Path $PSScriptRoot 'Installer/UprisingBuildStudio.iss')
if($LASTEXITCODE){throw 'Inno Setup compilation failed.'}
$setup=Join-Path $out "UprisingModBuildStudio-Setup-$Version.exe"
$digest=(Get-FileHash -LiteralPath $setup).Hash
[IO.File]::WriteAllText($setup+'.sha256',"$digest  $(Split-Path -Leaf $setup)`r`n")
[pscustomobject]@{Setup=$setup;SHA256=$digest;PayloadManifest=$receipt;PayloadFiles=$embeddedFiles.Count}
