[Setup]
AppId={{269D17CB-3D36-4C8A-BDF0-8411C30BA3F3}
AppName=ADHD+
AppVersion=0.2.0
AppVerName=ADHD+ 0.2.0
AppPublisher=ADHD+
VersionInfoVersion=0.2.0.0
VersionInfoDescription=ADHD+ Setup
DefaultDirName={localappdata}\Programs\ADHD+
DefaultGroupName=ADHD+
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
MinVersion=10.0.17763
DisableWelcomePage=no
DisableDirPage=yes
ShowLanguageDialog=no
LanguageDetectionMethod=none
WizardStyle=modern
WizardImageFile=panel.bmp
WizardSmallImageFile=small.bmp
SetupIconFile=..\src\ADHD+.ico
UninstallDisplayIcon={app}\ADHD+.exe
OutputDir=dist
OutputBaseFilename=ADHD-Plus-Setup-0.2.0-x64
Compression=lzma2
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
SetupLogging=no
[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
[Messages]
en.WelcomeLabel1=Welcome to ADHD+
en.WelcomeLabel2=Watch Instagram Reels, TikTok and YouTube Shorts in one window.%n%nSetup installs ADHD+ for your Windows account. You need an internet connection and Microsoft Edge or Google Chrome. Happ is optional.
[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"
[Files]
Source: "..\ADHD+.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Guide.txt"; DestDir: "{app}"; Flags: ignoreversion
[InstallDelete]
Type: files; Name: "{app}\default.lang"
[Icons]
Name: "{userprograms}\ADHD+"; Filename: "{app}\ADHD+.exe"; WorkingDir: "{app}"
Name: "{userdesktop}\ADHD+"; Filename: "{app}\ADHD+.exe"; WorkingDir: "{app}"; Tasks: desktopicon
[Run]
Filename: "{app}\ADHD+.exe"; Description: "{cm:LaunchProgram,ADHD+}"; WorkingDir: "{app}"; Flags: postinstall nowait skipifsilent
