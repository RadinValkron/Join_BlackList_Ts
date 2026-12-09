@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /win32icon:CFZ-logo.ico /resource:CFZ-logo.png,BrandImage /out:CFZ_DevelopMent.exe /reference:System.Drawing.dll /reference:System.Windows.Forms.dll CFZ_DevelopMent.cs
pause
