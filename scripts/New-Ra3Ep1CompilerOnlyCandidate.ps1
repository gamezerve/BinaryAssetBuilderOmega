# Reborn: package only reviewed-path compiler components in a private candidate, never the working SDK.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$CompilerDirectory,
    [Parameter(Mandatory)][string]$DotNetNoticeDirectory,
    [Parameter(Mandatory)][string]$DotNetAppHostPackDirectory,
    [Parameter(Mandatory)][string]$SndConvertBundleDirectory,
    [Parameter(Mandatory)][string]$ProjectLicense,
    [Parameter(Mandatory)][string]$ValidationDocument,
    [Parameter(Mandatory)][string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSVersion.Major -lt 7) { throw 'PowerShell 7 is required.' }

#-------------------------------------------------------------------------------------------------
<# Reborn: refuse redirected input and output ancestry before copying any file. #>
#-------------------------------------------------------------------------------------------------
function Assert-PhysicalPath([string]$Path) {
    for ($item = Get-Item -LiteralPath $Path -Force; $null -ne $item; $item = if ($item.PSIsContainer) { $item.Parent } else { $item.Directory }) {
        if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Redirected path refused: $Path" }
    }
}

$compiler = [IO.Path]::GetFullPath($CompilerDirectory)
$output = [IO.Path]::GetFullPath($OutputDirectory)
$archive = "$output.zip"
Assert-PhysicalPath (Split-Path -Parent $output)
if ((Test-Path -LiteralPath $output) -or (Test-Path -LiteralPath $archive)) { throw 'Candidate output already exists.' }

# Reborn: audit this exact distribution build, not the working SDK or earlier artifacts.
$audit = & (Join-Path $PSScriptRoot 'Get-Ra3Ep1AlphaBinaryAudit.ps1') -CompilerDirectory $compiler -OutputPath "$output.binary-audit.json"
if ($audit.FilesWithPrivateHints.Count -or @($audit.AbsoluteDebugPaths | Where-Object { $_ -cne 'BinaryAssetBuilder.ManifestInspector.exe' }).Count) {
    throw 'Rebuild the compiler without absolute/private debug paths before packaging.'
}

#-------------------------------------------------------------------------------------------------
<# Reborn: a generated apphost changes application metadata but retains the host pack’s .text code bytes. #>
#-------------------------------------------------------------------------------------------------
function Get-HostCodeHash([string]$Path) {
    Assert-PhysicalPath $Path
    $stream = [IO.File]::OpenRead($Path)
    try {
        $reader = [Reflection.PortableExecutable.PEReader]::new($stream)
        try {
            if ($reader.PEHeaders.CoffHeader.Machine -ne [Reflection.PortableExecutable.Machine]::I386) { throw 'Expected an x86 apphost.' }
            $section = @($reader.PEHeaders.SectionHeaders | Where-Object Name -CEQ '.text')
            if ($section.Count -ne 1) { throw 'Expected one apphost code section.' }
            $size = [Math]::Min($section[0].VirtualSize, $section[0].SizeOfRawData)
            $bytes = [byte[]]$reader.GetSectionData($section[0].VirtualAddress).GetContent(0, $size)
            # Reborn: the Microsoft host embeds a vendor CI PDB path; do not accept a local replacement for it.
            $codeView = @($reader.ReadDebugDirectory() | Where-Object { $_.Type -eq [Reflection.PortableExecutable.DebugDirectoryEntryType]::CodeView } | ForEach-Object { $reader.ReadCodeViewDebugDirectoryData($_).Path })
            return [pscustomobject]@{ CodeSha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)); CodeView=($codeView -join [Environment]::NewLine) }
        } finally { $reader.Dispose() }
    } finally { $stream.Dispose() }
}

