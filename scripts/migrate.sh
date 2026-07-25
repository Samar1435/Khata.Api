#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"
export PATH="$PATH:$HOME/.dotnet/tools"
dotnet ef database update \
  --project Khata.Api.Infrastructure/Khata.Api.Infrastructure.csproj \
  --startup-project Khata.Api.WebApi/Khata.Api.WebApi.csproj
