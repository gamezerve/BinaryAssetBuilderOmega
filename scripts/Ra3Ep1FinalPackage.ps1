# Reborn: versioned Documents publication is separate from private compiler staging and never touches a game installation.

# Reborn: OneDrive cloud placeholders are not path redirections; inspect the actual tag instead of rejecting every ReparsePoint attribute.
if(-not ('Reborn.PackageFile' -as [type])){
    Add-Type -TypeDefinition @'
using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.Win32.SafeHandles;
namespace Reborn {
    // Reborn: validate and stream package files without invoking PowerShell for every ancestor or payload block.
    public static class PackageFile {
        // Reborn: query each existing ancestor once and continue checking parents of an absent leaf.
        public static void CheckPath(string path, bool windows) {
            for (string part=Path.GetFullPath(path); part!=null; part=Path.GetDirectoryName(part)) {
                FileAttributes attributes;
                try { attributes=File.GetAttributes(part); }
                catch (FileNotFoundException) { continue; }
                catch (DirectoryNotFoundException) { continue; }
                if ((attributes & FileAttributes.ReparsePoint)!=0 && (!windows || !PackageReparseTag.IsCloud(part)))
                    throw new InvalidDataException("Redirected package path refused: "+part);
            }
        }

        // Reborn: hash source snapshots and published files without invoking a PowerShell command per file.
        public static string Hash(string path) {
            using (var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,65536,FileOptions.SequentialScan))
                return Convert.ToHexString(SHA256.HashData(input));
        }

        // Reborn: hash exactly the bytes written and reject size or content changes against the pre-copy snapshot.
        public static void CopyVerified(string path, Stream output, long length, string expected, byte[] buffer) {
            using (var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,65536,FileOptions.SequentialScan))
            using (var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256)) {
                if (input.Length!=length) throw new InvalidDataException("Misc changed while packaging: "+path);
                Transfer(input,output,length,buffer,hash,null);
                if (input.ReadByte()!=-1 || Convert.ToHexString(hash.GetHashAndReset())!=expected)
                    throw new InvalidDataException("Misc changed while packaging: "+path);
            }
        }

        // Reborn: verify stored bytes independently while accumulating the archive hash used by the package receipt.
        public static void VerifyPayload(Stream input, long length, string expected, byte[] buffer, IncrementalHash archive) {
            using (var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256)) {
                Transfer(input,null,length,buffer,hash,archive);
                if (Convert.ToHexString(hash.GetHashAndReset())!=expected)
                    throw new InvalidDataException("Misc payload hash mismatch.");
            }
        }

        // Reborn: stream bounded data in managed code so large movies avoid per-block PowerShell dispatch.
        public static void Transfer(Stream input, Stream output, long remaining, byte[] buffer, IncrementalHash hash, IncrementalHash archive) {
            while (remaining>0) {
                int read=input.Read(buffer,0,(int)Math.Min(remaining,buffer.Length));
                if (read==0) throw new EndOfStreamException("Truncated Misc payload.");
                output?.Write(buffer,0,read);
                hash.AppendData(buffer,0,read);
                archive?.AppendData(buffer,0,read);
                remaining-=read;
            }
        }

    }

    // Reborn: read only reparse metadata without following a junction, symlink or cloud placeholder.
    public static class PackageReparseTag {
        [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
        private static extern SafeFileHandle CreateFile(string path, uint access, uint share, IntPtr security, uint mode, uint flags, IntPtr template);
        [DllImport("kernel32.dll", SetLastError=true)]
        private static extern bool DeviceIoControl(SafeFileHandle handle, uint code, IntPtr input, uint inputLength, byte[] output, uint outputLength, out uint returned, IntPtr overlapped);
        // Reborn: allow only the Microsoft cloud-tag family; name-surrogate and unknown reparse tags remain refused.
        public static bool IsCloud(string path) {
            using (var handle=CreateFile(path,0,7,IntPtr.Zero,3,0x02200000,IntPtr.Zero)) {
                if(handle.IsInvalid) throw new Win32Exception(Marshal.GetLastWin32Error());
                byte[] bytes=new byte[16384]; uint returned;
                if(!DeviceIoControl(handle,0x000900A8,IntPtr.Zero,0,bytes,(uint)bytes.Length,out returned,IntPtr.Zero)) throw new Win32Exception(Marshal.GetLastWin32Error());
                return returned>=8 && (BitConverter.ToUInt32(bytes,0)&0xFFFF0FFFu)==0x9000001Au;
            }
        }
    }
}
'@
}

