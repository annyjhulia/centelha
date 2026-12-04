#!/usr/bin/env bash
#
# Deploy do MVP do Portal Aventura na AWS (EC2 + docker compose via CloudFormation).
#
# O que faz:
#   1. Lê as credenciais AWS do .env na raiz do repo (aws_access_key_id, etc.).
#   2. Cria (se preciso) um bucket S3 de deploy.
#   3. Empacota o código-fonte (sem mobile/bin/obj/.git/node_modules) e o .env.
#   4. Sobe os artefatos para o S3.
#   5. Cria/atualiza a stack CloudFormation (infra.yml).
#   6. Imprime a URL pública.
#
# Uso:
#   ./infra/aws/deploy.sh
#   INSTANCE_PROFILE=meu-profile KEY_NAME=meu-keypair AWS_REGION=sa-east-1 ./infra/aws/deploy.sh
#
# Variaveis opcionais:
#   INSTANCE_PROFILE  IAM instance profile da instancia (default: LabInstanceProfile, do Learner Lab)
#   KEY_NAME          key pair de EC2 para SSH (default: vockey, do Learner Lab; KEY_NAME= vazio sobe sem SSH)
#   AWS_REGION        regiao (default: us-east-1)
#
# Pré-requisitos: aws cli v2 instalado; .env preenchido com credenciais válidas.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "$SCRIPT_DIR/../.." && pwd)"

STACK_NAME="${STACK_NAME:-portal-aventura-mvp}"
REGION="${AWS_REGION:-us-east-1}"
AWS_BIN="${AWS_BIN:-aws}"
KEY_NAME="${KEY_NAME-vockey}"
INSTANCE_PROFILE="${INSTANCE_PROFILE:-}"

cd "$REPO_ROOT"

# --- credenciais: usa o ambiente se já houver, senão lê do .env (tira CRLF) ---
if [[ -z "${AWS_ACCESS_KEY_ID:-}" ]]; then
  echo "==> Carregando credenciais AWS do .env"
  AWS_ACCESS_KEY_ID="$(grep -E '^aws_access_key_id=' .env | head -1 | cut -d= -f2- | tr -d '\r\n ')"
  AWS_SECRET_ACCESS_KEY="$(grep -E '^aws_secret_access_key=' .env | head -1 | cut -d= -f2- | tr -d '\r\n ')"
  AWS_SESSION_TOKEN="$(grep -E '^aws_session_token=' .env | head -1 | cut -d= -f2- | tr -d '\r\n ')"
  export AWS_ACCESS_KEY_ID AWS_SECRET_ACCESS_KEY AWS_SESSION_TOKEN
fi
export AWS_DEFAULT_REGION="$REGION"

ACCOUNT_ID="$($AWS_BIN sts get-caller-identity --query Account --output text)"
BUCKET="${DEPLOY_BUCKET:-portal-aventura-deploy-$ACCOUNT_ID}"
echo "==> Conta: $ACCOUNT_ID | Região: $REGION | Bucket: $BUCKET"

# --- bucket de deploy ---
if ! $AWS_BIN s3api head-bucket --bucket "$BUCKET" 2>/dev/null; then
  echo "==> Criando bucket $BUCKET"
  $AWS_BIN s3 mb "s3://$BUCKET" >/dev/null
  $AWS_BIN s3api put-public-access-block --bucket "$BUCKET" \
    --public-access-block-configuration BlockPublicAcls=true,IgnorePublicAcls=true,BlockPublicPolicy=true,RestrictPublicBuckets=true
fi

# --- empacota o código-fonte (só o que o docker-compose precisa para buildar) ---
echo "==> Empacotando código-fonte"
TARBALL="$(mktemp /tmp/source.XXXXXX.tar.gz)"
tar -czf "$TARBALL" \
  --exclude='src/mobile' \
  --exclude='*/bin' \
  --exclude='*/obj' \
  --exclude='*/node_modules' \
  --exclude='.git' \
  -C "$REPO_ROOT" infra src

# --- prepara o .env de runtime (LF only, sem as credenciais AWS) ---
ENVFILE="$(mktemp /tmp/app.XXXXXX.env)"
grep -v -E '^(aws_access_key_id|aws_secret_access_key|aws_session_token)=' .env | tr -d '\r' > "$ENVFILE"

echo "==> Subindo artefatos para o S3"
$AWS_BIN s3 cp "$TARBALL" "s3://$BUCKET/source.tar.gz" >/dev/null
$AWS_BIN s3 cp "$ENVFILE" "s3://$BUCKET/app.env" >/dev/null
rm -f "$TARBALL" "$ENVFILE"

# --- deploy da stack ---
echo "==> Deploy da stack CloudFormation ($STACK_NAME)"
# KeyName e sempre passado (vazio = sem SSH, tratado pela Condition HasKeyName no template).
PARAMS=( "SourceBucket=$BUCKET" "KeyName=$KEY_NAME" )
if [[ -n "$INSTANCE_PROFILE" ]]; then PARAMS+=( "InstanceProfileName=$INSTANCE_PROFILE" ); fi
$AWS_BIN cloudformation deploy \
  --template-file "$SCRIPT_DIR/infra.yml" \
  --stack-name "$STACK_NAME" \
  --parameter-overrides "${PARAMS[@]}" \
  --no-fail-on-empty-changeset

echo "==> Outputs da stack:"
$AWS_BIN cloudformation describe-stacks --stack-name "$STACK_NAME" \
  --query 'Stacks[0].Outputs[].[OutputKey,OutputValue]' --output table

echo ""
echo "Pronto. A instância leva ~5-15 min para buildar e subir os contêineres."
echo "Acompanhe: aguarde o HealthCheck acima responder 'Healthy'."
