# RNF03 - Carregamento inicial

## Automacao web

Executar a partir de `src/mobile`:

```bash
npm run rnfs:lighthouse
```

O script gera o build web de producao com `expo export --platform web`, serve `dist/` localmente com gzip para arquivos texto e roda Lighthouse mobile/4G simulado contra `http://127.0.0.1:4173`.

Evidencias esperadas:

- `lighthouse-rnf03-mobile-4g-<timestamp>.json`
- `lighthouse-rnf03-mobile-4g-<timestamp>.html`
- `http-server-<timestamp>.log`

Critério: LCP <= 2500 ms, com `formFactor=mobile` e `screenEmulation.mobile=true` no relatório JSON.

Execução final registrada em 2026-06-23:

- `lighthouse-rnf03-mobile-4g-20260623T202633Z.json`
- `lighthouse-rnf03-mobile-4g-20260623T202633Z.html`
- LCP: 2222 ms
- Resultado: aprovado no critério web do RNF03.

Observação: os arquivos `lighthouse-rnf03-20260623T194958Z.*` foram gerados antes da correção do perfil e usam desktop; os arquivos `lighthouse-rnf03-mobile-4g-20260623T201111Z.*` foram gerados antes do servidor gzipado e ficam como diagnóstico. A evidência final do critério web é `lighthouse-rnf03-mobile-4g-20260623T202633Z.*`.

## Medicao mobile manual

Preencher `checklist-mobile-rnf03.md` com dispositivo, sistema operacional, largura aproximada, tempo ate exibicao de recomendacoes e caminho/link das evidencias.
