# Checklist RNF03 - Carregamento mobile

Critério: lista de recomendacoes exibida em ate 2 s apos abertura da tela principal.

| Data | Executor | Dispositivo/emulador | SO | Largura aprox. | Tempo medido | Evidencia | Status | Observacoes |
|---|---|---|---|---|---:|---|---|---|
| 2026-06-23 | Codex | Build web em Chrome headless com emulacao mobile | Lighthouse mobile/4G | 412 px | 2222 ms LCP | `lighthouse-rnf03-mobile-4g-20260623T202633Z.json` / `.html` | Aprovado no web | Evidencia cobre a superficie web/exportada em perfil mobile/4G com servidor local gzipado, nao o app nativo. |
| 2026-06-23 | Codex | Dispositivo/emulador nativo | Android/iOS | A definir | Nao medido | Nao gerada neste ambiente | Pendente | Requer execucao manual em dispositivo/emulador real; videos grandes devem ficar por link externo. |