# Reborn: this exact allowlist cannot copy SDK catalogs, schemas, mods, EA tools, or the legacy audio backend.
$names = @(
    'BinaryAssetBuilder.ManifestInspector.exe'
    'BinaryAssetBuilder.ManifestInspector.dll'
    'BinaryAssetBuilder.ManifestInspector.deps.json'
    'BinaryAssetBuilder.ManifestInspector.runtimeconfig.json'
    'BinaryAssetBuilder.Core.dll'
    'BinaryAssetBuilder.Utility.dll'
    'BinaryAssetBuilder.XmlCompiler.dll'
    'BinaryAssetBuilder.W3XCompiler.dll'
    'SageBinaryData.dll'
    'texconv.exe'
    'DirectXTex-LICENSE.txt'
)
$inputs = @(foreach ($name in $names) {
    [pscustomobject]@{ Source = Join-Path $compiler $name; Relative = "tools/compiler/$name" }
})
$inputs += @(
    [pscustomobject]@{ Source = $ProjectLicense; Relative = 'LICENSE' }
    [pscustomobject]@{ Source = $ValidationDocument; Relative = 'docs/UPRISING_SDK_LICENSING_AND_TECHNICAL_VALIDATION.md' }
    # Reborn: distribute only the catalog preparation tool and instructions, never its locally generated retail inputs.
    [pscustomobject]@{ Source = Join-Path $PSScriptRoot 'Prepare-Ra3Ep1RetailCatalogs.ps1'; Relative = 'scripts/Prepare-Ra3Ep1RetailCatalogs.ps1' }
    [pscustomobject]@{ Source = Join-Path $PSScriptRoot '../docs/RA3EP1_LOCAL_RETAIL_CATALOG.md'; Relative = 'docs/RA3EP1_LOCAL_RETAIL_CATALOG.md' }
    [pscustomobject]@{ Source = Join-Path $PSScriptRoot 'Convert-Ra3Ep1ExternalAudio.ps1'; Relative = 'scripts/Convert-Ra3Ep1ExternalAudio.ps1' }
    [pscustomobject]@{ Source = Join-Path $DotNetNoticeDirectory 'LICENSE.txt'; Relative = 'notices/dotnet/LICENSE.txt' }
    [pscustomobject]@{ Source = Join-Path $DotNetNoticeDirectory 'ThirdPartyNotices.txt'; Relative = 'notices/dotnet/ThirdPartyNotices.txt' }
)
# Reborn: fail closed on unexpected managed dependencies instead of issuing an incomplete notice inventory.
$deps = Get-Content -LiteralPath (Join-Path $compiler 'BinaryAssetBuilder.ManifestInspector.deps.json') -Raw | ConvertFrom-Json
$managed = @($deps.libraries.PSObject.Properties)
$known = @($names | Where-Object { $_.EndsWith('.dll') } | ForEach-Object { [IO.Path]::GetFileNameWithoutExtension($_) })
if ($managed.Count -ne $known.Count -or @($managed | Where-Object { $_.Value.type -cne 'project' -or (($_.Name -split '/')[0] -cnotin $known) }).Count) {
    throw 'Unclassified managed compiler dependency. Review the release inventory and notices.'
}
$hostPack = [IO.Path]::GetFullPath($DotNetAppHostPackDirectory)
$hostVersion = @(Get-Content -LiteralPath (Join-Path $hostPack 'Microsoft.NETCore.App.versions.txt'))[-1].Trim()
if ($hostVersion -notmatch '^8\.0\.\d+$' -or !(Test-Path (Join-Path $hostPack 'runtimes/win-x86/native/apphost.exe') -PathType Leaf)) {
    throw 'Supply the exact compiler Microsoft.NETCore.App.Host.win-x86 NuGet package directory.'
}
$hostCode = Get-HostCodeHash (Join-Path $hostPack 'runtimes/win-x86/native/apphost.exe')
$compiledHost = Get-HostCodeHash (Join-Path $compiler 'BinaryAssetBuilder.ManifestInspector.exe')
if ($hostCode.CodeSha256 -cne $compiledHost.CodeSha256 -or $hostCode.CodeView -cne $compiledHost.CodeView) {
    throw 'The compiled EXE does not use the supplied x86 apphost template; choose the actual host pack used by the build.'
}
$inputs += @(
    [pscustomobject]@{ Source = Join-Path $hostPack 'LICENSE.TXT'; Relative = 'notices/dotnet-apphost/LICENSE.txt' }
    [pscustomobject]@{ Source = Join-Path $hostPack 'THIRD-PARTY-NOTICES.TXT'; Relative = 'notices/dotnet-apphost/ThirdPartyNotices.txt' }
    [pscustomobject]@{ Source = Join-Path $hostPack 'Microsoft.NETCore.App.versions.txt'; Relative = 'notices/dotnet-apphost/versions.txt' }
    [pscustomobject]@{ Source = Join-Path $PSScriptRoot '../docs/COMPILER_DISTRIBUTION_NOTICES.md'; Relative = 'THIRD_PARTY_NOTICES.md' }
    [pscustomobject]@{ Source = Join-Path $PSScriptRoot '../docs/AUDIOFILE_AUTHORING.md'; Relative = 'docs/AUDIOFILE_AUTHORING.md' }
)
# Reborn: a release includes the match-checked encoder and source together; the private build directory is never copied.
$bundleRoot = [IO.Path]::GetFullPath($SndConvertBundleDirectory)
$bundleReceipt = Join-Path $bundleRoot 'bundle.json'
$bundle = Get-Content -LiteralPath $bundleReceipt -Raw | ConvertFrom-Json
$bundleFiles = @('sndconvert.exe','sndconvert-source.zip','LICENSE','lamelicense.txt','generalslicense.md','SNDConvert-NOTICE.md')
if ($bundle.Format -cne 'RebornSndConvertBundle1' -or $bundle.Platform -cne 'Win32' -or $bundle.Configuration -cne 'Release' -or
    $bundle.Revision -cne '49373be5e922e8d7ae0b2caa2c74fa6c64d6cf4c' -or @($bundle.Files).Count -ne $bundleFiles.Count) {
    throw 'Expected the pinned Win32 encoder and corresponding-source receipt.'
}
foreach ($leaf in $bundleFiles) {
    $item = @($bundle.Files | Where-Object Name -ceq $leaf)
    $inputPath = Join-Path $bundleRoot $leaf
    if ($item.Count -ne 1 -or (Get-FileHash -LiteralPath $inputPath).Hash -cne $item[0].Sha256) { throw "Encoder bundle input differs: $leaf" }
    $destination = if ($leaf -ceq 'sndconvert.exe') { 'tools/audio/sndconvert.exe' } else { "notices/sndconvert/$leaf" }
    $inputs += [pscustomobject]@{ Source = $inputPath; Relative = $destination }
}
$inputs += [pscustomobject]@{ Source = $bundleReceipt; Relative = 'notices/sndconvert/bundle.json' }
foreach ($entry in $inputs) {
    $entry.Source = [IO.Path]::GetFullPath($entry.Source)
    Assert-PhysicalPath $entry.Source
    $item = Get-Item -LiteralPath $entry.Source
    if ($item.PSIsContainer -or $item.Length -eq 0) { throw "Missing or empty candidate input: $($entry.Relative)" }
    $entry | Add-Member -NotePropertyName Sha256 -NotePropertyValue (Get-FileHash -LiteralPath $entry.Source -Algorithm SHA256).Hash
}

