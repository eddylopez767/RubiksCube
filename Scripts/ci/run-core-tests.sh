#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
DOTNET="${UNITY_DOTNET:-/Applications/Unity/Hub/Editor/6000.6.7f1/Unity.app/Contents/Resources/Scripting/DotNetSdk/dotnet}"
"$DOTNET" test "$ROOT/dotnet/RubiksCube.Core.Tests.DotNet/RubiksCube.Core.Tests.DotNet.csproj" -v minimal