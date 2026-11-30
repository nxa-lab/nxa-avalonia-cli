#!/usr/bin/env bash
set -euo pipefail

PROJECT="./Nxa.Avalonia.Cli/Nxa.Avalonia.Cli.csproj"
OUTPUT="./artifacts"

echo "Cleaning previous packages..."
rm -rf "$OUTPUT"
mkdir -p "$OUTPUT"

echo "Packing NuGet package..."

dotnet pack "$PROJECT" \
    --configuration Release \
    --output "$OUTPUT"

echo ""
echo "Package ready:"
find "$OUTPUT" -maxdepth 1 -name "*.nupkg" -print