#-------------------------------------------------------------------------------------------------
<# Reborn: refuse redirected path components before reading Misc or replacing owned published files. #>
#-------------------------------------------------------------------------------------------------
function Assert-RebornPackagePath([string]$Path) {
    [Reborn.PackageFile]::CheckPath($Path,$IsWindows)
}

#-------------------------------------------------------------------------------------------------
<# Reborn: sign only the enrolled publisher's exact Reborn Misc tree; ordinary SDK copies have no private key. #>
#-------------------------------------------------------------------------------------------------
function Get-RebornLocalPackageSigner([string]$ModName,[string]$Misc) {
    if(!$IsWindows -or $ModName -ine 'Reborn' -or [string]::IsNullOrWhiteSpace($Misc)){return $null}
    $local=Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Reborn Uprising SDK/package-signing.json'
    if(!(Test-Path -LiteralPath $local -PathType Leaf)){return $null}
    $config=Get-Content -LiteralPath $local -Raw | ConvertFrom-Json
    if($config.Format -cne 'RebornLocalPackageSigner1' -or $config.Thumbprint -cnotmatch '\A[0-9A-F]{40}\z' -or !$config.MiscPath){throw 'Invalid local Reborn signing configuration.'}
    if([IO.Path]::GetFullPath($Misc) -ine [IO.Path]::GetFullPath($config.MiscPath)){return $null}
    Assert-RebornPackagePath $Misc
    $store=[Security.Cryptography.X509Certificates.X509Store]::new('My','CurrentUser')
    try{
        $store.Open([Security.Cryptography.X509Certificates.OpenFlags]::ReadOnly)
        $matches=$store.Certificates.Find([Security.Cryptography.X509Certificates.X509FindType]::FindByThumbprint,$config.Thumbprint,$false)
        if($matches.Count -ne 1 -or !$matches[0].HasPrivateKey){throw 'The authorized Reborn package signer is unavailable.'}
        $key=[Security.Cryptography.X509Certificates.RSACertificateExtensions]::GetRSAPrivateKey($matches[0])
        if(!$key -or $key.KeySize -ne 3072){if($key){$key.Dispose()};throw 'Invalid Reborn package signing key.'}
        return $key
    }finally{$store.Dispose()}
}

#-------------------------------------------------------------------------------------------------
<# Reborn: sign the package inventory while the fixed final Misc signature slot is entirely zero. #>
#-------------------------------------------------------------------------------------------------
function New-RebornEmbeddedSignature($Key,[string]$Directory,[string]$SkuName,$Inventory,[hashtable]$SizeOverrides=@{}) {
    $carrier=[IO.Path]::GetFileNameWithoutExtension($SkuName)+'_Signature.big'
    $entries=@($Inventory | Where-Object Name -ceq $SkuName)+@($Inventory | Where-Object Name -cne $SkuName)
    if($entries.Count -lt 2 -or $entries.Count -gt 64 -or $entries[0].Name -cne $SkuName){throw 'Invalid inventory for signing.'}
    $mounts=[IO.File]::ReadAllLines((Join-Path $Directory $SkuName))
    if($mounts.Length -ne $entries.Count-1){throw 'The SKUDef and signature inventory differ.'}
    for($i=0;$i -lt $mounts.Length;$i++){
        if($mounts[$i] -cne ('add-big '+$entries[$i+1].Name) -or $entries[$i+1].Name -ceq $carrier){throw 'The SKUDef and signature inventory differ.'}
    }
    $payload=[Text.StringBuilder]::new("RebornUprisingPackage2`n")
    foreach($entry in $entries){
        if($entry.Name -cnotmatch '\A[A-Za-z0-9_.-]{1,96}\z' -or $entry.Sha256 -cnotmatch '\A[0-9A-F]{64}\z'){throw 'Invalid package identity for signing.'}
        [long]$size=if($SizeOverrides.ContainsKey($entry.Name)){$SizeOverrides[$entry.Name]}else{(Get-Item -LiteralPath (Join-Path $Directory $entry.Name)).Length}
        $length=$size.ToString([Globalization.CultureInfo]::InvariantCulture)
        if($size -le 0){throw 'A signed package member cannot be empty.'}
        $null=$payload.Append($length).Append("`t").Append($entry.Sha256).Append("`t").Append($entry.Name).Append("`n")
    }
    $body=$payload.ToString()
    $signature=$Key.SignData([Text.Encoding]::ASCII.GetBytes($body),[Security.Cryptography.HashAlgorithmName]::SHA256,[Security.Cryptography.RSASignaturePadding]::Pkcs1)
    $envelope=[Text.Encoding]::ASCII.GetBytes($body+"Signature`t"+[Convert]::ToBase64String($signature)+"`n")
    # Reborn: callers only use this result as a byte array, not as a pipeline of individual bytes.
    return ,$envelope
}

