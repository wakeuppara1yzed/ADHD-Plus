[Setup]
AppId={{269D17CB-3D36-4C8A-BDF0-8411C30BA3F3}
AppName=ADHD+
AppVersion=1.1.0
AppVerName=ADHD+ 1.1.0
AppPublisher=ADHD+
VersionInfoVersion=1.1.0.0
VersionInfoDescription=ADHD+ Setup
DefaultDirName={localappdata}\Programs\ADHD+
DefaultGroupName=ADHD+
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
MinVersion=10.0.17763
DisableWelcomePage=no
DisableDirPage=yes
ShowLanguageDialog=yes
LanguageDetectionMethod=none
WizardStyle=modern
WizardImageFile=panel.bmp
WizardSmallImageFile=small.bmp
SetupIconFile=..\src\ADHD+.ico
UninstallDisplayIcon={app}\ADHD+.exe
OutputDir=dist
OutputBaseFilename=ADHD-Plus-Setup-1.1.0-x64
Compression=lzma2
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
SetupLogging=no
[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "ru"; MessagesFile: "compiler:Languages\Russian.isl"
[Messages]
en.WelcomeLabel1=Welcome to ADHD+
en.WelcomeLabel2=Watch Instagram Reels, TikTok and YouTube Shorts in one window.%n%nSetup installs ADHD+ for your Windows account. You need an internet connection and Microsoft Edge or Google Chrome. Happ is optional.%n%nSwitch languages at any time using EN / RU in the app.
ru.WelcomeLabel1=Установка ADHD+
ru.WelcomeLabel2=Смотрите Instagram Reels, TikTok и YouTube Shorts в одном окне.%n%nПриложение установится для вашей учётной записи Windows. Для просмотра нужны интернет и Microsoft Edge или Google Chrome. Happ подключается по желанию.%n%nЯзык можно изменить кнопкой EN / RU в приложении.
[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"
[Files]
Source: "..\ADHD+.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Guide.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Как пользоваться.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "en.lang"; DestDir: "{app}"; DestName: "default.lang"; Languages: en; Flags: ignoreversion
Source: "ru.lang"; DestDir: "{app}"; DestName: "default.lang"; Languages: ru; Flags: ignoreversion
[Icons]
Name: "{userprograms}\ADHD+"; Filename: "{app}\ADHD+.exe"; WorkingDir: "{app}"
Name: "{userdesktop}\ADHD+"; Filename: "{app}\ADHD+.exe"; WorkingDir: "{app}"; Tasks: desktopicon
[Run]
Filename: "{app}\ADHD+.exe"; Description: "{cm:LaunchProgram,ADHD+}"; WorkingDir: "{app}"; Flags: postinstall nowait skipifsilent
