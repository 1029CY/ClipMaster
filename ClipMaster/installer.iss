[Setup]
AppName=ClipMaster
AppVersion=1.0.2
AppPublisher=ClipMaster
DefaultDirName={pf}\ClipMaster
DefaultGroupName=ClipMaster
AllowNoIcons=yes
OutputDir=.\Output
OutputBaseFilename=ClipMaster-Setup
Compression=lzma
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64
DisableProgramGroupPage=no

[Files]
Source: "bin\Release\net48\ClipMaster.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net48\ClipMaster.exe.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net48\x64\SQLite.Interop.dll"; DestDir: "{app}\x64"; Flags: ignoreversion
Source: "bin\Release\net48\x86\SQLite.Interop.dll"; DestDir: "{app}\x86"; Flags: ignoreversion

[Icons]
Name: "{group}\ClipMaster"; Filename: "{app}\ClipMaster.exe"
Name: "{commondesktop}\ClipMaster"; Filename: "{app}\ClipMaster.exe"; Tasks: desktopicon
Name: "{group}\Uninstall ClipMaster"; Filename: "{uninstallexe}"

[Tasks]
Name: "desktopicon"; Description: "Create desktop shortcut"; GroupDescription: "Additional icons:"
Name: "startup"; Description: "Start ClipMaster with Windows"; GroupDescription: "Startup:"

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "ClipMaster"; ValueData: "{app}\ClipMaster.exe"; Flags: uninsdeletevalue; Tasks: startup