#-------------------------------------------------------------------------------------------------
<# Reborn: fill only the reserved payload, leaving all signed headers and neighboring game assets untouched. #>
#-------------------------------------------------------------------------------------------------
function Write-RebornEmbeddedSignature([string]$Path,[byte[]]$Envelope) {
    $length=16384
    if($Envelope.Length -ge $length){throw 'The Reborn signature exceeds its fixed Misc allocation.'}
    $file=[IO.File]::Open($Path,[IO.FileMode]::Open,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)
    try{
        if($file.Length -le $length){throw 'The Reborn Misc signature allocation is missing.'}
        $start=$file.Length-$length
        $file.Position=$start
        $blank=[byte[]]::new($length)
        $file.ReadExactly($blank,0,$blank.Length)
        if([Convert]::ToHexString($blank) -cne ('00'*$length)){throw 'The Reborn Misc signature allocation was not empty.'}
        $file.Position=$start
        $file.Write($Envelope,0,$Envelope.Length)
        $file.Flush($true)
    }finally{$file.Dispose()}
}

#-------------------------------------------------------------------------------------------------
<# Reborn: retain the public signature in the mod source without recycling it on the next publication. #>
#-------------------------------------------------------------------------------------------------
function Save-RebornSourcePackageSignature([string]$Misc,[byte[]]$Envelope) {
    $directory=Join-Path $Misc '.RebornPackage'
    $target=Join-Path $directory 'reborn-package.signature'
    Assert-RebornPackagePath $target
    $null=[IO.Directory]::CreateDirectory($directory)
    $pending=Join-Path $directory ('signature-'+[guid]::NewGuid().ToString('N')+'.tmp')
    try{[IO.File]::WriteAllBytes($pending,$Envelope);[IO.File]::Move($pending,$target,$true)}
    finally{[IO.File]::Delete($pending)}
}

