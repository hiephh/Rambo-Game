#!/usr/bin/env bash
# Builds the trial APK, which needs no Unity: ANDROID_HOME=... JAVA_HOME=... Tools/preview-apk/build.sh
# Needs the .NET 10 SDK with `dotnet workload install android`, Android SDK platform 36 and JDK 17 or newer.
set -euo pipefail
cd "$(dirname "$0")"
: "${ANDROID_HOME:?folder of the Android SDK}" "${JAVA_HOME:?folder of the JDK}"
# written in the project file instead, a Release restore asks for a linux-x64 Mono runtime that does not exist
dotnet build -c Release preview.csproj -p:AndroidSdkDirectory="$ANDROID_HOME" -p:JavaSdkDirectory="$JAVA_HOME" \
  '-p:RuntimeIdentifiers="android-arm64;android-arm;android-x64"'
mkdir -p ../../Build/Android
cp bin/Release/net10.0-android36.0/com.gametini.doilachong.preview-Signed.apk ../../Build/Android/DoiLacHong-preview.apk
echo "Build/Android/DoiLacHong-preview.apk"
