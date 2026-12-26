#!/bin/bash
set -eu
cd "$(dirname "$0")"
dotnet build -c Release -p:Game="${GAME_DIR:-$HOME/.local/share/Steam/steamapps/common/BongoCat}"