#-------------------------------------------------------------------------------------------------
<# Reborn: write and independently read back a streaming BIG4 with root-relative Misc names, bounded 32-bit offsets and unchanged source hashes. #>
#-------------------------------------------------------------------------------------------------
function New-RebornMiscBigs([string]$Source,[string]$Destination,[long]$Limit,[string]$SignatureSlot) {
    if($Limit -lt 16 -or $Limit -gt [uint32]::MaxValue){throw 'Invalid Misc BIG4 size limit.'}
    Assert-RebornPackagePath $Source
    $files=[Collections.Generic.List[IO.FileInfo]]::new();$entries=[Collections.Generic.List[object]]::new();$names=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    if(Test-Path -LiteralPath $Source){
        if(-not(Test-Path -LiteralPath $Source -PathType Container)){throw 'Misc must be a directory.'}
        # Reborn: inspect every directory before recursion so junctions are never traversed.
        $pending=[Collections.Generic.Queue[string]]::new();$pending.Enqueue($Source)
        while($pending.Count){foreach($item in Get-ChildItem -LiteralPath $pending.Dequeue() -Force){Assert-RebornPackagePath $item.FullName;if($item.PSIsContainer){if($item.FullName -ine (Join-Path $Source '.RebornPackage')){$pending.Enqueue($item.FullName)}}elseif($item.Extension -ine '.asset'){$files.Add($item)}}}
    }
    # Reborn: absent, directory-only and excluded-only Misc inputs produce no archive at all.
    [long]$header=16;[long]$size=0
    $archives=[Collections.Generic.List[object]]::new()
    $packFiles=@($files | Sort-Object FullName)
    if($SignatureSlot){$packFiles+=Get-Item -LiteralPath $SignatureSlot}
    foreach($file in $packFiles){
        # Reborn: keep the reserved entry last so only its fixed tail is normalized on authentication.
        $name=if($SignatureSlot -and $file.FullName -ieq $SignatureSlot){'data\reborn\reborn-package.signature'}else{[IO.Path]::GetRelativePath($Source,$file.FullName).Replace('/','\')}
        if($name -cmatch '[^\x20-\x7e]' -or -not $names.Add($name)){throw ('Invalid or duplicate BIG entry: '+$name)}
        $encoded=[Text.Encoding]::ASCII.GetBytes($name+[char]0)
        $directorySize=8+$encoded.Length
        if((((16+$directorySize+7)-band (-bnot 7))+$file.Length) -gt $Limit){throw ('Misc file exceeds the BIG4 size limit: '+$name)}
        if(((($header+$directorySize+7)-band (-bnot 7))+$size+$file.Length) -gt $Limit){
            $archives.Add($entries)
            $entries=[Collections.Generic.List[object]]::new();$header=16;$size=0
        }
        $header+=$directorySize;$size+=$file.Length
        $entries.Add([pscustomobject]@{Name=$name;Bytes=$encoded;File=$file.FullName;Length=$file.Length;Hash=[Reborn.PackageFile]::Hash($file.FullName)})
    }
    if($entries.Count){$archives.Add($entries)}
    for($i=0;$i -lt $archives.Count;$i++){
        $path=if($i -eq 0){$Destination}else{Join-Path ([IO.Path]::GetDirectoryName($Destination)) ([IO.Path]::GetFileNameWithoutExtension($Destination)+'_'+($i+1)+'.big')}
        $sha256=Write-RebornMiscBig $archives[$i] $path
        [pscustomobject]@{Name=[IO.Path]::GetFileName($path);Entries=$archives[$i].Count;Sha256=$sha256}
    }
}

#-------------------------------------------------------------------------------------------------
<# Reborn: write and verify one BIG4 using only the entries assigned to its part. #>
#-------------------------------------------------------------------------------------------------
function Write-RebornMiscBig($Entries,[string]$Destination) {
    [long]$header=16;[long]$size=0
    foreach($entry in $Entries){$header+=8+$entry.Bytes.Length;$size+=$entry.Length}
    $header=($header+7)-band (-bnot 7);$total=$header+$size
    if($total -gt [uint32]::MaxValue){throw 'Misc BIG exceeds the BIG4 32-bit size limit.'}
    $stream=[IO.File]::Open($Destination,[IO.FileMode]::CreateNew,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)
    $writer=[IO.BinaryWriter]::new($stream)
    try {
        $writer.Write([Text.Encoding]::ASCII.GetBytes('BIG4'));$writer.Write([uint32]$total)
        # Reborn: the size word is little endian; directory counts, offsets and lengths are big endian.
        foreach($word in @($entries.Count,$header)){$bytes=[BitConverter]::GetBytes([uint32]$word);[Array]::Reverse($bytes);$writer.Write($bytes)}
        [long]$offset=$header
        foreach($entry in $entries){foreach($word in @($offset,$entry.Length)){$bytes=[BitConverter]::GetBytes([uint32]$word);[Array]::Reverse($bytes);$writer.Write($bytes)};$writer.Write([byte[]]$entry.Bytes);$offset+=$entry.Length}
        while($stream.Position -lt $header){$writer.Write([byte]0)}
        $buffer=[byte[]]::new(262144)
        foreach($entry in $Entries){[Reborn.PackageFile]::CopyVerified($entry.File,$stream,$entry.Length,$entry.Hash,$buffer)}
        $writer.Flush();if($stream.Length -ne $total){throw 'Misc BIG size changed during packaging.'}
        # Reborn: read the stored directory once, then verify payloads sequentially and hash the whole stored archive in the same pass.
        $stream.Position=0;$reader=[IO.BinaryReader]::new($stream,[Text.Encoding]::ASCII,$true)
        if([Text.Encoding]::ASCII.GetString($reader.ReadBytes(4)) -cne 'BIG4' -or $reader.ReadUInt32() -ne $total){throw 'Misc BIG header mismatch.'}
        foreach($expected in @($Entries.Count,$header)){$bytes=$reader.ReadBytes(4);[Array]::Reverse($bytes);if([BitConverter]::ToUInt32($bytes,0) -ne $expected){throw 'Misc BIG directory header mismatch.'}}
        $expectedOffset=$header
        foreach($entry in $Entries){
            foreach($expected in @($expectedOffset,$entry.Length)){$bytes=$reader.ReadBytes(4);[Array]::Reverse($bytes);if([BitConverter]::ToUInt32($bytes,0) -ne $expected){throw 'Misc BIG entry bounds mismatch.'}}
            if([Convert]::ToHexString($reader.ReadBytes($entry.Bytes.Length)) -cne [Convert]::ToHexString($entry.Bytes)){throw 'Misc BIG entry name mismatch.'}
            $expectedOffset+=$entry.Length
        }
        $archiveHash=[Security.Cryptography.IncrementalHash]::CreateHash([Security.Cryptography.HashAlgorithmName]::SHA256)
        try {
            $stream.Position=0
            [Reborn.PackageFile]::Transfer($stream,$null,$header,$buffer,$archiveHash,$null)
            foreach($entry in $Entries){[Reborn.PackageFile]::VerifyPayload($stream,$entry.Length,$entry.Hash,$buffer,$archiveHash)}
            return [Convert]::ToHexString($archiveHash.GetHashAndReset())
        } finally {$archiveHash.Dispose();$reader.Dispose()}
    } finally {$writer.Dispose();$stream.Dispose()}
}

#-------------------------------------------------------------------------------------------------
<# Reborn: share one filename-safe release-label policy between build preflight and final publication without normalizing user-entered versions. #>
#-------------------------------------------------------------------------------------------------
function Assert-RebornModVersion([string]$Version) {
    if($Version -cnotmatch '\A[A-Za-z0-9](?:[A-Za-z0-9._-]{0,46}[A-Za-z0-9])?\z'){throw 'Mod Version must be 1-48 characters using letters, digits, dots, underscores or hyphens, and start/end with a letter or digit. Examples: 1.00, 1.0-beta.'}
}

#-------------------------------------------------------------------------------------------------
<# Reborn: keep publication state beside the Mods root, on the same volume and shared by SDKs targeting that root. #>
#-------------------------------------------------------------------------------------------------
function Get-RebornPublishLayout([string]$ModName,[string]$ModsRoot) {
    if($ModName -cnotmatch '\A[A-Za-z0-9_-]{1,48}\z'){throw 'Invalid final mod name.'}
    if(-not $ModsRoot){$documents=[Environment]::GetFolderPath([Environment+SpecialFolder]::MyDocuments);if(-not $documents){throw 'Windows Documents known folder is unavailable.'};$ModsRoot=Join-Path $documents 'Red Alert 3 Uprising/Mods'}
    $root=[IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetFullPath($ModsRoot))
    $parent=[IO.Path]::GetDirectoryName($root)
    # Reborn: use the neutral directory name and remember the previous name for upgrades.
    $base=if($parent){$parent}else{$root}
    $legacyBase=Join-Path $base '.reborn-publish'
    $stateRoot=Join-Path $base '.mod-publish';$legacyRoot=$legacyBase
    if($parent){$leaf=[IO.Path]::GetFileName($root);$stateRoot=Join-Path $stateRoot $leaf;$legacyRoot=Join-Path $legacyRoot $leaf}
    $output=Join-Path $root $ModName;$state=Join-Path $stateRoot $ModName
    Assert-RebornPackagePath $output;Assert-RebornPackagePath $state
    return [pscustomobject]@{Output=$output;State=$state;Lock=(Join-Path $state 'mod-publish.lock');LegacyState=(Join-Path $legacyRoot $ModName);LegacyBase=$legacyBase}
}

#-------------------------------------------------------------------------------------------------
<# Reborn: read only exact-version managed archive names and their content hashes, never arbitrary receipt paths. #>
#-------------------------------------------------------------------------------------------------
function Read-RebornPackageInventory([string]$Receipt,[string]$ModName,[string]$Version) {
    Assert-RebornPackagePath $Receipt
    $old=Get-Content -LiteralPath $Receipt -Raw | ConvertFrom-Json
    if($old.Format -cne 'RebornDocumentsPackage1' -or $old.ModName -cne $ModName -or $old.Version -cne $Version){throw "Unmanaged final package receipt retained: $Receipt"}
    $stem=$ModName+'_'+$Version;$streamsName=$stem+'_Streams.big';$miscName=$stem+'_Misc.big';$skuName=$stem+'.skudef'
    $partPattern='\A'+[regex]::Escape($stem)+'_Misc_(?:[2-9]|[1-9][0-9]+)\.big\z'
    $signatureName=if($ModName -ieq 'Reborn'){$stem+'_Signature.big'}else{$null}
    $files=[Collections.Generic.Dictionary[string,string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach($entry in $old.Files){
        if(($entry.Name -cnotin @($streamsName,$miscName,$skuName) -and $entry.Name -cne $signatureName -and $entry.Name -cnotmatch $partPattern) -or $entry.Sha256 -cnotmatch '\A[0-9A-F]{64}\z'){throw "Unmanaged final package receipt entry retained: $Receipt"}
        if(-not $files.TryAdd($entry.Name,$entry.Sha256)){throw "Duplicate final package receipt entry retained: $Receipt"}
    }
    if(-not $files.ContainsKey($streamsName) -or -not $files.ContainsKey($skuName)){throw "Incomplete final package receipt retained: $Receipt"}
    return ,$files
}

#-------------------------------------------------------------------------------------------------
<# Reborn: acquire the destination's shared publication lock before changing state or moving a package. #>
#-------------------------------------------------------------------------------------------------
function Open-RebornPublishLock($Layout) {
    Assert-RebornPackagePath $Layout.Lock
    $null=New-Item -ItemType Directory -Path $Layout.State -Force
    return [IO.File]::Open($Layout.Lock,[IO.FileMode]::OpenOrCreate,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)
}

#-------------------------------------------------------------------------------------------------
<# Reborn: move legacy receipts verbatim while the caller holds the new lock; retire only idle, empty old lock files. #>
#-------------------------------------------------------------------------------------------------
function Move-RebornLegacyPublishState($Layout,[string]$ModName) {
    # Reborn: accept both the original in-output metadata and metadata from the previous sibling folder.
    $sources=@($Layout.LegacyState,$Layout.Output | Where-Object {Test-Path -LiteralPath $_ -PathType Container})
    $legacyLocks=[Collections.Generic.List[object]]::new()
    try {
        foreach($source in $sources){
            Assert-RebornPackagePath $source
            foreach($name in 'mod-publish.lock','.reborn-publish.lock'){
                $path=Join-Path $source $name
                if(!(Test-Path -LiteralPath $path)){continue}
                Assert-RebornPackagePath $path
                $handle=[IO.File]::Open($path,[IO.FileMode]::Open,[IO.FileAccess]::ReadWrite,[IO.FileShare]::Delete)
                $legacyLocks.Add([pscustomobject]@{Path=$path;Handle=$handle})
                if($handle.Length -ne 0){throw "Unexpected legacy publish lock retained: $path"}
            }
        }
        $pattern='\A\.'+[regex]::Escape($ModName)+'_(?<version>[A-Za-z0-9](?:[A-Za-z0-9._-]{0,46}[A-Za-z0-9])?)\.package\.json\z'
        foreach($source in $sources){
            foreach($file in Get-ChildItem -LiteralPath $source -Filter '*.package.json' -Force -File){
                if($file.Name -cnotmatch $pattern){continue}
                $version=$Matches['version']
                $null=Read-RebornPackageInventory $file.FullName $ModName $version
                $target=Join-Path $Layout.State $file.Name;Assert-RebornPackagePath $target
                if(Test-Path -LiteralPath $target){
                    if([Reborn.PackageFile]::Hash($file.FullName) -cne [Reborn.PackageFile]::Hash($target)){throw "Conflicting legacy package receipt retained: $($file.FullName)"}
                    [IO.File]::Delete($file.FullName)
                }else{[IO.File]::Move($file.FullName,$target)}
            }
        }
        foreach($legacy in $legacyLocks){[IO.File]::Delete($legacy.Path)}
    }finally{foreach($legacy in $legacyLocks){$legacy.Handle.Dispose()}}
    # Reborn: retire only empty legacy directories, leaving any saved recovery generations where they are.
    foreach($directory in @($Layout.LegacyState,[IO.Path]::GetDirectoryName($Layout.LegacyState),$Layout.LegacyBase) | Select-Object -Unique){
        if(!(Test-Path -LiteralPath $directory -PathType Container)){continue}
        Assert-RebornPackagePath $directory
        if(Get-ChildItem -LiteralPath $directory -Force | Select-Object -First 1){continue}
        try{[IO.Directory]::Delete($directory,$false)}catch [IO.IOException]{} # Reborn: another migration may have changed the directory after the check.
    }
}

#-------------------------------------------------------------------------------------------------
<# Reborn: publish streams, optional nonempty Misc and SKUDef with rollback, preserving other versions and refusing unowned or modified collisions. #>
#-------------------------------------------------------------------------------------------------
function Publish-RebornFinalPackage([string]$ModName,[string]$Version,[string]$Streams,[string]$Misc,[string]$ModsRoot,[long]$MiscBigLimit=[uint32]::MaxValue) {
    Assert-RebornModVersion $Version
    $layout=Get-RebornPublishLayout $ModName $ModsRoot;$output=$layout.Output
    $stem=$ModName+'_'+$Version;$streamsName=$stem+'_Streams.big';$miscName=$stem+'_Misc.big';$skuName=$stem+'.skudef';$receiptName='.'+$stem+'.package.json'
    # Reborn: stage and roll back on the destination volume without leaving private artifacts in the mod directory.
    $stage=Join-Path $layout.State ('.reborn-stage-'+[guid]::NewGuid().ToString('N'));$cleanup=$true;$stageOwned=$false
    $receipt=Join-Path $layout.State $receiptName
    $owned=@($streamsName,$miscName,$skuName,$receiptName);$saved=[Collections.Generic.List[object]]::new();$added=[Collections.Generic.List[string]]::new()
    $signed=$null
    $signer=$null
    $publicationLock=Open-RebornPublishLock $layout
    try {
        $null=New-Item -ItemType Directory -Path $output -Force
        Move-RebornLegacyPublishState $layout $ModName
        $null=New-Item -ItemType Directory -Path $stage;$stageOwned=$true
        Copy-Item -LiteralPath $Streams -Destination (Join-Path $stage $streamsName)
        $signer=Get-RebornLocalPackageSigner $ModName $Misc
        $slot=$null
        if($signer){$slot=Join-Path $stage '.signature-slot';[IO.File]::WriteAllBytes($slot,[byte[]]::new(16384))}
        $miscParts=@(New-RebornMiscBigs $Misc (Join-Path $stage $miscName) $MiscBigLimit $slot)
        $miscCount=0
        foreach($part in $miscParts){$miscCount+=$part.Entries}
        if($slot){$miscCount--}
        # Reborn: mirror official SDK order; this SKUDef is a mod fragment, not a replacement game SKU.
        $skuText="add-big $streamsName`r`n";$newFiles=@($streamsName)
        foreach($part in $miscParts){$skuText+="add-big $($part.Name)`r`n";$newFiles+=$part.Name}
        $newFiles+= $skuName
        [IO.File]::WriteAllText((Join-Path $stage $skuName),$skuText,[Text.Encoding]::ASCII)
        # Reborn: Misc receipt hashes are already proved against the stored archive under its exclusive handle.
        $streamsHash=[Reborn.PackageFile]::Hash((Join-Path $stage $streamsName))
        if($streamsHash -cne [Reborn.PackageFile]::Hash($Streams)){throw 'Final streams copy differs.'}
        $inventory=@(
            [pscustomobject]@{Name=$streamsName;Sha256=$streamsHash}
            foreach($part in $miscParts){[pscustomobject]@{Name=$part.Name;Sha256=$part.Sha256}}
            [pscustomobject]@{Name=$skuName;Sha256=[Reborn.PackageFile]::Hash((Join-Path $stage $skuName))}
        )
        # Reborn: old receipts own only verified exact-version files; extra parts follow the same rollback path.
        $previousFiles=[Collections.Generic.Dictionary[string,string]]::new([StringComparer]::OrdinalIgnoreCase)
        $previousSigning=$null
        if(Test-Path -LiteralPath $receipt){
            $previousFiles=Read-RebornPackageInventory $receipt $ModName $Version
            $previousSigning=(Get-Content -LiteralPath $receipt -Raw | ConvertFrom-Json).Signing
        }
        if($signer){
            $signatureName=$miscParts[-1].Name
            $signatureBig=Join-Path $stage $signatureName
            $signed=New-RebornEmbeddedSignature $signer $stage $skuName $inventory
            Write-RebornEmbeddedSignature $signatureBig $signed
            # Reborn: receipts record physical bytes, while the signed manifest uses a zero-filled tail.
            ($inventory | Where-Object Name -ceq $signatureName).Sha256=[Reborn.PackageFile]::Hash($signatureBig)
        }elseif($ModName -ieq 'Reborn' -and ($previousSigning -ceq 'EmbeddedMisc2' -or $previousFiles.ContainsKey($stem+'_Signature.big'))){
            throw 'The existing signed Reborn package was kept because its local publisher key is unavailable.'
        }
        $owned=@($owned+@($miscParts.Name)+@($previousFiles.Keys) | Select-Object -Unique)
        $targets=@{$receiptName=$receipt};Assert-RebornPackagePath $receipt
        foreach($name in $owned){
            if($name -ceq $receiptName){continue}
            $target=Join-Path $output $name;Assert-RebornPackagePath $target
            $targets[$name]=$target
            if($previousFiles.ContainsKey($name)){
                if(-not(Test-Path -LiteralPath $target -PathType Leaf) -or [Reborn.PackageFile]::Hash($target) -cne $previousFiles[$name]){throw ('Modified final package retained: '+$name)}
            }elseif(Test-Path -LiteralPath $target){throw ('Unmanaged final package collision retained: '+$name)}
        }
        $receiptBody=[ordered]@{Format='RebornDocumentsPackage1';ModName=$ModName;Version=$Version;Files=$inventory;MiscEntries=$miscCount}
        if($signed){$receiptBody.Signing='EmbeddedMisc2'}
        [IO.File]::WriteAllText((Join-Path $stage $receiptName),($receiptBody|ConvertTo-Json -Depth 5))
        # Reborn: only explicitly verified files of this exact version move; unrelated mod files never enter cleanup.
        foreach($name in $owned){$target=$targets[$name];if(Test-Path -LiteralPath $target){$backup=Join-Path $stage ($name+'.previous');[IO.File]::Move($target,$backup);$saved.Add([pscustomobject]@{Target=$target;Backup=$backup})}}
        # Reborn: an owned previous Misc is backed up above but not restored on success when the new source has no packaged files.
        foreach($name in @($newFiles)+@($receiptName)){$target=$targets[$name];[IO.File]::Move((Join-Path $stage $name),$target);$added.Add($target)}
        if($signed){
            try{Save-RebornSourcePackageSignature $Misc $signed}
            catch{Write-Warning ('Reborn package signed and published, but the Misc source copy could not be updated: '+$_.Exception.Message)}
        }
    }catch{
        # Reborn: a failed rollback must retain the recovery generation, never delete the user's only previous copies.
        try{foreach($target in $added){[IO.File]::Delete($target)};foreach($savedFile in $saved){[IO.File]::Move($savedFile.Backup,$savedFile.Target)}}catch{$cleanup=$false;throw ('Publication recovery retained at '+$stage+': '+$_.Exception.Message)}
        throw
    }finally{
        if($signer){$signer.Dispose()}
        # Reborn: remove only the exact fresh staging child after checking that no redirected descendants appeared.
        try{if($stageOwned -and $cleanup -and (Test-Path -LiteralPath $stage)){Assert-RebornPackagePath $stage;foreach($item in Get-ChildItem -LiteralPath $stage -Force -Recurse){Assert-RebornPackagePath $item.FullName};Remove-Item -LiteralPath $stage -Recurse -Force}}finally{$publicationLock.Dispose()}
    }
    $miscPaths=@(foreach($part in $miscParts){Join-Path $output $part.Name})
    return [pscustomobject]@{MiscPaths=$miscPaths;Directory=$output;Version=$Version;StreamsPath=(Join-Path $output $streamsName);MiscPath=$(if($miscParts.Count){Join-Path $output $miscName}else{$null});SkuDefPath=(Join-Path $output $skuName);MiscEntries=$miscCount;SignaturePath=$(if($signed){Join-Path $output $signatureName}else{$null})}
}
