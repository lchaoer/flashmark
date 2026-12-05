#!/usr/bin/env bash
set -euo pipefail

case "${1:-}" in
    osx-arm64|osx-x64) runtime="$1" ;;
    *) echo "Usage: bash packaging/macos/package.sh {osx-arm64|osx-x64} [output-directory]" >&2; exit 2 ;;
esac
root=$(cd "$(dirname "$0")/../.." && pwd)
output="${2:-$root/publish}"
stage=$(mktemp -d -t flashmark-bundle)
trap 'rm -rf -- "$stage"' EXIT
app="$stage/FlashMark.app"
project="$root/src/FlashMark/FlashMark.csproj"
version=$(dotnet msbuild "$project" -nologo -getProperty:Version)
mkdir -p "$app/Contents/MacOS" "$app/Contents/Resources" "$stage/FlashMark.iconset" "$output"

dotnet publish "$project" -c Release -r "$runtime" --self-contained true \
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
    -p:PublishTrimmed=true -p:TrimMode=partial -o "$stage/bin"
install -m 755 "$stage/bin/FlashMark" "$app/Contents/MacOS/FlashMark"
sed "s/@VERSION@/$version/g" "$root/packaging/macos/Info.plist" > "$app/Contents/Info.plist"
for size in 16 32; do
    sips -z "$size" "$size" "$root/assets/icon.png" --out "$stage/FlashMark.iconset/icon_${size}x${size}.png" >/dev/null
    sips -z "$((size * 2))" "$((size * 2))" "$root/assets/icon.png" --out "$stage/FlashMark.iconset/icon_${size}x${size}@2x.png" >/dev/null
done
cp "$root/assets/icon.png" "$stage/FlashMark.iconset/icon_128x128.png"
iconutil -c icns "$stage/FlashMark.iconset" -o "$app/Contents/Resources/FlashMark.icns"
plutil -lint "$app/Contents/Info.plist"
codesign --force --sign - "$app"
codesign --verify --deep --strict "$app"
ditto -c -k --sequesterRsrc --keepParent "$app" "$output/FlashMark-$runtime.zip"
