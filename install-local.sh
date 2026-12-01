#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")" && pwd)"
PACKAGE_DIR="$ROOT/artifacts"
PACKAGE_ID="Nxa.Avalonia.Cli"

if [ ! -d "$PACKAGE_DIR" ] || ! compgen -G "$PACKAGE_DIR/*.nupkg" > /dev/null; then
    echo "No NuGet packages found in $PACKAGE_DIR"
    exit 1
fi

VERSION=$(find "$PACKAGE_DIR" -maxdepth 1 \
    -name "$PACKAGE_ID.*.nupkg" \
    | sed -E "s/.*${PACKAGE_ID}\.([0-9]+\.[0-9]+\.[0-9]+)\.nupkg/\1/" \
    | sort -V | tail -n 1)

if [ -z "$VERSION" ]; then
    echo "Package $PACKAGE_ID not found."
    exit 1
fi

echo "Removing existing global installation..."
dotnet tool uninstall --global "$PACKAGE_ID" 2>/dev/null || true

echo "Installing $PACKAGE_ID $VERSION from local artifacts..."

dotnet tool install --global "$PACKAGE_ID" \
    --version "$VERSION" \
    --source "$PACKAGE_DIR"

echo "Installation completed."
