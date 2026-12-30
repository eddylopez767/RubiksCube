#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"

echo "R14 trademark grep (must not find Rubik's in user-facing strings)"
if rg -i "Rubik.s" "$ROOT/Assets/_Project/Scripts/UI/UiStrings.cs" "$ROOT/NOTICE" ; then
  echo "Trademark grep failed."
  exit 1
fi

echo "R3 analytics deny list (manifest + packages)"
if rg -i "firebase|appcenter|mixpanel|amplitude|unityanalytics|gameanalytics" "$ROOT/Packages" "$ROOT/Assets" ; then
  echo "Analytics dependency grep failed."
  exit 1
fi

echo "Release gate greps passed."