; -- Script Inno Setup pour AppGestionCahierTexte --
; Téléchargez Inno Setup depuis https://jrsoftware.org/isinfo.php
; Puis ouvrez ce fichier .iss dans Inno Setup Compiler et cliquez sur "Compiler"

#define MyAppName "Gestion Cahier de Texte"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "AppGestionCahierTexte"
#define MyAppExeName "AppGestionCahierTexte.exe"
#define MyAppOutputDir "..\AppGestionCahierTexte\bin\Debug\net48\win-x64"

[Setup]
AppId={{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=Output
OutputBaseFilename=SetupGestionCahierTexte
SetupIconFile=..\AppGestionCahierTexte\Button-Download.ico
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin

[Languages]
Name: "french"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; Fichier exécutable principal
Source: "{#MyAppOutputDir}\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
; Fichier de configuration
Source: "{#MyAppOutputDir}\AppGestionCahierTexte.exe.config"; DestDir: "{app}"; Flags: ignoreversion
; Toutes les DLL nécessaires
Source: "{#MyAppOutputDir}\*.dll"; DestDir: "{app}"; Flags: ignoreversion
; Autres fichiers de configuration (redirections d'assembly, etc.)
Source: "{#MyAppOutputDir}\*.xml"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Désinstaller {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