$null = New-Item -ItemType Directory -Path $output
foreach ($entry in $inputs) {
    $dest = Join-Path $output $entry.Relative
    $null = New-Item -ItemType Directory -Force -Path (Split-Path -Parent $dest)
    Copy-Item -LiteralPath $entry.Source -Destination $dest
    if ((Get-FileHash -LiteralPath $dest -Algorithm SHA256).Hash -cne $entry.Sha256) { throw "Candidate input changed: $($entry.Relative)" }
}

@'
# Uprising Mod Builder - Private Compiler-Only Candidate

This is a private packaging candidate, not a public release or a complete SDK.
It includes the standalone sndconvert executable and its matching source and
notices. It has no EA Studio, official XML or schemas, retail catalogs, game
assets, installed-game files, or legacy audio.dll. It does not modify a game.

The x86 compiler requires the separately installed x86 .NET 8 runtime. A build
that needs Uprising content also requires a separately supplied SDK environment
with the matching support files and catalogs. Do not overwrite a development
SDK with this private archive. Keep tools/audio beside tools/compiler for
automatic WAV encoding. Ready-made .easnd files do not use an encoder.

See THIRD_PARTY_NOTICES.md and notices/ for attribution, required runtime
downloads, license texts and the encoder source archive.
EA has not endorsed and does not support this product.
'@ | Set-Content -LiteralPath (Join-Path $output 'README.md') -Encoding utf8

$manifest = [ordered]@{
    Format = 'RebornCompilerOnlyCandidate2'
    PublicRedistributionReviewed = $false
    DotNetAppHostPackage = "Microsoft.NETCore.App.Host.win-x86/$hostVersion"
    AppHostNativeCodeSha256 = $hostCode.CodeSha256
    LegacyAudioDllIncluded = $false
    StandaloneEncoderIncluded = $true
    EncoderSourceRevision = $bundle.Revision
    ExternalRequirements = @('x86 .NET 8 runtime', 'Visual C++ v14 x86 for sndconvert and x64 for texconv', 'PowerShell 7 for SDK scripts', 'Separately supplied Uprising SDK support files and catalogs, as needed')
    Files = @($inputs | ForEach-Object { [ordered]@{ Path = $_.Relative; Sha256 = $_.Sha256 } })
}
$manifest.Files += [ordered]@{ Path = 'README.md'; Sha256 = (Get-FileHash -LiteralPath (Join-Path $output 'README.md')).Hash }
$manifest | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $output 'candidate-manifest.json') -Encoding utf8

# Reborn: verify exact archive membership and entry bytes independently of the staging copy.
[IO.Compression.ZipFile]::CreateFromDirectory($output, $archive)
$zip = [IO.Compression.ZipFile]::OpenRead($archive)
try {
    $expected = @{}
    foreach ($entry in $manifest.Files) { $expected[$entry.Path] = $entry.Sha256 }
    $expected['candidate-manifest.json'] = (Get-FileHash -LiteralPath (Join-Path $output 'candidate-manifest.json')).Hash
    foreach ($entry in $zip.Entries) {
        $key = $entry.FullName.Replace('\','/')
        if (-not $expected.ContainsKey($key)) { throw "Unexpected archive entry: $key" }
        $stream = $entry.Open()
        try { $hash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($stream)) }
        finally { $stream.Dispose() }
        if ($hash -cne $expected[$key]) { throw "Archive checksum differs: $key" }
        $expected.Remove($key)
    }
    if ($expected.Count) { throw 'Archive entries missing.' }
}
finally { $zip.Dispose() }
Get-FileHash -LiteralPath $archive -Algorithm SHA256
