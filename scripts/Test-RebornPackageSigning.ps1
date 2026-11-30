# Reborn: exercise a complete signed publication with one disposable key and a private fake Mods root.
param([Parameter(Mandatory)][string]$TestRoot)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'Ra3Ep1FinalPackage.ps1')
$root=[IO.Path]::GetFullPath($TestRoot)
$misc=Join-Path $root 'Misc'
$mods=Join-Path $root 'Mods'
$null=[IO.Directory]::CreateDirectory($misc)
$streams=Join-Path $root 'stream.big'
[IO.File]::WriteAllText($streams,'Reborn: streams fixture')
[IO.File]::WriteAllText((Join-Path $misc 'fixture.txt'),'Reborn: Misc fixture')
if(Get-RebornLocalPackageSigner Reborn $misc){throw 'An unregistered source was authorized to use the real key.'}
$seed=[Security.Cryptography.RSA]::Create(3072)
try{$script:fixtureKey=$seed.ExportParameters($true);$public=$seed.ExportParameters($false)}finally{$seed.Dispose()}
$script:fixtureAuthorized=$true
# Reborn: the temporary override exists only in this worker and never refers to the publisher's key.
function Get-RebornLocalPackageSigner([string]$ModName,[string]$Misc){
    if(!$script:fixtureAuthorized -or $ModName -cne 'Reborn'){return $null}
    $key=[Security.Cryptography.RSA]::Create()
    $key.ImportParameters($script:fixtureKey)
    return $key
}
$first=Publish-RebornFinalPackage Reborn 2.17-beta $streams $misc $mods
$source=Join-Path $misc '.RebornPackage/reborn-package.signature'
if(!(Test-Path -LiteralPath $source) -or !(Test-Path -LiteralPath $first.SignaturePath)){throw 'Missing source or package signature.'}
$signedMisc=[IO.File]::ReadAllBytes($first.SignaturePath)
$offset=$signedMisc.Length-16384
$value=[IO.File]::ReadAllBytes($source)
if([Convert]::ToHexString($signedMisc[$offset..($offset+$value.Length-1)]) -cne [Convert]::ToHexString($value)){throw 'The embedded and source signatures differ.'}
$envelope=[Text.Encoding]::ASCII.GetString($value)
$separator=$envelope.LastIndexOf("Signature`t",[StringComparison]::Ordinal)
$key=[Security.Cryptography.RSA]::Create()
try{
    $key.ImportParameters($public)
    if(!$key.VerifyData([Text.Encoding]::ASCII.GetBytes($envelope.Substring(0,$separator)),[Convert]::FromBase64String($envelope.Substring($separator+10).Trim()),[Security.Cryptography.HashAlgorithmName]::SHA256,[Security.Cryptography.RSASignaturePadding]::Pkcs1)){
        throw 'Publisher signature could not be verified.'
    }
}finally{$key.Dispose()}
$mounts=Get-Content -LiteralPath $first.SkuDefPath
if($mounts.Count -ne 2 -or ($mounts -join '') -match 'Signature' -or (Get-ChildItem -LiteralPath $first.Directory -Filter '*_Signature.big')){throw 'A separate signature carrier was produced.'}
$canonical=[byte[]]$signedMisc.Clone();[Array]::Clear($canonical,$offset,16384)
$canonicalHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($canonical))
if(!$envelope.Contains("`t$canonicalHash`tReborn_2.17-beta_Misc.big`n")){throw 'The signed digest does not bind the blank-slot form of Misc.'}
$repeat=Publish-RebornFinalPackage Reborn 2.17-beta $streams $misc $mods
if([Reborn.PackageFile]::Hash($repeat.SignaturePath) -cne [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($signedMisc)) -or $repeat.MiscEntries -ne 1){throw 'Signing changed its own inputs or produced more than one source record.'}
$script:fixtureAuthorized=$false
$refused=$false
try{$null=Publish-RebornFinalPackage Reborn 2.17-beta $streams $misc $mods}catch{if($_.Exception.Message -notmatch 'publisher key is unavailable'){throw};$refused=$true}
if(!$refused -or !(Test-Path -LiteralPath $repeat.SignaturePath)){throw 'A signed release was not preserved when the key was unavailable.'}
$ordinary=Publish-RebornFinalPackage OtherMod 2.17-beta $streams $misc $mods
if($ordinary.SignaturePath -or $ordinary.MiscEntries -ne 1){throw 'The signer affected an ordinary mod.'}
Write-Output 'Reborn: signed publishing, repeat build, source isolation, missing-key rollback and ordinary mod checks passed.'
