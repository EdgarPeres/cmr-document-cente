#define MyAppName "CMR Document Center"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "CMR Informatica"
#define MyAppExeName "CMRDocumentCenter.exe"
#define PublishDir "..\dist\publish-win-x86-single"

[Setup]
AppId={{D1A6C72C-7C87-4B5D-8A3C-C8B3C2639D20}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\CMR Informatica\CMR Document Center
DefaultGroupName=CMR Informatica\CMR Document Center
DisableProgramGroupPage=yes
OutputDir=..\dist\installer
OutputBaseFilename=CMRDocumentCenter_Setup
SetupIconFile=..\GeradorPromissoria\Assets\CMR_ICON.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x86 x64compatible
PrivilegesRequired=admin
VersionInfoVersion={#MyAppVersion}
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription=Instalador do {#MyAppName}
VersionInfoProductName={#MyAppName}
VersionInfoProductVersion={#MyAppVersion}

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "Criar atalho na Area de Trabalho"; GroupDescription: "Atalhos:"; Flags: checkedonce

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Excludes: "*.pdb,cmr.ini"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#PublishDir}\cmr.ini"; DestDir: "{app}"; Flags: onlyifdoesntexist uninsneveruninstall

[InstallDelete]
Type: files; Name: "{app}\QuestPDF.dll"
Type: files; Name: "{app}\CMRDocumentCenter.dll"
Type: files; Name: "{app}\GeradorPromissoria.ClippIntegration.dll"
Type: files; Name: "{app}\FirebirdSql.Data.FirebirdClient.dll"
Type: files; Name: "{app}\*.deps.json"
Type: files; Name: "{app}\*.runtimeconfig.json"

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; IconFilename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; IconFilename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Abrir {#MyAppName}"; Flags: nowait postinstall skipifsilent
