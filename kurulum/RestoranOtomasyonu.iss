[Setup]
AppId={{7D0E4C52-3C5B-4B0A-9E57-6B1C2F7A9D31}
AppName=Restoran Otomasyonu
AppVersion=1.0.0
DefaultDirName={autopf}\Restoran Otomasyonu
DefaultGroupName=Restoran Otomasyonu
UninstallDisplayIcon={app}\RestoranOtomasyonu.exe
OutputDir=cikti
OutputBaseFilename=RestoranOtomasyonu-Kurulum
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"

[Files]
Source: "..\yayin\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{group}\Restoran Otomasyonu"; Filename: "{app}\RestoranOtomasyonu.exe"
Name: "{autodesktop}\Restoran Otomasyonu"; Filename: "{app}\RestoranOtomasyonu.exe"; Tasks: masaustu

[Run]
Filename: "{app}\RestoranOtomasyonu.exe"; Description: "{cm:LaunchProgram,Restoran Otomasyonu}"; Flags: nowait postinstall skipifsilent
