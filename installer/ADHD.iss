[Setup]
AppId={{269D17CB-3D36-4C8A-BDF0-8411C30BA3F3}
AppName=ADHD+
AppVersion=0.7.0
AppVerName=ADHD+ 0.7.0
AppPublisher=ADHD+
VersionInfoVersion=0.7.0.0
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
OutputBaseFilename=ADHD-Plus-Setup-0.7.0-x64
Compression=lzma2
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
Uninstallable=not PortableUpdate
CreateUninstallRegKey=not PortableUpdate
SetupLogging=no
[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "ru"; MessagesFile: "compiler:Languages\Russian.isl"
[Messages]
en.WelcomeLabel1=Welcome to ADHD+
en.WelcomeLabel2=Watch Instagram Reels, TikTok and YouTube Shorts in one window.%n%nSetup installs ADHD+ for your Windows account. You need an internet connection and Microsoft Edge or Google Chrome. Happ is optional.%n%nChoose from 12 interface languages on the home screen.
ru.WelcomeLabel1=Установка ADHD+
ru.WelcomeLabel2=Смотрите Instagram Reels, TikTok и YouTube Shorts в одном окне.%n%nПриложение установится для вашей учётной записи Windows. Для просмотра нужны интернет и Microsoft Edge или Google Chrome. Happ подключается по желанию.%n%nВыберите один из 12 языков в меню на главном экране.
[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"
[Files]
Source: "..\src\fonts\LICENSE_FONT"; DestDir: "{app}"; DestName: "Inter-LICENSE.txt"; Flags: ignoreversion; Check: not PortableUpdate
Source: "..\ADHD+.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Guide.txt"; DestDir: "{app}"; Flags: ignoreversion; Check: not PortableUpdate
Source: "..\Как пользоваться.txt"; DestDir: "{app}"; Flags: ignoreversion; Check: not PortableUpdate
[Icons]
Name: "{userprograms}\ADHD+"; Filename: "{app}\ADHD+.exe"; WorkingDir: "{app}"; Check: not PortableUpdate
Name: "{userdesktop}\ADHD+"; Filename: "{app}\ADHD+.exe"; WorkingDir: "{app}"; Tasks: desktopicon; Check: not PortableUpdate
[Run]
Filename: "{app}\ADHD+.exe"; Description: "{cm:LaunchProgram,ADHD+}"; WorkingDir: "{app}"; Flags: postinstall nowait skipifsilent

Filename: "{app}\ADHD+.exe"; WorkingDir: "{app}"; Flags: nowait runasoriginaluser; Check: AutoUpdate

[Code]
function AutoUpdate: Boolean;
begin
  Result := ExpandConstant('{param:ADHDUPDATE|0}') = '1';
end;

function PortableUpdate: Boolean;
begin
  Result := AutoUpdate and (ExpandConstant('{param:PORTABLE|0}') = '1');
end;

function InitializeSetup: Boolean;
var
  I: Integer;
begin
  Result := True;
  if AutoUpdate then begin
    for I := 1 to 150 do begin
      if not CheckForMutexes('Local\ADHD+ShortsWindow_118461') then exit;
      Sleep(100);
    end;
    Result := False;
  end;
end;
