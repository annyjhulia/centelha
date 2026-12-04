# Aplicativo Mobile - Portal Aventura

Aplicativo React Native com Expo para navegação, autenticação, busca, favoritos,
perfil e recomendações de espetáculos do Portal Aventura.

## Pré-requisitos

- Node.js 20+
- npm
- Expo Go ou emulador Android/iOS
- Backend do Portal Aventura em execução

## Execução local

Na raiz do repositório, suba a stack de backend conforme o
[Manual de instalação](../../docs/Manual-instalacao.md). Depois execute:

```bash
cd src/mobile
npm install
npm start
```

Em desenvolvimento com Expo Go, o app tenta descobrir automaticamente o IP da
máquina que está rodando o Metro e usa a porta `5050` do API Gateway.

Para apontar o app para um ambiente implantado, defina a URL pública do gateway:

```bash
EXPO_PUBLIC_API_BASE_URL=https://<dominio-ou-ip-publico-do-gateway> npm start
```

## Testes

```bash
cd src/mobile
npm test
```

As demais instruções de configuração ficam centralizadas em
[docs/Manual-instalacao.md](../../docs/Manual-instalacao.md).
