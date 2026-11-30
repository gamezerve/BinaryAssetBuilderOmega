# Reborn: shared readable Studio reporting; raw compiler output is retained separately, never discarded.
$script:BuildLogLines=[Collections.Generic.List[string]]::new()
# Reborn: each build owns its displayed source selections; all repeated checks remain in the raw detail log.
$script:BuildSourceSelections=[Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
# Reborn: validation and compilation can report the same missing ART include; retain one displayed warning per exact source location.
$script:BuildMissingArtWarnings=[Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
$script:BuildClock=[Diagnostics.Stopwatch]::StartNew()
$script:PhaseClock=$null
$script:PhaseLabel='Initializing'
# Reborn: failures before the first numbered phase belong to build setup.
$script:PhaseErrorCode='BUILDSETUP'
#-------------------------------------------------------------------------------------------------
<# Reborn: capture exactly the human-readable lines displayed by Studio for the saved build log. #>
#-------------------------------------------------------------------------------------------------
function Write-SdkBuildLine([string]$Message){if($env:REBORN_SILENT_MODE-eq "1" -and $Message -match "^\s*(?:\[[^\]]+\]\s*)?Warning:"){return};$script:BuildLogLines.Add($Message);Write-Output $Message}
#-------------------------------------------------------------------------------------------------
<# Reborn: associate the build phase with a stable diagnostic code independent of the display text. #>
#-------------------------------------------------------------------------------------------------
function Start-SdkBuildPhase([int]$Number,[string]$Label,[string]$ErrorCode){$script:PhaseLabel="Step ${Number}: $Label";$script:PhaseErrorCode=$ErrorCode;$script:PhaseClock=[Diagnostics.Stopwatch]::StartNew();Write-SdkBuildLine $script:PhaseLabel}
#-------------------------------------------------------------------------------------------------
<# Reborn: append the local completion clock to each phase duration without labelling skipped or failed work as successful. #>
#-------------------------------------------------------------------------------------------------
function Stop-SdkBuildPhase([string]$Note){if($Note){Write-SdkBuildLine $Note};if($script:PhaseClock){$script:PhaseClock.Stop();Write-SdkBuildLine ('Step time taken: '+$script:PhaseClock.Elapsed.ToString('c')+' ['+[DateTime]::Now.ToString('HH:mm:ss',[Globalization.CultureInfo]::InvariantCulture)+']');$script:PhaseClock=$null}}
#-------------------------------------------------------------------------------------------------
<# Reborn: preserve raw lines on disk and show diagnostics/progress without JSON receipts or stack-trace noise. #>
#-------------------------------------------------------------------------------------------------
function Write-SdkCompilerLine([string]$Line,[string]$DetailPath){
    $trim=$Line.Trim()
    # Reborn: "Reborn:" is this toolchain's internal source tag, not the selected mod's name; the raw detail log keeps it, the display drops it.
    if($trim -cmatch '^Reborn:\s*(.+)$'){$rest=$Matches[1];$trim=[string][char]::ToUpperInvariant($rest[0])+$rest.Substring(1)}
    $trim=$trim -creplace '^((?:ERROR|Error|Warning|Critical):\s*)Reborn:\s*','$1'
    # Reborn: suppress warning lines in both displayed and saved compiler logs.
    if($env:REBORN_SILENT_MODE-eq "1" -and $trim -match "^(?:\[[^\]]+\]\s*)?Warning:"){return}
    [IO.File]::AppendAllText($DetailPath,$Line+[Environment]::NewLine)
    # Reborn: suppress only identical source-selection progress, across audit/preparation passes and shared includes.
    if($trim -cmatch '^Source path \[' -and -not $script:BuildSourceSelections.Add($trim)){return}
    # Reborn: raw logs keep every phase warning; identical missing-ART warnings appear once in Studio.
    if($trim -cmatch '^Warning: MISSINGART ' -and -not $script:BuildMissingArtWarnings.Add($trim)){return}
    if($trim -match '^(?:ERROR|Error|Warning|Critical):'){
        # Reborn: severity must remain at the beginning for EA Studio's Error Log classifier.
        Write-SdkBuildLine ($trim -creplace '^ERROR:','Error:')
    }elseif($trim -match '^\[\d\d:\d\d:\d\d'){
        # Reborn: retain an existing compiler clock instead of double-prefixing it with the wrapper clock.
        Write-SdkBuildLine $trim
    # Reborn: WorldBuilder extraction is a visible compilation phase, with one informational line per imported asset.
    }elseif($trim -match '^(?:Asset usage audit:|Native metadata ready:|Encoding AudioFile resources:|Resolving WorldBuilder assets:|WorldBuilder asset added:|WorldBuilder asset pending[ :])'){
        Write-SdkBuildLine ('['+$script:BuildClock.Elapsed.ToString('c')+'] '+$trim)
    }elseif($trim -match '^(.+?: PASS)\b'){
        # Reborn: keep qualification progress readable; coverage counters, internal paths and caveats remain intact in the raw log.
        Write-SdkBuildLine ('['+$script:BuildClock.Elapsed.ToString('c')+'] '+$Matches[1])
    # Reborn: strip the statistics transport tag while keeping four spaces after the timestamp.
    }elseif($trim.StartsWith('Statistics ',[StringComparison]::Ordinal)){
        Write-SdkBuildLine ('['+$script:BuildClock.Elapsed.ToString('c')+'] '+$trim.Substring('Statistics '.Length))
    # Reborn: W3X is an EA XML source too; its real per-asset compilation line belongs in Studio's readable log.
    }elseif($trim -cmatch '^Source path \[' -or $trim -cmatch '^Dependency audit:' -or $trim -match '^(?:Compiling |Resolving references:|Generating stream:|.* Stream complete$)' -or $trim -match "^Loading 'file://" -or $trim -match '^(?:Validation|Compilation) (?:started|completed): ' -or $trim -match '^[^\\/:\[\]]+\.(?:xml|w3x): Compiling [A-Za-z][A-Za-z0-9]*:\S+ \[[0-9a-f]{8}:[0-9a-f]{8}\]$'){
        Write-SdkBuildLine ('['+$script:BuildClock.Elapsed.ToString('c')+'] '+$trim)
    }
}
