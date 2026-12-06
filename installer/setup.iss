; Instalador do Dota 2 Sync (Inno Setup 6).
; Rode o build.bat antes. O resultado sai em ..\dist
#define MyVersion "1.0.0"

[Setup]
AppId={{B7C6A2E4-6C0B-4B6E-9E0F-1B2B7D3C9A51}
AppName=Dota 2 Sync
AppVersion={#MyVersion}
AppPublisher=romulando
AppPublisherURL=https://github.com/romulando/dota2-sync
; O app grava backups ao lado do exe, entao instala numa pasta do usuario.
DefaultDirName={localappdata}\Programs\Dota2Sync
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\dist
OutputBaseFilename=Dota2Sync-Instalador
SetupIconFile=..\app.ico
UninstallDisplayIcon={app}\Dota2Sync.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "ptbr"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\bin\Configurar Dota 2.exe"; DestDir: "{app}"; DestName: "Dota2Sync.exe"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\Dota 2 Sync"; Filename: "{app}\Dota2Sync.exe"
Name: "{autodesktop}\Dota 2 Sync"; Filename: "{app}\Dota2Sync.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Dota2Sync.exe"; Description: "{cm:LaunchProgram,Dota 2 Sync}"; Flags: nowait postinstall skipifsilent
