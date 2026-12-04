#!/usr/bin/env bash
#
# Re-deploy da APLICAÇÃO (sem recriar a infra). Reempacota o código, sobe para o
# S3 e manda a instância EC2 recompor os contêineres via SSM (sem SSH).
#
# Usado pelo CI/CD (deploy automático no merge para main) e também manualmente.
# A infra (EC2/SG/EIP) precisa já existir — criada antes por ./infra/aws/deploy.sh.
#
# Credenciais: usa as variáveis de ambiente AWS_* se existirem (caso do CI),
# senão lê do .env na raiz do repo.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "$SCRIPT_DIR/../.." && pwd)"

STACK_NAME="${STACK_NAME:-portal-aventura-mvp}"
REGION="${AWS_REGION:-us-east-1}"
AWS_BIN="${AWS_BIN:-aws}"
INSTANCE_TAG="${INSTANCE_TAG:-portal-aventura-mvp}"

cd "$REPO_ROOT"

if [[ -z "${AWS_ACCESS_KEY_ID:-}" && -f .env ]]; then
  echo "==> Carregando credenciais AWS do .env"
  AWS_ACCESS_KEY_ID="$(grep -E '^aws_access_key_id=' .env | head -1 | cut -d= -f2- | tr -d '\r\n ')"
  AWS_SECRET_ACCESS_KEY="$(grep -E '^aws_secret_access_key=' .env | head -1 | cut -d= -f2- | tr -d '\r\n ')"
  AWS_SESSION_TOKEN="$(grep -E '^aws_session_token=' .env | head -1 | cut -d= -f2- | tr -d '\r\n ')"
  export AWS_ACCESS_KEY_ID AWS_SECRET_ACCESS_KEY AWS_SESSION_TOKEN
fi
export AWS_DEFAULT_REGION="$REGION"

ACCOUNT_ID="$($AWS_BIN sts get-caller-identity --query Account --output text)"
BUCKET="${DEPLOY_BUCKET:-portal-aventura-deploy-$ACCOUNT_ID}"

# --- empacota e sobe o código + .env ---
echo "==> Empacotando e enviando código para s3://$BUCKET"
TARBALL="$(mktemp /tmp/source.XXXXXX.tar.gz)"
tar -czf "$TARBALL" \
  --exclude='src/mobile' --exclude='*/bin' --exclude='*/obj' \
  --exclude='*/node_modules' --exclude='.git' \
  -C "$REPO_ROOT" infra src
$AWS_BIN s3 cp "$TARBALL" "s3://$BUCKET/source.tar.gz" >/dev/null
rm -f "$TARBALL"

# Em CI normalmente não existe .env no checkout; só re-sobe o .env se houver localmente.
if [[ -f .env ]]; then
  ENVFILE="$(mktemp /tmp/app.XXXXXX.env)"
  grep -v -E '^(aws_access_key_id|aws_secret_access_key|aws_session_token)=' .env | tr -d '\r' > "$ENVFILE"
  $AWS_BIN s3 cp "$ENVFILE" "s3://$BUCKET/app.env" >/dev/null
  rm -f "$ENVFILE"
fi

# --- localiza a instância pela tag Name ---
IID="$($AWS_BIN ec2 describe-instances \
  --filters "Name=tag:Name,Values=$INSTANCE_TAG" Name=instance-state-name,Values=running \
  --query 'Reservations[0].Instances[0].InstanceId' --output text)"
if [[ -z "$IID" || "$IID" == "None" ]]; then
  echo "ERRO: nenhuma instância em execução com a tag Name=$INSTANCE_TAG" >&2
  exit 1
fi
echo "==> Instância alvo: $IID"

# --- manda recompor via SSM (sem SSH) ---
read -r -d '' REMOTE <<'EOS' || true
set -xe
cd /opt/app
aws s3 cp s3://__BUCKET__/source.tar.gz /opt/app/source.tar.gz
aws s3 cp s3://__BUCKET__/app.env /opt/app/.env
tar -xzf /opt/app/source.tar.gz -C /opt/app
cd /opt/app/infra
docker compose -f docker-compose.yml -f aws/docker-compose.prod.yml up -d --build
docker compose -f docker-compose.yml -f aws/docker-compose.prod.yml ps
EOS
REMOTE="${REMOTE//__BUCKET__/$BUCKET}"

CMD_ID="$($AWS_BIN ssm send-command \
  --instance-ids "$IID" \
  --document-name AWS-RunShellScript \
  --comment "Portal Aventura redeploy" \
  --parameters commands="[$(printf '%s' "$REMOTE" | python3 -c 'import json,sys; print(json.dumps(sys.stdin.read()))')]" \
  --query Command.CommandId --output text)"
echo "==> SSM CommandId: $CMD_ID (aguardando...)"

$AWS_BIN ssm wait command-executed --command-id "$CMD_ID" --instance-id "$IID" 2>/dev/null || true
STATUS="$($AWS_BIN ssm get-command-invocation --command-id "$CMD_ID" --instance-id "$IID" --query Status --output text)"
echo "==> Status: $STATUS"
$AWS_BIN ssm get-command-invocation --command-id "$CMD_ID" --instance-id "$IID" \
  --query 'StandardOutputContent' --output text | tail -30
if [[ "$STATUS" != "Success" ]]; then
  echo "---- stderr ----"
  $AWS_BIN ssm get-command-invocation --command-id "$CMD_ID" --instance-id "$IID" \
    --query 'StandardErrorContent' --output text | tail -30
  exit 1
fi
echo "==> Redeploy concluído."
