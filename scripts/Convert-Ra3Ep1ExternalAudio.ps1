# Reborn: convert a WAV with a caller-supplied sndconvert and emit the compiler's supported .easnd input, without bundling a codec.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$EncoderPath,
    [Parameter(Mandatory)][string]$InputWav,
    [Parameter(Mandatory)][string]$OutputEaSnd,
    [ValidateSet('ram','stream')][string]$PlayLocation = 'ram',
    [ValidateRange(0,100)][int]$Quality = 75
)
$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSVersion.Major -lt 7) { throw 'PowerShell 7 is required.' }

$encoder = (Get-Item -LiteralPath $EncoderPath).FullName
$inputFile = (Get-Item -LiteralPath $InputWav).FullName
$output = [IO.Path]::GetFullPath($OutputEaSnd)
if ([IO.Path]::GetExtension($inputFile) -ine '.wav' -or [IO.Path]::GetExtension($output) -ine '.easnd') {
    throw 'Use a .wav input and a .easnd output.'
}
if (Test-Path -LiteralPath $output) { throw 'Output already exists. Choose a fresh .easnd path.' }
$parent = Get-Item -LiteralPath (Split-Path -Parent $output)
if (-not $parent.PSIsContainer) { throw 'The output directory must exist.' }
for ($item = $parent; $null -ne $item; $item = $item.Parent) {
    if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Redirected output directory refused.' }
}
$job = Join-Path $parent.FullName ('.reborn-snd-' + [guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path $job
$prefix = Join-Path $job 'encode'
$temporary = Join-Path $job 'validated.easnd'
try {
    # Reborn: this is the verified exact flag from the tool source, not the spelling in its forum post.
    & $encoder -in $inputFile -out $prefix -sndplayer -ealayer3pcm_int -playloc $PlayLocation -vbr $Quality
    if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath "$prefix.snr" -PathType Leaf)) {
        throw 'sndconvert did not produce an SNR. Check the input WAV and whether the executable supports -ealayer3pcm_int.'
    }

    $snr = [IO.File]::OpenRead("$prefix.snr")
    try {
        # Reborn: check the native SND header before accepting exit status or payload.
        $header = [byte[]]::new(8)
        $snr.ReadExactly($header, 0, $header.Length)
        $channels = ($header[1] -shr 2) + 1
        $rate = ([int]$header[2] -shl 8) -bor $header[3]
        $samples = (([int]$header[4] -band 63) -shl 24) -bor ([int]$header[5] -shl 16) -bor ([int]$header[6] -shl 8) -bor $header[7]
        $mode = $header[4] -shr 6
        $streamed = $PlayLocation -eq 'stream'
        if ($header[0] -ne 6 -or ($header[1] -band 3) -ne 0 -or $rate -lt 400 -or $samples -lt 1 -or
            $channels -notin @(1,2,4,6) -or $mode -ne [int]$streamed) {
            throw 'The native header does not describe supported EP1 v2 PCM audio with the requested play location.'
        }
        if ($streamed -and ($snr.Length -ne 8 -or -not (Test-Path -LiteralPath "$prefix.sns" -PathType Leaf))) {
            throw 'Streaming output must have an eight-byte SNR followed by a separate SNS.'
        }
        if (-not $streamed -and $snr.Length -lt 16) { throw 'RAM audio payload is missing.' }

        $dest = [IO.File]::Open($temporary, [IO.FileMode]::CreateNew)
        try {
            $snr.Position = 0
            $snr.CopyTo($dest)
            if ($streamed) {
                $sns = [IO.File]::OpenRead("$prefix.sns")
                try {
                    if ($sns.Length -lt 8) { throw 'Streaming audio payload is missing.' }
                    $sns.CopyTo($dest)
                }
                finally { $sns.Dispose() }
            }
        }
        finally { $dest.Dispose() }
    }
    finally { $snr.Dispose() }
    # Reborn: publish only the complete owned output, without overwriting a previous file.
    [IO.File]::Move($temporary, $output)
    [pscustomobject]@{ Path = $output; Codec = 'EALayer3 v2 PCM'; PlayLocation = $PlayLocation; SampleRate = $rate; Channels = $channels; Samples = $samples }
}
finally {
    # Reborn: clean only known converter outputs in this unique directory, without recursive deletion.
    foreach ($name in 'encode.snr','encode.sns','encodeH.snr','encodeS.sns','validated.easnd') {
        $leaf = Join-Path $job $name
        if (Test-Path -LiteralPath $leaf -PathType Leaf) { Remove-Item -LiteralPath $leaf -Force }
    }
    if (-not @(Get-ChildItem -LiteralPath $job -Force).Count) { [IO.Directory]::Delete($job, $false) }
}
