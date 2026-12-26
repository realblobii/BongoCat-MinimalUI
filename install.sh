#!/usr/bin/env bash
# Install from a release archive or a source checkout.
set -euo pipefail
cd "$(dirname "$0")"
game=${GAME_DIR:-"$HOME/.local/share/Steam/steamapps/common/BongoCat"}
game=$(realpath "$game")
export GAME_DIR="$game"
fail() { echo "$*" >&2; exit 1; }
[[ -f "$game/BongoCat.x86_64" && -f "$game/Preload.so" ]] || fail 'Expected the native Linux game.'
for pid in $(pgrep -x BongoCat.x86_64 || true); do
    if [[ "/proc/$pid/exe" -ef "$game/BongoCat.x86_64" ]]; then fail 'Close Bongo Cat before installing.'; fi
done
dll=BongoCat-MinimalUI.dll
support=MelonLoader/Dependencies/SupportModules/Mono.dll
backup="$game/MinimalUI-backup-$(date +%Y%m%d-%H%M%S-%N)"
mkdir "$backup"
echo "Backup: $backup"
if [[ ! -d $game/MelonLoader ]]; then
    mono=${MONO_MANAGED:-}
    [[ -f "$mono/mscorlib.dll" && -f "$mono/System.dll" ]] || fail 'Set MONO_MANAGED to an unstripped Linux Unity Mono Managed directory (see README).'
    for path in UserData/Loader.cfg UserData/MonoLinux MelonLoader.Bootstrap.so; do
        [[ ! -e "$game/$path" ]] || fail "Existing $path detected. See README."
    done
    grep -q '^export LD_PRELOAD="Preload.so"$' "$game/launch.sh" || fail 'Custom launcher detected. See README.'
    temp=$(mktemp -d)
    trap 'rm -rf "$temp"' EXIT
    archive=${LOADER_ZIP:-"$temp/loader.zip"}
    if [[ -z ${LOADER_ZIP:-} ]]; then
        curl -fLsS https://github.com/LavaGang/MelonLoader/releases/download/v0.7.5/MelonLoader.Linux.x64.zip -o "$archive"
    fi
    echo "656765866f3bab9076366004e970fdd58ff197b725f88c3ac2e74452175b4c17  $archive" | sha256sum -c -
    unzip -q "$archive" -d "$temp/runtime"
    fix=tools/SceneFix
    if [[ ! -f "$fix/SceneFix.dll" ]]; then
        dotnet build "$fix" -c Release -p:Game="$temp/runtime"
        fix="$fix/bin/Release/net8.0"
    fi
    cp "$fix"/SceneFix.{dll,deps.json,runtimeconfig.json} "$temp/"
    cp "$temp/runtime/MelonLoader/net472/Mono.Cecil.dll" "$temp/"
    cp -a "$game/launch.sh" "$backup/"
    cp "$temp/runtime/$support" "$backup/Mono.dll"
    dotnet "$temp/SceneFix.dll" "$backup/Mono.dll" "$temp/runtime/$support"
    mkdir -p "$game/UserData/MonoLinux"
    cp "$mono"/{mscorlib,System}.dll "$game/UserData/MonoLinux/"
    cp -a "$temp/runtime/"* "$game/"
    printf "[unityengine]\nmono_search_path_override = '%s'\nmono_bleeding_edge_environment_patches = true\n" "$game/UserData/MonoLinux" > "$game/UserData/Loader.cfg"
    sed -i 's/^export LD_PRELOAD="Preload.so"$/export LD_PRELOAD="Preload.so MelonLoader.Bootstrap.so"/' "$game/launch.sh"
else
    [[ -f "$game/UserData/MonoLinux/mscorlib.dll" && -f "$game/$support" ]] || fail 'Existing loader detected. Check compatibility in README before installing manually.'
fi
mkdir -p "$game/Mods"
if [[ -f "$game/Mods/$dll" ]]; then cp -a "$game/Mods/$dll" "$backup/"; fi
if [[ ! -f "$dll" ]]; then ./build.sh; dll="bin/Release/net472/$dll"; fi
install -m 644 "$dll" "$game/Mods/BongoCat-MinimalUI.dll"
echo 'Installed. Launch Bongo Cat through Steam.'
