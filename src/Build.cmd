@echo off
setlocal
pushd "%~dp0"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /win32icon:ADHD+.ico /out:..\ADHD+.exe Engine.cs Happ.cs Shell.cs Design.cs
set "result=%ERRORLEVEL%"
popd
exit /b %result%
