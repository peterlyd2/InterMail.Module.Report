@echo off
dotnet build "%~dp0InterMail.Module.WismoReport.Package.csproj" --configuration Debug -p:TargetFramework=%1
exit /b %errorlevel%
