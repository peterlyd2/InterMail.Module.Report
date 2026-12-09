@echo off
dotnet build "%~dp0InterMail.Module.WismoReport.Package.csproj" --configuration Release -p:TargetFramework=%1
exit /b %errorlevel%
