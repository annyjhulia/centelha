# Checklist RNF13 - Compatibilidade web

Superficie validada: versao web/exportada do prototipo React Native/Expo. Esta validacao nao representa um portal web MVC completo.

Fluxos: abertura, home/recomendacoes, busca, detalhe, favoritos/perfil.

| Data | Executor | Navegador | Versao | Sistema operacional | Fluxos testados | Evidencia | Status | Observacoes |
|---|---|---|---|---|---|---|---|---|
| 2026-06-23 | Codex | Chrome headless | Chromium via Lighthouse | macOS / ambiente Codex | Abertura da versao exportada | `../rnf03/lighthouse-rnf03-mobile-4g-20260623T202633Z.json` / `.html` | Parcial | Cobre carregamento em Chrome mobile emulado; nao cobre navegacao completa dos fluxos. |
| 2026-06-23 | Codex | Firefox | Nao disponivel no ambiente Codex | Nao disponivel | Nao executado | Nao gerada | Pendente | Registrar inconsistencias visuais/funcionais quando executado manualmente. |
| 2026-06-23 | Codex | Safari | Nao disponivel no ambiente Codex | Nao disponivel | Nao executado | Nao gerada | Pendente | Registrar se indisponivel no ambiente de validacao final. |
| 2026-06-23 | Codex | Edge | Nao disponivel no ambiente Codex | Nao disponivel | Nao executado | Nao gerada | Pendente | Registrar se indisponivel no ambiente de validacao final. |
