#!/bin/bash
set -e
exec dotnet build "$(dirname "$0")/InterMail.Module.WismoReport.Package.csproj" --configuration Debug -p:TargetFramework="$1"
