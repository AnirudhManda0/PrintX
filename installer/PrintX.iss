; ============================================================
; PrintX Installer Script — Inno Setup 6
; ============================================================
; Phase 7.4 + 7.5 — Full installer with .NET 4.8 prerequisite
; ============================================================

#define MyAppName "PrintX"
#define MyAppVersion "2.0.0"
#define MyAppPublisher "PrintX"
#define MyAppExeName "PrintXAdmin.exe"

[Setup]
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL=
AppSupportURL=
AppUpdatesURL=
DefaultDirName={commonpf32}\PrintX
DefaultGroupName=PrintX
AllowNoIcons=no
OutputDir=D:\PrintX\release
OutputBaseFilename=PrintX-Setup-2.0.0
SetupIconFile=D:\PrintX\Wlogo.ico
Compression=lzma2/ultra64
SolidCompression=yes
PrivilegesRequired=admin
MinVersion=6.1sp1
UninstallDisplayIcon={app}\Wlogo.ico
UninstallDisplayName=PrintX - Print and Service Manager
VersionInfoVersion=2.0.0.0
VersionInfoCompany=PrintX
VersionInfoDescription=PrintX Installer
VersionInfoProductName=PrintX
VersionInfoProductVersion=2.0.0

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
; Application binaries
Source: "D:\PrintX\release\app\PrintXService.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "D:\PrintX\release\app\PrintXAdmin.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "D:\PrintX\release\app\PrintXCore.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "D:\PrintX\release\app\System.Data.SQLite.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "D:\PrintX\release\app\e_sqlite3.dll"; DestDir: "{app}"; Flags: ignoreversion

; Application icon
Source: "D:\PrintX\Wlogo.ico"; DestDir: "{app}"; Flags: ignoreversion

; Windows 7 prerequisite reference
Source: "D:\PrintX\installer\WINDOWS7-PREREQS.txt"; DestDir: "{app}"; Flags: ignoreversion

; .NET Framework 4.8 offline installer (bundled for offline install)
Source: "D:\PrintX\prerequisites\NDP48-x86-x64-AllOS-ENU.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall; Check: not IsDotNet48Installed

[Dirs]
Name: "{app}\data"
Name: "{app}\logs"

[Icons]
; Start Menu shortcuts
Name: "{group}\PrintX Admin"; Filename: "{app}\PrintXAdmin.exe"; IconFilename: "{app}\Wlogo.ico"
Name: "{group}\Uninstall PrintX"; Filename: "{uninstallexe}"

; Desktop shortcut
Name: "{commondesktop}\PrintX Admin"; Filename: "{app}\PrintXAdmin.exe"; IconFilename: "{app}\Wlogo.ico"

[Run]
; Step 1 — Register PrintXService as a Windows Service
Filename: "{sys}\sc.exe"; Parameters: "create PrintXService binPath= ""{app}\PrintXService.exe"" start= auto DisplayName= ""PrintX Service"""; Flags: runhidden waituntilterminated; StatusMsg: "Registering PrintX Service..."

; Step 2 — Set service description
Filename: "{sys}\sc.exe"; Parameters: "description PrintXService ""PrintX background print monitoring and billing service"""; Flags: runhidden waituntilterminated; StatusMsg: "Configuring PrintX Service..."

; Step 3 — Start the service
Filename: "{sys}\sc.exe"; Parameters: "start PrintXService"; Flags: runhidden waituntilterminated; StatusMsg: "Starting PrintX Service..."

; Step 4 — Optionally launch PrintXAdmin after install
Filename: "{app}\PrintXAdmin.exe"; Description: "Launch PrintX Admin now"; Flags: nowait postinstall skipifsilent

[UninstallRun]
; Step 1 — Stop the service before removing files
Filename: "{sys}\sc.exe"; Parameters: "stop PrintXService"; Flags: runhidden waituntilterminated; RunOnceId: "StopPrintXService"

