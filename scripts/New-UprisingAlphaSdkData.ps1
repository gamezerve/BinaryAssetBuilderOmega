# Reborn: stage the editable Alpha authoring trees for embedding, without generated packages or game archives.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Repository,[Parameter(Mandatory)][string]$Destination,[string]$SageXmlDirectory)
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath($Repository)
$alpha=Join-Path $repo 'alpha'
$output=[IO.Path]::GetFullPath($Destination)
if(Test-Path -LiteralPath $output){throw 'Use a fresh authoring payload directory.'}
if(!$SageXmlDirectory){$SageXmlDirectory=Join-Path $alpha 'SageXML'}
$null=New-Item -ItemType Directory -Path $output
$inventory=[Collections.Generic.List[object]]::new()

#-------------------------------------------------------------------------------------------------
<# Reborn: copy only physical, explicitly selected trees without changing filenames, bytes or alias roots. #>
#-------------------------------------------------------------------------------------------------
function Copy-UprisingDataTree([string]$Source,[string]$Relative,[string]$FileFilter='*',[switch]$TopLevelOnly){
    $base=Get-Item -LiteralPath $Source -Force
    if(!$base.PSIsContainer){throw "Invalid data root: $Source"}
    for($parent=$base;$null-ne $parent;$parent=$parent.Parent){if($parent.Attributes-band [IO.FileAttributes]::ReparsePoint){throw "Redirected data root: $Source"}}
    $filter=if($TopLevelOnly){@{File=$true;Filter=$FileFilter}}else{@{Recurse=$true}}
    $entries=@(Get-ChildItem -LiteralPath $base.FullName -Force @filter)
    foreach($entry in $entries){if($entry.Attributes-band [IO.FileAttributes]::ReparsePoint){throw "Redirected data entry: $($entry.FullName)"}}
    foreach($entry in $entries){
        $rel=($Relative+'/'+[IO.Path]::GetRelativePath($base.FullName,$entry.FullName)).Replace('\','/')
        # Reborn: these are generated map outputs. Keep the authoring maps in SampleMod/Data/Maps.
        if($rel -ieq 'mods/SampleMod/Misc/Data/Maps' -or $rel -ilike 'mods/SampleMod/Misc/Data/Maps/*'){continue}
        $target=Join-Path $output $rel
        if($entry.PSIsContainer){$null=[IO.Directory]::CreateDirectory($target);continue}
        # Reborn: non-authoring editor backups and the stock Terrain shell-scrap file are not SDK inputs.
        if($Relative-cne 'mods/SampleMod' -and $entry.Extension-in '.bak','.backup','.xlast','.shs'){continue}
        if($entry.Name-match '\.(?:big|game|exe|dll|pdb|zip|7z)$' -or $entry.Name-match '^\.(?:git|sdk)'){throw "Unexpected executable, archive or workspace data: $rel"}
        $null=[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target))
        [IO.File]::Copy($entry.FullName,$target,$false)
        $stream=[IO.File]::OpenRead($target)
        try{$inventory.Add([pscustomobject]@{Path=$rel;Bytes=$stream.Length;Sha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($stream))})}finally{$stream.Dispose()}
    }
}
foreach($tree in 'mods/SampleMod','Art','Audio','Schemas','tools/resources/schemas/ra3ep1/xsd'){
    Copy-UprisingDataTree (Join-Path $alpha $tree) $tree
}
Copy-UprisingDataTree $SageXmlDirectory 'SageXML'
Copy-UprisingDataTree (Join-Path $repo 'tests/fixtures') 'tools/resources/tests/fixtures' -FileFilter '*.xsd' -TopLevelOnly
Copy-UprisingDataTree (Join-Path $alpha 'tools/resources/tests/fixtures/live-alpha/ConscriptBuildTime1/data') 'tools/resources/tests/fixtures/live-alpha/ConscriptBuildTime1/data' -FileFilter 'mod.xml' -TopLevelOnly
foreach($required in 'mods/SampleMod/Data/Static_Mod.xml','Audio/AudioAssets.xml','Schemas/CnC3Types.xsd','tools/resources/schemas/ra3ep1/xsd/CnC3Types.xsd','tools/resources/tests/fixtures/live-alpha/ConscriptBuildTime1/data/mod.xml'){
    if(!(Test-Path -LiteralPath (Join-Path $output $required) -PathType Leaf)){throw "Incomplete Alpha data: $required"}
}
[pscustomobject]@{Root=$output;Files=$inventory.ToArray();SampleFiles=@($inventory | Where-Object Path -like 'mods/SampleMod/*').Count}
