#ifndef PayloadDir
  #error PayloadDir is required
#endif
#ifndef BuildStudioVersion
  #define BuildStudioVersion "1.11"
#endif

[Setup]
; Reborn: per-user SDK, outside the game, following the Omega Inno Setup layout.
AppId=Reborn.UprisingModBuildStudio
AppName=Uprising Mod BuildStudio
AppVersion={#BuildStudioVersion}
AppPublisher=Reborn
DefaultDirName=C:\Uprising MOD SDK
DefaultGroupName=Uprising Mod BuildStudio
AppendDefaultDirName=no
UsePreviousAppDir=no
UsePreviousGroup=no
DisableDirPage=no
DisableProgramGroupPage=yes
AllowNoIcons=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
MinVersion=10.0.19045
WizardStyle=modern
Compression=lzma2/fast
SolidCompression=yes
OutputBaseFilename=UprisingModBuildStudio-Setup-{#BuildStudioVersion}
UninstallDisplayIcon={app}\EALAModStudio.exe
CloseApplications=no
RestartApplications=no
SetupLogging=yes

[Files]
; Reborn: the build supplies a newly assembled and audited payload, never the developer SDK directory.
Source: "{#PayloadDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
; Reborn: authoring data stays beside the EXE and is copied to its Alpha paths. Editable SampleMod survives uninstall.
Source: "{src}\SDK-Data\SageXML\*"; DestDir: "{app}\SageXML"; Flags: external ignoreversion recursesubdirs createallsubdirs
Source: "{src}\SDK-Data\Schemas\*"; DestDir: "{app}\Schemas"; Flags: external ignoreversion recursesubdirs createallsubdirs
Source: "{src}\SDK-Data\Art\*"; DestDir: "{app}\Art"; Flags: external ignoreversion recursesubdirs createallsubdirs
Source: "{src}\SDK-Data\Audio\*"; DestDir: "{app}\Audio"; Flags: external ignoreversion recursesubdirs createallsubdirs
; Reborn: skip generated maps even if the companion folder has stale build output.
Source: "{src}\SDK-Data\mods\SampleMod\*"; DestDir: "{app}\mods\SampleMod"; Excludes: "\Misc\Data\Maps,\Misc\Data\Maps\*"; Flags: external ignoreversion recursesubdirs createallsubdirs uninsneveruninstall
Source: "{src}\SDK-Data\tools\resources\*"; DestDir: "{app}\tools\resources"; Flags: external ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Uprising Mod BuildStudio"; Filename: "{app}\EALAModStudio.exe"; WorkingDir: "{app}"

[UninstallDelete]
; Reborn: the payload uninstaller owns Studio and SageXML. Preserve locally installed catalogs and mod work.
Type: files; Name: "{app}\uprising-alpha.paths"
Type: files; Name: "{app}\local-setup.json"

[Code]
var
  Inputs: TInputDirWizardPage;
  CatalogPrepared: Boolean;

// Reborn: check each physical path component before files may be installed there.
function WindowsAttributes(Name: String): Cardinal;
  external 'GetFileAttributesW@kernel32.dll stdcall';

//-------------------------------------------------------------------------------------------------
// Reborn: reject UNC, relative, redirected, and ambiguous roots before installation begins.
//-------------------------------------------------------------------------------------------------
function PhysicalRoot(Value: String): String;
var Part, Parent: String; Attr: Cardinal;
begin
  Result := '';
  Value := Trim(Value);
  if (Length(Value) < 4) or (Copy(Value, 2, 2) <> ':\') or
     (Pos('"', Value) > 0) or (Pos('/', Value) > 0) then Exit;
  Value := RemoveBackslashUnlessRoot(ExpandFileName(Value));
  if Length(Value) < 4 then Exit;
  Part := Value;
  while Part <> '' do begin
    Attr := WindowsAttributes(Part);
    if (Attr <> $FFFFFFFF) and (((Attr and $400) <> 0) or ((Attr and $10) = 0)) then Exit;
    Parent := ExtractFileDir(Part);
    if Parent = Part then Break;
    Part := Parent;
  end;
  Result := Value;
end;

// Reborn: the SDK must not be a game/source subdirectory or their parent.
function Overlap(A, B: String): Boolean;
begin
  A := UpperCase(AddBackslash(A));
  B := UpperCase(AddBackslash(B));
  Result := (Pos(A, B) = 1) or (Pos(B, A) = 1);
end;

// Reborn: first release installs into an empty directory and never replaces a user's working SDK.
function EmptyDestination(Path: String): Boolean;
var Entry: TFindRec;
begin
  Result := True;
  if FindFirst(AddBackslash(Path) + '*', Entry) then begin
    try
      repeat
        if (Entry.Name <> '.') and (Entry.Name <> '..') then begin
          Result := False;
          Exit;
        end;
      until not FindNext(Entry);
    finally
      FindClose(Entry);
    end;
  end;
end;

// Reborn: archive names accept only the same alphabet as the local catalog tool.
function ValidLanguage(Value: String): Boolean;
var I: Integer;
begin
  Result := False;
  if (Length(Value) < 2) or (Length(Value) > 32) then Exit;
  for I := 1 to Length(Value) do
    if Pos(Copy(Value, I, 1), 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-') = 0 then Exit;
  Result := True;
end;

//-------------------------------------------------------------------------------------------------
// Reborn: detect an installed text/audio pair without adding a language page to Setup.
//-------------------------------------------------------------------------------------------------
function DetectArchiveLanguage(Game: String): String;
var Entry: TFindRec; DataDir, Manual, Name, Best, SKU, Preferred: String; Matches: Integer;
begin
  Result := '';
  DataDir := AddBackslash(Game) + 'Data\';
  Manual := Trim(ExpandConstant('{param:ARCHIVELANGUAGE|}'));
  if Manual <> '' then begin
    if ValidLanguage(Manual) and FileExists(DataDir + Manual + '.big') and
       FileExists(DataDir + Manual + 'Audio.big') then Result := Manual;
    Exit;
  end;
  Best := '';
  Preferred := '';
  Matches := 0;
  if FindFirst(DataDir + '*Audio.big', Entry) then begin
    try
      repeat
        if (Entry.Attributes and $10) = 0 then begin
          Name := Copy(Entry.Name, 1, Length(Entry.Name) - Length('Audio.big'));
          if ValidLanguage(Name) and FileExists(DataDir + Name + '.big') then begin
            if (Best = '') or (CompareText(Name, Best) < 0) then Best := Name;
            SKU := AddBackslash(Game) + 'RA3EP1_' + Name + '_1.1.SkuDef';
            if FileExists(SKU) then begin
              Matches := Matches + 1;
              Preferred := Name;
            end;
          end;
        end;
      until not FindNext(Entry);
    finally
      FindClose(Entry);
    end;
  end;
  if Matches = 1 then Result := Preferred
  else if FileExists(DataDir + 'English.big') and FileExists(DataDir + 'EnglishAudio.big') then Result := 'English'
  else Result := Best;
end;

//-------------------------------------------------------------------------------------------------
// Reborn: validate the one required external dependency before writing SDK files.
//-------------------------------------------------------------------------------------------------
function InputError(): String;
var G: String;
begin
  G := PhysicalRoot(Inputs.Values[0]);
  Result := 'Select the installed Uprising 1.1 game directory.';
  if G = '' then Exit;
  Result := 'The selected Uprising directory does not contain Data\ra3ep1_1.1.game and the retail BIG archives.';
  if not FileExists(G + '\Data\ra3ep1_1.1.game') or not FileExists(G + '\Data\StaticStream.big') or
     not FileExists(G + '\Data\GlobalStream.big') or not FileExists(G + '\Data\WBData.big') or
     not FileExists(G + '\Data\Terrain.big') or not FileExists(G + '\Data\MapsCampaign.big') then Exit;
  Result := 'The selected Uprising installation has no matching language and audio archives for Setup.';
  if DetectArchiveLanguage(G) = '' then Exit;
  Result := '';
end;

//-------------------------------------------------------------------------------------------------
// Reborn: offer a detection hint, but let the user choose any validated local inputs.
//-------------------------------------------------------------------------------------------------
procedure InitializeWizard;
var SteamPath, Candidate: String;
begin
  Candidate := '';
  if RegQueryStringValue(HKCU, 'Software\Valve\Steam', 'SteamPath', SteamPath) then begin
    StringChangeEx(SteamPath, '/', '\', True);
    SteamPath := AddBackslash(SteamPath) + 'steamapps\common\Command and Conquer Red Alert 3 Uprising';
    if FileExists(SteamPath + '\Data\ra3ep1_1.1.game') then Candidate := SteamPath;
  end;
  Inputs := CreateInputDirPage(wpSelectDir, 'Uprising installation', 'Choose the installed game directory.',
    'Setup will read the installed game for its SDK catalogs. Authoring data is copied from SDK-Data beside Setup.', False, '');
  Inputs.Add('Installed Uprising 1.1:');
  Inputs.Values[0] := ExpandConstant('{param:UPRISINGDIR|}');
  if Inputs.Values[0] = '' then Inputs.Values[0] := Candidate;
end;

// Reborn: show early and actionable validation at the relevant step of the interactive wizard.
function NextButtonClick(CurPageID: Integer): Boolean;
var Problem: String;
begin
  Problem := '';
  // Reborn: record the final default or user-selected destination before validating local inputs.
  if CurPageID = wpSelectDir then Log('Reborn: selected SDK directory: ' + WizardDirValue);
  if CurPageID = Inputs.ID then Problem := InputError();
  Result := Problem = '';
  if not Result and not WizardSilent then MsgBox(Problem, mbError, MB_OK);
end;

//-------------------------------------------------------------------------------------------------
// Reborn: validate the destination and input relationships before Setup writes a single payload file.
//-------------------------------------------------------------------------------------------------
function PrepareToInstall(var NeedsRestart: Boolean): String;
var Target: String;
begin
  Result := InputError();
  if Result <> '' then Exit;
  Log('Reborn: selected archive language: ' + DetectArchiveLanguage(PhysicalRoot(Inputs.Values[0])));
  Target := PhysicalRoot(WizardDirValue);
  if (Target = '') or (Length(Target) > 130) then begin
    Result := 'Choose a short, local, non-redirected SDK directory.';
    Exit;
  end;
  if Overlap(Target, PhysicalRoot(Inputs.Values[0])) then begin
    Result := 'The destination must be separate from the game installation.';
    Exit;
  end;
  // Reborn: an EXE by itself is incomplete. Check its release data before any installation writes.
  if (PhysicalRoot(ExpandConstant('{src}\SDK-Data')) = '') or
     not FileExists(ExpandConstant('{src}\SDK-Data\mods\SampleMod\Data\Static_Mod.xml')) or
     not FileExists(ExpandConstant('{src}\SDK-Data\SageXML\Soviet\Units\SovietAntiInfantryInfantry.xml')) or
     not FileExists(ExpandConstant('{src}\SDK-Data\Schemas\CnC3Types.xsd')) or
     not FileExists(ExpandConstant('{src}\SDK-Data\Audio\AudioAssets.xml')) or
     not DirExists(ExpandConstant('{src}\SDK-Data\Art')) or
     not FileExists(ExpandConstant('{src}\SDK-Data\tools\resources\schemas\ra3ep1\xsd\CnC3Types.xsd')) or
     not FileExists(ExpandConstant('{src}\SDK-Data\tools\resources\tests\fixtures\live-alpha\ConscriptBuildTime1\data\mod.xml')) then begin
    Result := 'The SDK-Data folder is missing or incomplete. Keep the release data folder next to Setup.';
    Exit;
  end;
  if Overlap(Target, PhysicalRoot(ExpandConstant('{src}\SDK-Data'))) then begin
    Result := 'The installation target must be separate from SDK-Data.';
    Exit;
  end;
  if not EmptyDestination(Target) then Result := 'Choose an empty SDK destination. Setup will not replace an existing SDK or mod.';
end;

//-------------------------------------------------------------------------------------------------
// Reborn: wait for catalog preparation and fail Setup if the local SDK cannot be configured.
//-------------------------------------------------------------------------------------------------
procedure CurStepChanged(CurStep: TSetupStep);
var Target, Command, LogFile: String; ExitCode: Integer;
begin
  if CurStep <> ssPostInstall then Exit;
  Target := ExpandConstant('{app}');
  WizardForm.StatusLabel.Caption := 'Preparing local Uprising catalogs. This may take a few minutes...';
  LogFile := ExpandConstant('{log}');
  if LogFile = '' then LogFile := Target + '\Setup.log';
  Command := '-NoProfile -NonInteractive -ExecutionPolicy Bypass -File ' + AddQuotes(Target + '\scripts\Complete-UprisingSdkInstall.ps1') +
    ' -SdkDirectory ' + AddQuotes(Target) + ' -GameDirectory ' + AddQuotes(PhysicalRoot(Inputs.Values[0])) +
    ' -Language ' + AddQuotes(DetectArchiveLanguage(PhysicalRoot(Inputs.Values[0]))) + ' -SetupLog ' + AddQuotes(LogFile + '.catalog.log');
  if not Exec(Target + '\runtime\powershell\pwsh.exe', Command, Target, SW_HIDE, ewWaitUntilTerminated, ExitCode) then
    RaiseException('Could not start catalog preparation. Verify the SDK runtime and destination.');
  if ExitCode <> 0 then
    RaiseException('Local SDK preparation failed. Details are in ' + LogFile + '.catalog.log');
  CatalogPrepared := FileExists(Target + '\uprising-alpha.paths') and FileExists(Target + '\local-setup.json');
  if not CatalogPrepared then RaiseException('Catalog preparation returned without creating the local SDK configuration.');
  Log('Reborn: local catalog and Uprising SDK configuration completed.');
end;

// Reborn: a post-install error must not appear as exit code zero to unattended callers.
function GetCustomSetupExitCode: Integer;
begin
  if CatalogPrepared then Result := 0 else Result := 20;
end;
