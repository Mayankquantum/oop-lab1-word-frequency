#!/usr/bin/env bash
# Build script — compiles both versions and zips the Debug folders.
# Run this on your own machine after installing the .NET 8 SDK.
#
#   ./build.sh
#
# Requirements: dotnet 8.0+ on PATH.

set -e

echo "==> Building Version 1..."
( cd Version1/WordFrequencyCounter && dotnet build -c Debug )

echo "==> Building Version 2..."
( cd Version2/WordFrequencyCounter && dotnet build -c Debug )

echo "==> Zipping Debug folders..."
( cd Version1/WordFrequencyCounter/bin && zip -r ../../../Version1_Debug.zip Debug )
( cd Version2/WordFrequencyCounter/bin && zip -r ../../../Version2_Debug.zip Debug )

echo
echo "Done."
echo "  Version1_Debug.zip"
echo "  Version2_Debug.zip"
echo
echo "To run:"
echo "  dotnet run --project Version1/WordFrequencyCounter -- ./TestFiles"
echo "  dotnet run --project Version2/WordFrequencyCounter -- ./TestFiles --n 5 --m 2"
