# RNF08 - Auditabilidade observavel

Esta validacao cobre a rastreabilidade das interacoes comportamentais implementadas no sistema atual.

Evidencias automatizadas esperadas:

- Ausencia de endpoints `PUT`, `PATCH` e `DELETE` em `InteractionsController`.
- Contrato de `IInteractionRepository` limitado a insercao e leitura/exportacao.
- Documento persistido com campos esperados (`userId`, `type`, `createdAt`, `sessionId/eventId` quando aplicavel).
- Indice TTL de 180 dias para `createdAt`.
- Tracking service encaminhando usuario pseudonimizado.

Ressalva: esta evidencia nao caracteriza auditoria administrativa completa com ator, acao e resultado para operacoes gerenciais.
