# Testes E2E do mobile (Maestro)

Fluxos **end-to-end** que exercitam o caminho real `mobile → API Gateway → serviços`
(`auth-service`, `recommendation-service` → `inference-service` → `catalog-service`),
substituindo o vídeo + *smoke test* manual citado em `docs/Projeto.md` §9.5.

Optou-se por **[Maestro](https://maestro.mobile.dev/)** em vez de Detox por ser baseado em
YAML, sem necessidade de `npm install` no projeto mobile (que, neste repositório, só roda no
ambiente Windows/PowerShell) — o binário do Maestro é externo e dirige o emulador/dispositivo.

## Pré-requisitos

1. **Backend no ar**, com o Gateway acessível:
   ```bash
   docker compose -f infra/docker-compose.yml up -d
   ```
2. **App instalado** num emulador/dispositivo, apontando para o Gateway. Em build de
   desenvolvimento, defina o host do Gateway antes de subir o app:
   ```bash
   # src/mobile (no ambiente Windows/PowerShell do mobile)
   EXPO_PUBLIC_API_BASE_URL=http://<host-do-gateway>:5050 npm run android   # ou run:ios
   ```
3. **Maestro CLI** instalado: `curl -Ls "https://get.maestro.mobile.dev" | bash`
4. **Usuário de teste** existente no Supabase Auth com as credenciais usadas no fluxo
   (`E2E_EMAIL` / `E2E_PASSWORD`), ou ajuste-as via `-e`.

## Execução

```bash
# appId padrão = com.anonymous.mobile (dev build). Para Expo Go use host.exp.Exponent.
maestro test src/mobile/.maestro/flows/recommendation_e2e.yaml

# Sobrescrevendo credenciais/appId:
maestro test \
  -e APP_ID=com.anonymous.mobile \
  -e E2E_EMAIL=meu@user.test \
  -e E2E_PASSWORD='minhaSenha' \
  src/mobile/.maestro/flows/recommendation_e2e.yaml
```

Uma execução **verde** prova, de ponta a ponta, que o login e a cadeia de recomendação
respondem através do Gateway — fechando o eixo documento ↔ código ↔ sistema.

## Robustez (opcional)

O fluxo seleciona elementos por texto visível (`"Entrar →"`, `"Recomendados para você"`).
Para deixá-lo imune a mudanças de cópia, adicione `testID` aos componentes-chave
(`LoginScreen`, `RecommendationCard`) e troque os seletores por `id:` no YAML.

## Integração contínua

Para promover este E2E a *gate* automatizado (em vez de manual), rode-o num *job* com
emulador Android (ex.: `maestro test` após subir a stack e instalar o APK). Isso também
retira o RNF03 mobile do escopo manual, podendo medir o tempo até a lista de recomendações.
