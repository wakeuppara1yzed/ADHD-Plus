@echo off
setlocal
pushd "%~dp0"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /resource:fonts/Inter_400Regular.ttf,Regular.ttf /resource:fonts/Inter_600SemiBold.ttf,Strong.ttf /resource:fonts/LICENSE_FONT,InterLicense.txt /resource:Languages.txt,Languages.txt /resource:..\desktop\app\update-key.txt,update-key.txt /platform:x64 /optimize+ /codepage:65001 /win32icon:ADHD+.ico /reference:System.Web.Extensions.dll /out:..\ADHD+.exe Panel.cs Words.cs Engine.cs Playback.cs Happ.cs Shell.cs Design.cs Update.cs
set "result=%ERRORLEVEL%"
popd
exit /b %result%
