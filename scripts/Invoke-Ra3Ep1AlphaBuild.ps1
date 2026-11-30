# Reborn: EA BuildStudio alpha backend; compile admitted selected XML through real Core without install/launch.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$ModXml,[switch]$ValidateOnly,
    [string]$StaticManifest='D:\TEMP\Red Alert 3 Uprising Source Data\Static Data\data\static.manifest',
    [string]$CompilerDirectory,[string]$OutputRoot,[string]$GlobalManifest,[switch]$ArmorSource,[string]$SdkRoot,[string]$SdkDataRoot)
$ErrorActionPreference='Stop'
$repo=Split-Path -Parent $PSScriptRoot
#-------------------------------------------------------------------------------------------------
# Reborn: reject redirected output/compiler ancestry before using an explicitly supplied local directory.
#-------------------------------------------------------------------------------------------------
function Test-AlphaDirectory([string]$Path){
    if(-not [IO.Path]::IsPathFullyQualified($Path)){throw 'Expected an absolute compiler or output directory.'}
    $item=Get-Item -LiteralPath $Path
    if(-not $item.PSIsContainer){throw 'Expected an existing compiler or output directory.'}
    for(;$null-ne $item;$item=$item.Parent){
        if(($item.Attributes-band [IO.FileAttributes]::ReparsePoint)-ne 0){throw 'Redirected compiler or output directory refused.'}
    }
}
# Reborn: identify the failing operation even when the standalone XML backend is run directly.
$errorCode='XMLINPUT'
try {
    if($PSVersionTable.PSVersion.Major-lt 7){throw 'PowerShell 7 is required.'}
    # Reborn: route-specific restrictions are reported only when the selected input fails admission.
    $ModXml=[IO.Path]::GetFullPath($ModXml)
    for($item=Get-Item -LiteralPath $ModXml;$null-ne $item;$item=if($item.PSIsContainer){$item.Parent}else{$item.Directory}){
        if(($item.Attributes-band [IO.FileAttributes]::ReparsePoint)-ne 0){throw 'Redirected mod input refused.'}
    }
    $file=[IO.File]::Open($ModXml,[IO.FileMode]::Open,[IO.FileAccess]::Read,[IO.FileShare]::Read)
    try {
        if($file.Length-eq 0 -or $file.Length-gt 64KB){throw 'Standalone XML input must be nonempty and at most 64 KiB.'}
        $bytes=[byte[]]::new($file.Length);$file.ReadExactly($bytes)
        # Reborn: disallow DTDs and includes; accept one standalone armor or one declaration containing only that armor.
        $settings=[Xml.XmlReaderSettings]::new();$settings.DtdProcessing=[Xml.DtdProcessing]::Prohibit;$settings.XmlResolver=$null;$settings.MaxCharactersInDocument=65536
        $settings.IgnoreWhitespace=$true;$settings.IgnoreComments=$true
        $stream=[IO.MemoryStream]::new($bytes,$false);$reader=[Xml.XmlReader]::Create($stream,$settings)
        try{$xml=[Xml.XmlDocument]::new();$xml.XmlResolver=$null;$xml.Load($reader)}finally{$reader.Dispose();$stream.Dispose()}
        $root=$xml.DocumentElement
        # Reborn: a pair stays a declaration for its separate admission/compile path; the historical one-member path keeps its exact snapshot.
        $isPair=$false;$isWeapon=$false
        if($root.NamespaceURI-cne 'uri:ea.com:eala:asset'){throw 'Expected EA asset namespace.'}
        # Reborn: source directives or a broader armor-only declaration select a distinct path; malformed legacy input is never retried as general XML.
        $sourceMode=[bool]$ArmorSource
        if($root.LocalName-ceq 'AssetDeclaration'){
            $children=@($root.ChildNodes|Where-Object {$_-is [Xml.XmlElement]})
            $metadata=@($children|Where-Object {$_.LocalName -cin @('Includes','Defines','Tags')})
            $armors=@($children|Where-Object {$_.LocalName-ceq 'ArmorTemplate'})
            if($metadata.Count-gt 0 -or ($armors.Count-eq $children.Count -and ($armors.Count-gt 2 -or @($armors|Where-Object {$_.GetAttribute('id') -cnotin @('AlliedConYardArmor','SovietConYardArmor')}).Count-gt 0))){$sourceMode=$true}
        }
        if($sourceMode -and $root.LocalName-cne 'AssetDeclaration'){throw 'Armor source mode requires an AssetDeclaration; standalone legacy samples keep their original admission.'}
        if(-not $sourceMode -and $root.LocalName-ceq 'AssetDeclaration'){
            if(@($root.Attributes|Where-Object Name -NE 'xmlns').Count-ne 0 -or $root.ChildNodes.Count -notin @(1,2) -or @($root.ChildNodes|Where-Object {$_-isnot [Xml.XmlElement]}).Count-ne 0){throw 'This standalone declaration route accepts one or two supported armors and no includes.'}
            if($root.ChildNodes.Count-eq 2){$isPair=$true}else{$root=$root.FirstChild}
        }
        # Reborn: one reviewed weapon is a separate stream path; mixed armor/weapon declarations never use the armor pair route.
        $isWeapon=(-not $isPair -and $root.LocalName-ceq 'WeaponTemplate')
        if(-not $sourceMode -and -not $isPair -and -not $isWeapon -and $root.LocalName-cne 'ArmorTemplate'){throw ('Asset type is unsupported by the standalone XML backend: '+$root.LocalName)}
        if($isWeapon -and -not $GlobalManifest){$errorCode='SDKCONFIG';throw 'AK47 builds require an explicit GlobalManifest; no machine-path fallback is used.'}
        # Reborn: keep all generated validation artifacts isolated; original selected-mod XML remains read-only.
        # Reborn: explicit standalone output stays under a pre-existing checked root; developer defaults remain repository-local.
        $errorCode='BUILDSETUP'
        if(-not $OutputRoot){$OutputRoot=Join-Path $repo 'artifacts'}
        Test-AlphaDirectory $OutputRoot
        $directory=Join-Path $OutputRoot ('RebornAlphaInput-'+[guid]::NewGuid().ToString('N'))
        $null=New-Item -ItemType Directory -Path $directory
        $snapshot=Join-Path $directory $(if($isWeapon){'selected-weapon.xml'}else{'selected-armor.xml'})
        [IO.File]::WriteAllText($snapshot,$root.OuterXml)
        $errorCode='TOOLCHAIN'
        $exe=Join-Path $repo 'source/BinaryAssetBuilder.ManifestInspector/bin/x86/Release/net8.0/BinaryAssetBuilder.ManifestInspector.exe'
        # Reborn: prebuilt mode is explicit for isolated alpha workspaces; normal repository mode still builds current source.
        if($CompilerDirectory){
            Test-AlphaDirectory $CompilerDirectory
            $exe=Join-Path $CompilerDirectory 'BinaryAssetBuilder.ManifestInspector.exe'
            if(-not (Test-Path -LiteralPath $exe -PathType Leaf)){throw 'Prebuilt compiler is missing.'}
            if(((Get-Item -LiteralPath $exe).Attributes-band [IO.FileAttributes]::ReparsePoint)-ne 0){throw 'Redirected compiler refused.'}
        }else{
            $log=Join-Path $directory 'compiler-build.log'
            & dotnet build (Join-Path $repo 'source/BinaryAssetBuilder.ManifestInspector/BinaryAssetBuilder.ManifestInspector.csproj') --no-restore -c Release -p:Platform=x86 -m:1 -nr:false -v:q *> $log
            if($LASTEXITCODE-ne 0){throw ('Compiler build failed; see '+$log)}
        }
        $errorCode='XMLADMISSION'
        # Reborn: use original selected source geometry for Includes, never resolve relative imports from the generated single-file snapshot.
        if($sourceMode){
            $output=Join-Path $directory 'build';$sourceRoot=Split-Path -Parent $ModXml
            # Reborn: standalone diagnostic callers remain strict; the live SDK supplies mod-over-SDK roots explicitly.
            $searchArgs=@();if($SdkRoot){$searchArgs+= $SdkRoot;if($SdkDataRoot){$searchArgs+=$SdkDataRoot}}
            $json=@(& $exe armor-source-preflight $sourceRoot $ModXml $output @searchArgs)
            if($LASTEXITCODE-ne 0){$json|Write-Output;throw 'Armor source preflight failed.'}
            $admission=($json-join [Environment]::NewLine)|ConvertFrom-Json
            if(-not $admission.ValidationOnly -or $admission.OutputCreated -or $admission.ArmorCount-lt 1 -or $admission.ArmorCount-gt 32){throw 'Armor source preflight receipt differs.'}
            if($ValidateOnly){Write-Output 'Reborn: armor source input admitted; validation only, no package built.';return}
            foreach($selection in $admission.PathSearches){Write-Output ('Reborn: source path ['+$selection.Layer+'] '+$selection.LogicalPath+' -> '+$selection.PhysicalPath)}
            $errorCode='ARMORCOMPILE'
            & $exe armor-source-build $sourceRoot $ModXml $output @searchArgs
            if($LASTEXITCODE-ne 0){throw 'Armor source Core/package build failed.'}
            $errorCode='OUTPUTVERIFY'
            $sourceReceipt=Join-Path $output 'armor-source-build.json';$source=Get-Content -LiteralPath $sourceReceipt -Raw|ConvertFrom-Json
            $build=Get-Content -LiteralPath $source.BuildReceipt -Raw|ConvertFrom-Json
            if($source.SourceEntry-cne $ModXml -or -not $source.OwnerOnlyOutput -or -not $source.SourceSnapshotsVerified -or -not $source.SourceSharingLocksHeldThroughBuild -or $source.GameExecuted -or $source.RuntimeOverrideProven -or $source.ArmorCount-ne $admission.ArmorCount -or $source.PreparedSha256-cne $admission.PreparedSha256 -or -not $build.ActualCoreOutputUsed -or -not $build.AuthoredPayloadVerified -or -not $build.DefaultReaderPackage -or $build.ArmorCount-ne $source.ArmorCount){throw 'Armor source selected/prepared/native receipt differs.'}
            # Reborn: exact raw closure identity must match admission, even when a changed comment leaves normalized armor bytes unchanged.
            if(@($source.Sources).Count-ne @($admission.Sources).Count){throw 'Armor source inventory changed after preflight.'}
            foreach($witness in $admission.Sources){
                $actual=@($source.Sources|Where-Object PhysicalPath -CEQ $witness.PhysicalPath)
                if($actual.Count-ne 1 -or $actual[0].Sha256-cne $witness.Sha256){throw 'Armor source bytes changed after preflight.'}
            }
            # Reborn: bind the success receipt to both selected entry bytes and the complete raw source closure, including changes between preflight and build.
            $selectedSha=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))
            $entryWitness=@($source.Sources|Where-Object PhysicalPath -CEQ $ModXml)
            if($entryWitness.Count-ne 1 -or $entryWitness[0].Sha256-cne $selectedSha -or (Get-FileHash -LiteralPath $build.DefaultReaderPackagePath -Algorithm SHA256).Hash-cne $build.DefaultReaderPackageSha256){throw 'Armor source/package hash differs.'}
            $receipt=[pscustomobject]@{Profile='armor-source';ArmorCount=$build.ArmorCount;ArmorIds=$build.ArmorIds;SelectedModXml=$ModXml;SelectedModXmlSha256=$selectedSha;SourceReceipt=$sourceReceipt;BuildReceipt=$source.BuildReceipt;PackagePath=$build.DefaultReaderPackagePath;ConfigPath=$build.ConfigPath;PathSearches=$source.PathSearches;CompilerPath=$exe;PrebuiltCompilerUsed=[bool]$CompilerDirectory;InstalledFilesModified=$false;GameExecuted=$false;RuntimeOverrideProven=$false}
            [IO.File]::WriteAllText((Join-Path $directory 'alpha-build.json'),($receipt|ConvertTo-Json -Depth 6))
            Write-Output ('Reborn: build succeeded. BIG: '+$receipt.PackagePath)
            Write-Output ('Reborn: config: '+$receipt.ConfigPath)
            Write-Output ('Reborn: compiler receipt: '+(Join-Path $directory 'alpha-build.json'))
            return
        }
        # Reborn: the weapon path compiles the admitted selected Damage, never the fixed Damage=50 diagnostic or an armor package.
        if($isWeapon){
            $json=@(& $exe weapon-authoring-preflight $snapshot (Join-Path $directory 'admitted'))
            if($LASTEXITCODE-ne 0){$json|Write-Output;throw 'Selected XML failed AK47 admission.'}
            $admission=($json-join [Environment]::NewLine)|ConvertFrom-Json
            if($ValidateOnly){Write-Output ('Reborn: AK47 input admitted; validation only, no package built. '+$directory);return}
            $output=Join-Path $directory 'build'
            $errorCode='WEAPONCOMPILE'
            & $exe weapon-authored-build $snapshot $output $StaticManifest $GlobalManifest
            if($LASTEXITCODE-ne 0){throw 'Authored AK47 Core/package build failed.'}
            $errorCode='OUTPUTVERIFY'
            $buildReceipt=Join-Path $output 'authored-weapon-build.json'
            $build=Get-Content -LiteralPath $buildReceipt -Raw|ConvertFrom-Json
            # Reborn: determinism evidence is required only when developer tests were requested; native/source/package proof remains mandatory in both modes.
            if($admission.WeaponId-cne $root.GetAttribute('id') -or $build.WeaponId-cne $admission.WeaponId -or $admission.Damage-ne $build.Damage -or $build.EditableFieldCount-ne 1 -or -not $build.ActualCoreOutputUsed -or -not $build.StockBaselineCompared -or -not $build.AuthoredPayloadVerified -or ($env:REBORN_DEVELOPER_BUILD_TESTS-ne '0' -and -not $build.RepeatDeterministic) -or $build.GameExecuted -or $build.InstalledFilesModified){throw 'Authored AK47 receipt differs from admitted selected input.'}
            $receipt=[pscustomobject]@{WeaponId=$build.WeaponId;Damage=$build.Damage;EditableFieldCount=1;SelectedModXml=$ModXml;SelectedModXmlSha256=([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)));BuildReceipt=$buildReceipt;CompilerPath=$exe;PrebuiltCompilerUsed=[bool]$CompilerDirectory;InstalledFilesModified=$false;GameExecuted=$false}
            [IO.File]::WriteAllText((Join-Path $directory 'alpha-build.json'),($receipt|ConvertTo-Json))
            Write-Output ('Reborn: build succeeded. BIG: '+$build.PackagePath)
            Write-Output ('Reborn: config: '+$build.ConfigPath)
            Write-Output ('Reborn: compiler receipt: '+(Join-Path $directory 'alpha-build.json'))
            return
        }
        # Reborn: two assets use their own frozen-document capability and receipt; never concatenate independently built single-asset streams.
        if($isPair){
            $json=@(& $exe armor-pair-authoring-preflight $snapshot (Join-Path $directory 'admitted'))
            if($LASTEXITCODE-ne 0){$json|Write-Output;throw 'Pair XML failed admission.'}
            $admission=($json-join [Environment]::NewLine)|ConvertFrom-Json
            if($ValidateOnly){Write-Output ('Reborn: pair input admitted; no package built. '+$directory);return}
            $output=Join-Path $directory 'build'
            $errorCode='ARMORCOMPILE'
            & $exe armor-pair-authored-build $snapshot $output $StaticManifest
            if($LASTEXITCODE-ne 0){throw 'Pair Core/package build failed.'}
            $errorCode='OUTPUTVERIFY'
            $buildReceipt=Join-Path $output 'pair-build.json'
            $build=Get-Content -LiteralPath $buildReceipt -Raw|ConvertFrom-Json
            if($admission.ArmorCount-ne 2 -or $build.ArmorCount-ne 2 -or @($admission.Assets).Count-ne 2 -or @($build.Assets).Count-ne 2 -or -not $build.ActualCoreOutputUsed -or -not $build.AuthoredPayloadVerified -or -not $build.StockBaselineCompared){throw 'Pair receipt shape or compiler proof differs.'}
            foreach($member in $admission.Assets){
                $compiled=@($build.Assets|Where-Object ArmorId -CEQ $member.ArmorId)
                if($compiled.Count-ne 1 -or $member.EditableFloatCount-ne 18 -or $compiled[0].EditableFloatCount-ne 18 -or @($member.Percentages.PSObject.Properties).Count-ne 18 -or @($compiled[0].Percentages.PSObject.Properties).Count-ne 18){throw 'Pair member receipt differs.'}
                foreach($property in $member.Percentages.PSObject.Properties){
                    if($null-eq $compiled[0].Percentages.PSObject.Properties[$property.Name] -or $compiled[0].Percentages.PSObject.Properties[$property.Name].Value-ne $property.Value){throw 'Pair compiled percentage differs.'}
                }
            }
            $receipt=[pscustomobject]@{ArmorCount=2;Assets=$build.Assets;SelectedModXml=$ModXml;SelectedModXmlSha256=([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)));BuildReceipt=$buildReceipt;CompilerPath=$exe;PrebuiltCompilerUsed=[bool]$CompilerDirectory;InstalledFilesModified=$false;GameExecuted=$false}
            [IO.File]::WriteAllText((Join-Path $directory 'alpha-build.json'),($receipt|ConvertTo-Json -Depth 6))
            Write-Output ('Reborn: build succeeded. BIG: '+$build.PackagePath)
            Write-Output ('Reborn: config: '+$build.ConfigPath)
            return
        }
        $json=@(& $exe armor-authoring-preflight $snapshot (Join-Path $directory 'admitted'))
        if($LASTEXITCODE-ne 0){$json|Write-Output;throw 'Selected XML failed armor admission.'}
        $admission=($json-join [Environment]::NewLine)|ConvertFrom-Json
        if($ValidateOnly){Write-Output ('Reborn: selected mod input admitted; validation only, no package built. '+$directory);return}
        $output=Join-Path $directory 'build'
        $errorCode='ARMORCOMPILE'
        & $exe armor-authored-build $snapshot $output $StaticManifest
        if($LASTEXITCODE-ne 0){throw 'Authored XML/Core/package build failed.'}
        $errorCode='OUTPUTVERIFY'
        $buildReceipt=Join-Path $output 'authored-build.json'
        $build=Get-Content -LiteralPath $buildReceipt -Raw|ConvertFrom-Json
        if(-not $build.ActualCoreOutputUsed -or -not $build.AuthoredPayloadVerified -or $build.GunPercent-ne $admission.GunPercent){throw 'Authored build receipt differs from admitted input.'}
        # Reborn: require the authored identity at both stages; an old compiler cannot silently relabel another faction's package.
        if($admission.ArmorId-cne $root.GetAttribute('id') -or $build.ArmorId-cne $admission.ArmorId){throw 'Compiled armor identity differs from selected input.'}
        # Reborn: compare the whole expanded authored value set, not only GUN; old narrow compiler receipts fail closed.
        if($build.EditableFloatCount-ne 18 -or $admission.EditableFloatCount-ne 18 -or @($build.Percentages.PSObject.Properties).Count-ne 18 -or @($admission.Percentages.PSObject.Properties).Count-ne 18){throw 'Expanded armor receipt must describe all eighteen fields.'}
        foreach($property in $admission.Percentages.PSObject.Properties){
            if($null-eq $build.Percentages.PSObject.Properties[$property.Name] -or $build.Percentages.PSObject.Properties[$property.Name].Value-ne $property.Value){throw 'Compiled percentage receipt differs from admitted input.'}
        }
        $receipt=[pscustomobject]@{SelectedModXml=$ModXml;SelectedModXmlSha256=([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)));AdmissionReport=(Join-Path $directory 'admitted/admission.json');BuildReceipt=$buildReceipt;GunPercent=$build.GunPercent;EditableFloatCount=18;Percentages=$build.Percentages;CompilerPath=$exe;CompilerSha256=(Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash;PrebuiltCompilerUsed=[bool]$CompilerDirectory;SelectedInputAdmitted=$true;CanonicalFixedRecipeUsed=$false;InstalledFilesModified=$false;GameExecuted=$false}
        # Reborn: expose the verified selected identity in the final alpha receipt as well as the admission/Core receipts.
        $receipt|Add-Member -NotePropertyName ArmorId -NotePropertyValue $build.ArmorId
        [IO.File]::WriteAllText((Join-Path $directory 'alpha-build.json'),($receipt|ConvertTo-Json))
        Write-Output ('Reborn: build succeeded. BIG: '+$build.PackagePath)
        Write-Output ('Reborn: config: '+$build.ConfigPath)
        Write-Output ('Reborn: compiler receipt: '+(Join-Path $directory 'alpha-build.json'))
    }finally{$file.Dispose()}
}catch{
    Write-Output ('Error: '+$errorCode+' '+$_.Exception.Message)
    # Reborn: EA Studio ignores the child exit code and only Critical sets stepFailed; retain the detailed Errors row and explicitly fail the GUI step.
    Write-Output 'Critical: XMLBUILDFAILED Build Failed in the standalone XML backend. No package was published.'
    exit 1
}
