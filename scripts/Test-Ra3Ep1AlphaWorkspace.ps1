# Reborn: exercise a prepared local workspace's prebuilt backend and own negative fixtures without opening Studio or a game.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Workspace,[Parameter(Mandatory)][string]$StaticManifest,[string]$GlobalManifest)
$ErrorActionPreference='Stop'
if($PSVersionTable.PSVersion.Major-lt 7){throw 'PowerShell 7 is required.'}
$Workspace=[IO.Path]::GetFullPath($Workspace)
$inventory=Get-Content -LiteralPath (Join-Path $Workspace 'workspace-preparation.json') -Raw|ConvertFrom-Json
foreach($entry in $inventory.Files){
    if([IO.Path]::IsPathRooted($entry.Relative) -or $entry.Relative.Contains('..') -or $entry.Relative.Contains(':')){throw 'Invalid workspace inventory path.'}
    $path=Join-Path $Workspace $entry.Relative
    # Reborn: a redirected subdirectory is refused as well as a redirected file before inventory reads.
    for($item=Get-Item -LiteralPath $path;$null-ne $item;$item=if($item.PSIsContainer){$item.Parent}else{$item.Directory}){
        if(($item.Attributes-band [IO.FileAttributes]::ReparsePoint)-ne 0){throw 'Redirected workspace inventory refused.'}
    }
    if((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash-ne $entry.Sha256){throw ('Workspace inventory mismatch: '+$entry.Relative)}
}
if(Test-Path -LiteralPath (Join-Path $Workspace 'source')){throw 'Clean alpha test must not contain a source build tree.'}
$test=Join-Path $Workspace ('offline-test-'+[guid]::NewGuid().ToString('N'))
$null=New-Item -ItemType Directory -Path $test
$runtime=(Get-Process -Id $PID).Path
$driver=Join-Path $Workspace 'scripts/Invoke-Ra3Ep1AlphaBuild.ps1'
$compiler=Join-Path $Workspace 'tools/compiler'
$output=Join-Path $Workspace 'builtmods'
$rows=[Collections.Generic.List[object]]::new()
# Reborn: execute the copied driver in child PowerShell processes so failure exit codes cannot terminate the test harness.
# Reborn: exercise both pair revisions alongside all four unchanged single-armor golden packages.
foreach($name in @('Reborn','Armor250','ArmorCannon','SovietArmor','CombinedArmor','CombinedStrong')){
    # Reborn: every exported sample must satisfy the unchanged Studio adapter's mod-name bound.
    if($name.Length-gt 15){throw 'Sample exceeds Studio mod-name length.'}
    $before=@(Get-ChildItem -LiteralPath $output -Directory).FullName
    $log=Join-Path $test ($name+'.log')
    & $runtime -NoProfile -File $driver -ModXml (Join-Path $Workspace ('mods/'+$name+'/data/mod.xml')) -StaticManifest $StaticManifest -CompilerDirectory $compiler -OutputRoot $output *> $log
    if($LASTEXITCODE-ne 0){throw ('Prebuilt workspace build failed: '+$log)}
    $created=@(Get-ChildItem -LiteralPath $output -Directory|Where-Object FullName -NotIn $before)
    if($created.Count-ne 1){throw 'Expected exactly one fresh alpha output.'}
    $receipt=Get-Content -LiteralPath (Join-Path $created[0].FullName 'alpha-build.json') -Raw|ConvertFrom-Json
    $build=Get-Content -LiteralPath $receipt.BuildReceipt -Raw|ConvertFrom-Json
    # Reborn: pair receipts have two independent member value sets; verify the combined golden without treating it as one GUN scalar.
    if($name -cin @('CombinedArmor','CombinedStrong')){
        # Reborn: pin each complete shared-stream package independently; a single-member digest cannot satisfy this check.
        $digest=if($name-ceq 'CombinedStrong'){'A9878D5120EF7037C2B2C4ABEC2679BBB6B57EEC9B3D35CCFE2644A8AA368385'}else{'826859F2CD92D840B37D0AABB239DF1C799F433A3A8014912F34757AEF5554E3'}
        if($receipt.ArmorCount-ne 2 -or $build.ArmorCount-ne 2 -or @($receipt.Assets).Count-ne 2 -or @($build.Assets).Count-ne 2 -or $build.ArchiveSha256-cne $digest -or -not $receipt.PrebuiltCompilerUsed -or -not $build.ActualCoreOutputUsed -or -not $build.AuthoredPayloadVerified -or $build.GameExecuted){throw 'Combined package receipt differs.'}
        # Reborn: pair builds obey the same isolated prebuilt compiler boundary as single-armor samples.
        if($receipt.CompilerPath-cne (Join-Path $compiler 'BinaryAssetBuilder.ManifestInspector.exe') -or (Test-Path -LiteralPath (Join-Path $created[0].FullName 'compiler-build.log'))){throw 'Combined build escaped the prebuilt compiler boundary.'}
        foreach($identity in @('AlliedConYardArmor','SovietConYardArmor')){
            $member=@($build.Assets|Where-Object ArmorId -CEQ $identity)
            $expected=if($identity-ceq 'AlliedConYardArmor' -and $name-ceq 'CombinedArmor'){250}else{5000}
            if($member.Count-ne 1 -or $member[0].EditableFloatCount-ne 18 -or $member[0].Percentages.'Armor/GUN'-ne $expected){throw 'Combined member values differ.'}
        }
        $text=Get-Content -LiteralPath $log -Raw
        # Reborn: valid legacy authoring routes report their results, not unconditional coverage warnings.
        if($text -match '(?m)^Warning: ALPHA00[1-6]\b' -or $text.Contains('Error: ALPHA100') -or $text.Contains('Critical: ALPHA101')){throw 'Combined callback diagnostics differ.'}
        $rows.Add([pscustomobject]@{Sample=$name;ArmorCount=2;Receipt=(Join-Path $created[0].FullName 'alpha-build.json');ArchiveSha256=$digest})
        continue
    }
    # Reborn: preserve both legacy golden packages and independently pin the new non-GUN example.
    $expected=switch($name){'Reborn'{5000};'Armor250'{250};'ArmorCannon'{100};'SovietArmor'{5000}}
    $digest=switch($name){'Reborn'{'DD7DE09E3A81B9714DC2861ADE0AA9ECDFE72A1851EDD1ED20BE2155EF31C2DC'};'Armor250'{'E97EAEE9D2B423AC7360C9A401FAB1EC9A55B60F50B9F02BB74CEDC9E8B38F7E'};'ArmorCannon'{'40C09781BAB82643FBBC6DF5A8DFA674B74BF16B8B93F4A5B605FF5778F0BE7F'};'SovietArmor'{'0414E554AE9049631B163C508806F2A5EC2AE277030CE1A5DEE9374150C483BD'}}
    # Reborn: independently check faction identity in both receipts, not just the numeric GUN value and known archive digest.
    $identity=if($name-ceq 'SovietArmor'){'SovietConYardArmor'}else{'AlliedConYardArmor'}
    if($receipt.ArmorId-cne $identity -or $build.ArmorId-cne $identity){throw 'Sample armor identity differs.'}
    if(-not $receipt.PrebuiltCompilerUsed -or $receipt.CompilerPath-cne (Join-Path $compiler 'BinaryAssetBuilder.ManifestInspector.exe') -or $build.GunPercent-ne $expected -or $build.ArchiveSha256-cne $digest -or $build.GameExecuted -or -not $build.AuthoredPayloadVerified){throw 'Workspace receipt/package differs.'}
    if($receipt.EditableFloatCount-ne 18 -or $build.EditableFloatCount-ne 18 -or ($name-eq 'ArmorCannon' -and $build.Percentages.'Armor/CANNON'-ne 5000)){throw 'Expanded armor values differ.'}
    if(Test-Path -LiteralPath (Join-Path $created[0].FullName 'compiler-build.log')){throw 'Standalone build unexpectedly rebuilt repository source.'}
    $text=Get-Content -LiteralPath $log -Raw
    if($text -match '(?m)^Warning: ALPHA00[1-6]\b'){throw 'Obsolete alpha warnings reached a successful build.'}
    # Reborn: successful packages must not carry the failure marker that drives EA Studio's callback.
    if($text.Contains('Error: ALPHA100') -or $text.Contains('Critical: ALPHA101')){throw 'Successful build emitted a failure diagnostic.'}
    $rows.Add([pscustomobject]@{Sample=$name;GunPercent=$expected;Receipt=(Join-Path $created[0].FullName 'alpha-build.json');ArchiveSha256=$digest})
}
# Reborn: source-aware workspaces use the same selected-mod driver with only the focused schema allowlist and no source repository.
if(Test-Path -LiteralPath (Join-Path $Workspace 'mods/ArmorSource/data/mod.xml')){
    if(Test-Path -LiteralPath (Join-Path $Workspace 'schemas/ra3ep1/xsd/CnC3Types.xsd')){throw 'Source alpha test unexpectedly relies on a full SDK catalog.'}
    $sample=Join-Path $Workspace 'mods/ArmorSource/data/mod.xml'
    $before=@(Get-ChildItem -LiteralPath $output -Directory).FullName
    $log=Join-Path $test 'ArmorSource.log'
    & $runtime -NoProfile -File $driver -ModXml $sample -StaticManifest $StaticManifest -CompilerDirectory $compiler -OutputRoot $output *> $log
    if($LASTEXITCODE-ne 0){throw ('Armor source workspace build failed: '+$log)}
    $created=@(Get-ChildItem -LiteralPath $output -Directory|Where-Object FullName -NotIn $before)
    if($created.Count-ne 1){throw 'Expected one fresh source alpha output.'}
    $receipt=Get-Content -LiteralPath (Join-Path $created[0].FullName 'alpha-build.json') -Raw|ConvertFrom-Json
    $source=Get-Content -LiteralPath $receipt.SourceReceipt -Raw|ConvertFrom-Json
    $build=Get-Content -LiteralPath $receipt.BuildReceipt -Raw|ConvertFrom-Json
    if($receipt.Profile-cne 'armor-source' -or $receipt.ArmorCount-ne 2 -or $source.ArmorCount-ne 2 -or @($source.Sources).Count-ne 3 -or @($build.ArmorIds).Count-ne 2 -or $build.ArmorIds -cnotcontains 'AlliedConYardArmor' -or $build.ArmorIds -cnotcontains 'RebornNewArmor' -or $build.ArmorIds -ccontains 'RebornSourceBase' -or -not $source.OwnerOnlyOutput -or -not $source.SourceSnapshotsVerified -or $receipt.GameExecuted -or $receipt.RuntimeOverrideProven -or -not $receipt.PrebuiltCompilerUsed -or $receipt.CompilerPath-cne (Join-Path $compiler 'BinaryAssetBuilder.ManifestInspector.exe')){throw 'Source alpha selection/provenance/consumer boundary differs.'}
    if((Get-FileHash -LiteralPath $receipt.PackagePath -Algorithm SHA256).Hash-cne $build.DefaultReaderPackageSha256 -or -not $build.ActualCoreOutputUsed -or -not $build.AuthoredPayloadVerified -or -not $build.DefaultReaderPackage){throw 'Source alpha native/package proof differs.'}
    $text=Get-Content -LiteralPath $log -Raw
    if($text -match '(?m)^Warning: ALPHA00[1-6]\b' -or $text.Contains('Critical: ALPHA101') -or $text.Contains('Error: ALPHA100') -or (Test-Path -LiteralPath (Join-Path $created[0].FullName 'compiler-build.log'))){throw 'Source alpha callback/prebuilt boundary differs.'}
    $rows.Add([pscustomobject]@{Sample='ArmorSource';ArmorCount=2;ArchiveSha256=$build.DefaultReaderPackageSha256;Receipt=(Join-Path $created[0].FullName 'alpha-build.json')})
    # Reborn: validation must prepare Includes without producing native output, a BIG or successful alpha receipt.
    $before=@(Get-ChildItem -LiteralPath $output -Directory).FullName;$log=Join-Path $test 'source-validation.log'
    & $runtime -NoProfile -File $driver -ModXml $sample -ValidateOnly -StaticManifest $StaticManifest -CompilerDirectory $compiler -OutputRoot $output *> $log
    if($LASTEXITCODE-ne 0){throw 'Source validation-only failed.'}
    $validation=@(Get-ChildItem -LiteralPath $output -Directory|Where-Object FullName -NotIn $before)
    if($validation.Count-ne 1 -or (Test-Path -LiteralPath (Join-Path $validation[0].FullName 'alpha-build.json')) -or @(Get-ChildItem -LiteralPath $validation[0].FullName -Recurse -Filter '*.big').Count-ne 0){throw 'Source validation-only published a package.'}
    # Reborn: a plain three-member authored declaration automatically selects the new source route, without Includes or a sidecar flag.
    $multi=Join-Path $test 'multi.xml'
    [IO.File]::WriteAllText($multi,'<!-- Reborn: owned general declaration fixture. --><AssetDeclaration xmlns="uri:ea.com:eala:asset"><ArmorTemplate id="First"/><ArmorTemplate id="Second"><Armor Damage="GUN" Percent="250.5"/></ArmorTemplate><ArmorTemplate id="Third" Default="75.5%"/></AssetDeclaration>')
    $before=@(Get-ChildItem -LiteralPath $output -Directory).FullName;$log=Join-Path $test 'multi.log'
    & $runtime -NoProfile -File $driver -ModXml $multi -StaticManifest $StaticManifest -CompilerDirectory $compiler -OutputRoot $output *> $log
    if($LASTEXITCODE-ne 0){throw ('General declaration alpha build failed: '+$log)}
    $created=@(Get-ChildItem -LiteralPath $output -Directory|Where-Object FullName -NotIn $before)
    if($created.Count-ne 1){throw 'General declaration produced unexpected outputs.'}
    $multiReceipt=Get-Content -LiteralPath (Join-Path $created[0].FullName 'alpha-build.json') -Raw|ConvertFrom-Json
    if($multiReceipt.Profile-cne 'armor-source' -or $multiReceipt.ArmorCount-ne 3){throw 'General declaration routing differs.'}
    # Reborn: unsupported source features must mark the actual Studio callback as failed, with no final alpha receipt.
    foreach($fault in @('missing-include','unknown-define','duplicate-id','mixed-source','arithmetic')){
        $bad=switch($fault){
            'missing-include'{'<Includes><Include type="instance" source="Missing.xml"/></Includes><ArmorTemplate id="Bad"/>'}
            'unknown-define'{'<Defines/><ArmorTemplate id="Bad" Default="=$UNKNOWN"/>'}
            'duplicate-id'{'<ArmorTemplate id="Bad"/><ArmorTemplate id="bad"/>'}
            'mixed-source'{'<Defines/><ArmorTemplate id="Bad"/><WeaponTemplate id="BadWeapon"/>'}
            'arithmetic'{'<Defines/><ArmorTemplate id="Bad" Default="=1+2"/>'}
        }
        $input=Join-Path $test ($fault+'.xml');[IO.File]::WriteAllText($input,('<AssetDeclaration xmlns="uri:ea.com:eala:asset">'+$bad+'</AssetDeclaration>'))
        $before=@(Get-ChildItem -LiteralPath $output -Directory).FullName;$log=Join-Path $test ($fault+'.log')
        & $runtime -NoProfile -File $driver -ModXml $input -StaticManifest $StaticManifest -CompilerDirectory $compiler -OutputRoot $output *> $log
        $code=$LASTEXITCODE;$text=Get-Content -LiteralPath $log -Raw
        if($code-ne 1 -or -not $text.Contains('Error: ALPHA100') -or -not $text.Contains('Critical: ALPHA101')){throw 'Source refusal callback differs.'}
        foreach($partial in @(Get-ChildItem -LiteralPath $output -Directory|Where-Object FullName -NotIn $before)){
            if(Test-Path -LiteralPath (Join-Path $partial.FullName 'alpha-build.json')){throw 'Failed source input published a successful alpha receipt.'}
        }
    }
}
# Reborn: a DTD in an owned negative fixture must fail before publishing any success receipt/package.
$invalid=Join-Path $test 'invalid.xml'
[IO.File]::WriteAllText($invalid,'<!-- Reborn: owned rejection fixture. --><!DOCTYPE x [<!ENTITY x "1">]><ArmorTemplate xmlns="uri:ea.com:eala:asset" id="AlliedConYardArmor"/>')
$before=@(Get-ChildItem -LiteralPath $output -Directory).FullName
$negativeLog=Join-Path $test 'invalid.log'
& $runtime -NoProfile -File $driver -ModXml $invalid -StaticManifest $StaticManifest -CompilerDirectory $compiler -OutputRoot $output *> $negativeLog
# Reborn: assert both detailed error and critical callback markers; EA Studio does not inspect process ExitCode.
$negativeExit=$LASTEXITCODE
$negativeText=Get-Content -LiteralPath $negativeLog -Raw
if($negativeExit-ne 1 -or -not $negativeText.Contains('Error: ALPHA100') -or -not $negativeText.Contains('Critical: ALPHA101')){throw 'Unsupported input did not return the expected error and Studio failure marker.'}
if(@(Get-ChildItem -LiteralPath $output -Directory|Where-Object FullName -NotIn $before).Count-ne 0){throw 'Invalid XML created alpha output.'}
# Reborn: exercise the new weapon dispatch independently of all unchanged armor golden packages.
if(Test-Path -LiteralPath (Join-Path $Workspace 'mods/ConscriptAK47/data/mod.xml')){
    if(-not $GlobalManifest){throw 'Weapon workspace test requires explicit GlobalManifest.'}
    $sample=Join-Path $Workspace 'mods/ConscriptAK47/data/mod.xml'
    $before=@(Get-ChildItem -LiteralPath $output -Directory).FullName
    $weaponLog=Join-Path $test 'ConscriptAK47.log'
    & $runtime -NoProfile -File $driver -ModXml $sample -StaticManifest $StaticManifest -GlobalManifest $GlobalManifest -CompilerDirectory $compiler -OutputRoot $output *> $weaponLog
    if($LASTEXITCODE-ne 0){throw ('Weapon workspace build failed: '+$weaponLog)}
    $created=@(Get-ChildItem -LiteralPath $output -Directory|Where-Object FullName -NotIn $before)
    if($created.Count-ne 1){throw 'Expected one fresh weapon alpha output.'}
    $receipt=Get-Content -LiteralPath (Join-Path $created[0].FullName 'alpha-build.json') -Raw|ConvertFrom-Json
    $build=Get-Content -LiteralPath $receipt.BuildReceipt -Raw|ConvertFrom-Json
    $digest='0225F0ED8B1128BD69FA0CEA807D1E0225F083F037E8A9C15E8FD476E2525B11'
    if($receipt.WeaponId-cne 'SovietAntiInfantryInfantryAK47' -or $receipt.Damage-ne 50 -or $build.Damage-ne 50 -or $build.PackageSha256-cne $digest -or (Get-FileHash -LiteralPath $build.PackagePath).Hash-cne $digest -or -not $receipt.PrebuiltCompilerUsed -or $receipt.CompilerPath-cne (Join-Path $compiler 'BinaryAssetBuilder.ManifestInspector.exe') -or -not $build.ActualCoreOutputUsed -or -not $build.AuthoredPayloadVerified -or $build.GameExecuted){throw 'Selected weapon package/receipt differs.'}
    $text=Get-Content -LiteralPath $weaponLog -Raw
    if($text -match '(?m)^Warning: ALPHA00[1-6]\b' -or $text.Contains('Critical: ALPHA101') -or $text.Contains('Error: ALPHA100') -or (Test-Path -LiteralPath (Join-Path $created[0].FullName 'compiler-build.log'))){throw 'Weapon callback/prebuilt boundary differs.'}
    $rows.Add([pscustomobject]@{Sample='ConscriptAK47';Damage=50;ArchiveSha256=$digest;Receipt=(Join-Path $created[0].FullName 'alpha-build.json')})
    # Reborn: fail each unsupported selected weapon without a success receipt; retained partial diagnostic artifacts are not packages.
    $weaponXml=Get-Content -LiteralPath $sample -Raw
    foreach($fault in @('missing-global','wrong-field','mixed-types')){
        $input=$sample
        if($fault-ceq 'wrong-field'){$input=Join-Path $test 'wrong-weapon.xml';[IO.File]::WriteAllText($input,$weaponXml.Replace('AttackRange="150.0"','AttackRange="151.0"'))}
        if($fault-ceq 'mixed-types'){
            $weapon=[xml]$weaponXml;$armor=[xml](Get-Content -LiteralPath (Join-Path $Workspace 'mods/Reborn/data/mod.xml') -Raw)
            $input=Join-Path $test 'mixed.xml'
            [IO.File]::WriteAllText($input,('<AssetDeclaration xmlns="uri:ea.com:eala:asset">'+$weapon.DocumentElement.OuterXml+$armor.DocumentElement.OuterXml+'</AssetDeclaration>'))
        }
        $before=@(Get-ChildItem -LiteralPath $output -Directory).FullName;$log=Join-Path $test ($fault+'.log')
        $arguments=@('-NoProfile','-File',$driver,'-ModXml',$input,'-StaticManifest',$StaticManifest,'-CompilerDirectory',$compiler,'-OutputRoot',$output)
        if($fault-cne 'missing-global'){$arguments+=@('-GlobalManifest',$GlobalManifest)}
        & $runtime @arguments *> $log
        $text=Get-Content -LiteralPath $log -Raw
        if($LASTEXITCODE-ne 1 -or -not $text.Contains('Error: ALPHA100') -or -not $text.Contains('Critical: ALPHA101')){throw ('Weapon fault accepted or missing failure callback: '+$fault)}
        foreach($created in @(Get-ChildItem -LiteralPath $output -Directory|Where-Object FullName -NotIn $before)){
            if((Test-Path -LiteralPath (Join-Path $created.FullName 'alpha-build.json')) -or @(Get-ChildItem -LiteralPath $created.FullName -Recurse -Filter '*.big').Count){throw 'Rejected weapon published success/package.'}
        }
    }
}
foreach($entry in $inventory.Files){if((Get-FileHash -LiteralPath (Join-Path $Workspace $entry.Relative) -Algorithm SHA256).Hash-ne $entry.Sha256){throw 'Workspace input modified by build.'}}
$report=[pscustomobject]@{Workspace=$Workspace;InventoryPassed=$true;Samples=$rows;
    UnsupportedXmlRefused=$true;EaDiagnosticPrefixesPassed=$true;CriticalFailureMarkerPassed=$true;SuccessHasNoFailureMarker=$true;SourceTreeAbsent=$true;PrebuiltModePassed=$true;
    StudioExecuted=$false;GameExecuted=$false;PublicRedistributionReviewed=$false;UiValidated=$false}
[IO.File]::WriteAllText((Join-Path $test 'workspace-test.json'),($report|ConvertTo-Json -Depth 5))
$report
