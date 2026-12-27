#!/usr/bin/env bash
# Builds the APK with the Unity 6.3 docker image. Used by CI, and works on any Linux machine with docker.
#
#   UNITY_LICENSE    text of the Unity_lic.ulf file of a (free) Personal license
#   UNITY_EMAIL      Unity account
#   UNITY_PASSWORD
#
# Result: Build/Android/DoiLacHong.apk
set -euo pipefail
cd "$(dirname "$0")/.."
for v in UNITY_LICENSE UNITY_EMAIL UNITY_PASSWORD; do
  if [ -z "${!v:-}" ]; then echo "$v is not set"; exit 2; fi
done
image="unityci/editor:ubuntu-$(sed -n 's/^m_EditorVersion: //p' ProjectSettings/ProjectVersion.txt)-android-3.2.2"

# the serial number of the license is stored in the file, behind four filler characters
UNITY_SERIAL="$(printf '%s' "$UNITY_LICENSE" | sed -n 's/.*<DeveloperData Value="\([^"]*\)".*/\1/p' | base64 -d | tail -c +5)"
if [ -z "$UNITY_SERIAL" ]; then echo "UNITY_LICENSE is not the text of a Unity_lic.ulf file"; exit 2; fi
export UNITY_SERIAL UNITY_EMAIL UNITY_PASSWORD

docker run --rm -e UNITY_SERIAL -e UNITY_EMAIL -e UNITY_PASSWORD -v "$PWD:/project" "$image" bash -c '
  dbus-uuidgen > /etc/machine-id; mkdir -p /var/lib/dbus; ln -sf /etc/machine-id /var/lib/dbus/machine-id
  mkdir -p /blank/Assets
  activated=
  for wait in 15 30 60 0; do
    if unity-editor -quit -logFile /dev/stdout -projectPath /blank -serial "$UNITY_SERIAL" -username "$UNITY_EMAIL" -password "$UNITY_PASSWORD"; then activated=1; break; fi
    sleep $wait
  done
  if [ -z "$activated" ]; then echo "The Unity license could not be activated"; exit 3; fi
  code=0
  unity-editor -quit -logFile /dev/stdout -projectPath /project -buildTarget Android \
    -executeMethod DoiLacHong.EditorTools.Builder.BuildApk -customBuildPath /project/Build/Android/DoiLacHong.apk || code=$?
  # give the seat back, or the next build cannot activate
  unity-editor -quit -logFile /dev/stdout -projectPath /blank -returnlicense -username "$UNITY_EMAIL" -password "$UNITY_PASSWORD" || true
  exit $code
'
ls -l Build/Android/DoiLacHong.apk