; Step 2 — Delete the service registration
Filename: "{sys}\sc.exe"; Parameters: "delete PrintXService"; Flags: runhidden waituntilterminated; RunOnceId: "DeletePrintXService"

[Code]
var
  ResultCode: Integer;

// -------------------------------------------------------
// .NET Framework 4.8 detection
// -------------------------------------------------------
function IsDotNet48Installed(): Boolean;
var
  Version: Cardinal;
begin
  Result := False;
  if RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Version) then
  begin
    // 528040 = .NET 4.8 on Windows 10 May 2019 Update and later
    // 528049 = .NET 4.8 on all other OS versions
    // Using 528040 as minimum covers both cases
    Result := Version >= 528040;
  end;
end;

// -------------------------------------------------------
// Install .NET Framework 4.8 if missing
// -------------------------------------------------------
procedure InstallDotNet48();
var
  InstallResult: Integer;
begin
  MsgBox(
    '.NET Framework 4.8 is required and will now be installed.' + #13#10 +
    'This may take several minutes. Please do not close this window.',
    mbInformation, MB_OK);

  if not Exec(
       ExpandConstant('{tmp}\NDP48-x86-x64-AllOS-ENU.exe'),
       '/q /norestart',
       '',
       SW_SHOW,
       ewWaitUntilTerminated,
       InstallResult) then
  begin
    MsgBox(
      '.NET Framework 4.8 installation failed.' + #13#10 + #13#10 +
      'If you are running Windows 7, you may need to install ' +
      'Windows Updates before .NET Framework 4.8 can be installed.' + #13#10 + #13#10 +
      'Required updates in order:' + #13#10 +
      '  1. KB3020369' + #13#10 +
      '  2. KB3125574' + #13#10 +
      '  3. KB4474419' + #13#10 +
      '  4. KB4490628' + #13#10 + #13#10 +
      'After installing these updates and restarting, run this installer again.',
      mbError, MB_OK);
    Abort();
  end;

  if InstallResult <> 0 then
  begin
    MsgBox(
      '.NET Framework 4.8 installation returned error code: ' + IntToStr(InstallResult) + '.' + #13#10 + #13#10 +
      'If you are running Windows 7, you may need to install ' +
      'Windows Updates before .NET Framework 4.8 can be installed.' + #13#10 + #13#10 +
      'Required updates in order:' + #13#10 +
      '  1. KB3020369' + #13#10 +
      '  2. KB3125574' + #13#10 +
      '  3. KB4474419' + #13#10 +
      '  4. KB4490628' + #13#10 + #13#10 +
      'After installing these updates and restarting, run this installer again.',
      mbError, MB_OK);
    Abort();
  end;
end;

// -------------------------------------------------------
// Check .NET at startup and install if missing
// -------------------------------------------------------
function InitializeSetup(): Boolean;
begin
  Result := True;
  if not IsDotNet48Installed() then
    InstallDotNet48();
end;

// -------------------------------------------------------
// Stop and delete any existing PrintXService before install
// (handles reinstall / upgrade cleanly)
// -------------------------------------------------------
procedure StopAndDeleteExistingService();
begin
  Exec(ExpandConstant('{sys}\sc.exe'),
       'stop PrintXService', '', SW_HIDE,
       ewWaitUntilTerminated, ResultCode);
  Sleep(2000);
  Exec(ExpandConstant('{sys}\sc.exe'),
       'delete PrintXService', '', SW_HIDE,
       ewWaitUntilTerminated, ResultCode);
  Sleep(1000);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssInstall then
    StopAndDeleteExistingService();
end;

// -------------------------------------------------------
// Uninstall: preserve data\ and logs\ folders
// -------------------------------------------------------
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usPostUninstall then
  begin
    MsgBox(
      'PrintX has been uninstalled.' + #13#10 +
      'Your data files have been kept at:' + #13#10 +
      ExpandConstant('{app}\data\') + #13#10 +
      'You may delete this folder manually if you no longer need the data.',
      mbInformation, MB_OK);
  end;
end;
