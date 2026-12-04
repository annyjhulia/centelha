#!/usr/bin/env bash
#
# run-tests.sh — execução padronizada de toda a suíte automatizada do Portal Aventura.
#
# Roda os testes do backend (.NET, por projeto) com relatório TRX e cobertura (coverlet),
# e os testes do frontend mobile (Jest + React Native Testing Library) com cobertura.
# Os artefatos ficam em TestResults/ (TRX + coverage.cobertura.xml) e src/mobile/coverage/.
#
# Uso:
#   scripts/run-tests.sh            # backend + mobile
#   scripts/run-tests.sh backend    # só backend (.NET)
#   scripts/run-tests.sh mobile     # só mobile
#
# Pré-requisitos: .NET SDK 9, Node 20+, e Docker em execução (Testcontainers).
set -uo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"

SCOPE="${1:-all}"
RESULTS="$ROOT/TestResults"
mkdir -p "$RESULTS"

# Docker para Testcontainers: em hosts com socket não-padrão (ex.: colima no macOS),
# aponta o DOCKER_HOST e o override do Testcontainers para o socket do colima.
if [ -S "$HOME/.colima/default/docker.sock" ] && [ -z "${DOCKER_HOST:-}" ]; then
  export DOCKER_HOST="unix://$HOME/.colima/default/docker.sock"
  export TESTCONTAINERS_DOCKER_SOCKET_OVERRIDE="$HOME/.colima/default/docker.sock"
  export TESTCONTAINERS_RYUK_DISABLED=true
fi

BACKEND_TESTS=(
  "src/database-api/tests/DatabaseApi.Tests/DatabaseApi.Tests.csproj"
  "src/backend/tests/DatabaseApi.Tests/DatabaseApi.Tests.csproj"
  "src/backend/tests/CatalogService.Tests/CatalogService.Tests.csproj"
  "src/backend/tests/AuthService.Tests/AuthService.Tests.csproj"
  "src/backend/tests/TrackingService.Tests/TrackingService.Tests.csproj"
  "src/backend/tests/ApiGateway.Tests/ApiGateway.Tests.csproj"
  "src/backend/tests/RecommendationService.Tests/RecommendationService.Tests.csproj"
  "src/recommendation-engine/tests/InferenceService.Tests/InferenceService.Tests.csproj"
  "src/recommendation-engine/tests/TrainingPipeline.Tests/TrainingPipeline.Tests.csproj"
)

fail=0

run_backend() {
  for proj in "${BACKEND_TESTS[@]}"; do
    local name; name="$(basename "$proj" .csproj)"
    echo "==> [backend] $name"
    dotnet test "$proj" --nologo \
      --logger "trx;LogFileName=${name}.trx" \
      --results-directory "$RESULTS" \
      --collect:"XPlat Code Coverage" < /dev/null || fail=1
  done
}

run_mobile() {
  echo "==> [mobile] jest"
  ( cd src/mobile && CI=1 npx jest --ci --coverage ) || fail=1
}

case "$SCOPE" in
  backend) run_backend ;;
  mobile)  run_mobile ;;
  all)     run_backend; run_mobile ;;
  *) echo "escopo inválido: $SCOPE (use: all | backend | mobile)"; exit 2 ;;
esac

if [ "$fail" -eq 0 ]; then
  echo "✅ Suíte completa aprovada."
else
  echo "❌ Houve falhas — verifique a saída acima e os TRX em $RESULTS."
fi
exit $fail
