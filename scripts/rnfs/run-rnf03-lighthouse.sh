#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
MOBILE_DIR="$ROOT_DIR/src/mobile"
EVIDENCE_DIR="$ROOT_DIR/docs/evidencias/rnfs/rnf03"
PORT="${PORT:-4173}"
URL="http://127.0.0.1:${PORT}"
TIMESTAMP="$(date -u +"%Y%m%dT%H%M%SZ")"
BASE_REPORT="$EVIDENCE_DIR/lighthouse-rnf03-mobile-4g-${TIMESTAMP}"
JSON_REPORT="${BASE_REPORT}.report.json"
HTML_REPORT="${BASE_REPORT}.report.html"
SERVER_LOG="$EVIDENCE_DIR/http-server-${TIMESTAMP}.log"

mkdir -p "$EVIDENCE_DIR"

cd "$MOBILE_DIR"
npm run web:export

node "$ROOT_DIR/scripts/rnfs/static-gzip-server.mjs" dist "$PORT" > "$SERVER_LOG" 2>&1 &
SERVER_PID=$!

cleanup() {
  kill "$SERVER_PID" >/dev/null 2>&1 || true
}
trap cleanup EXIT

for _ in $(seq 1 20); do
  if curl -fsS "$URL" >/dev/null 2>&1; then
    break
  fi
  sleep 0.5
done

if ! curl -fsS "$URL" >/dev/null 2>&1; then
  echo "Servidor local nao respondeu em $URL. Veja $SERVER_LOG." >&2
  exit 1
fi

if command -v lighthouse >/dev/null 2>&1; then
  LIGHTHOUSE_BIN="lighthouse"
elif [ -x "$MOBILE_DIR/node_modules/.bin/lighthouse" ]; then
  LIGHTHOUSE_BIN="$MOBILE_DIR/node_modules/.bin/lighthouse"
else
  LIGHTHOUSE_BIN="npx --yes lighthouse"
fi

# shellcheck disable=SC2086
$LIGHTHOUSE_BIN "$URL" \
  --form-factor=mobile \
  --throttling-method=simulate \
  --throttling.rttMs=150 \
  --throttling.throughputKbps=1638.4 \
  --throttling.cpuSlowdownMultiplier=4 \
  --screenEmulation.mobile=true \
  --screenEmulation.width=412 \
  --screenEmulation.height=915 \
  --screenEmulation.deviceScaleFactor=2.625 \
  --screenEmulation.disabled=false \
  --only-categories=performance \
  --output json --output html \
  --output-path="$BASE_REPORT" \
  --chrome-flags="--headless --no-sandbox"

if [ ! -f "$JSON_REPORT" ] || [ ! -f "$HTML_REPORT" ]; then
  echo "Relatorios esperados nao foram gerados: $JSON_REPORT e $HTML_REPORT" >&2
  exit 1
fi

node - "$JSON_REPORT" <<'NODE'
const fs = require('fs');
const path = process.argv[2];
const report = JSON.parse(fs.readFileSync(path, 'utf8'));
const lcp = report.audits?.['largest-contentful-paint']?.numericValue;
const formFactor = report.configSettings?.formFactor;
const isMobile = report.configSettings?.screenEmulation?.mobile;
if (typeof lcp !== 'number') {
  console.error('Nao foi possivel extrair LCP do relatorio Lighthouse.');
  process.exit(1);
}
if (formFactor !== 'mobile' || isMobile !== true) {
  console.error(`Perfil invalido para RNF03: formFactor=${formFactor}, mobile=${isMobile}.`);
  process.exit(1);
}
console.log(`RNF03 Lighthouse mobile/4G LCP: ${Math.round(lcp)} ms`);
if (lcp > 2500) {
  console.error('RNF03 nao atingido: LCP acima de 2500 ms.');
  process.exit(2);
}
NODE

echo "Evidencias geradas:"
echo "- $JSON_REPORT"
echo "- $HTML_REPORT"
echo "- $SERVER_LOG"
