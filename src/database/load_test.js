import http from 'k6/http';
import { check, sleep } from 'k6';

// Configuração do teste: Ramp-up simulando pico de usuários
export const options = {
  stages: [
    { duration: '30s', target: 50 },  // Sobe para 50 usuários simultâneos em 30s
    { duration: '1m', target: 50 },   // Mantém 50 usuários por 1 minuto
    { duration: '30s', target: 0 },   // Desce para 0 usuários em 30s
  ],
  thresholds: {
    http_req_duration: ['p(95)<500'], // 95% das requisições devem responder em menos de 500ms
    http_req_failed: ['rate<0.01'],   // Menos de 1% de erro
  },
};

const BASE_URL = 'http://localhost:5005'; // Ajuste para a porta da sua Database API

export default function () {
  // 1. Teste de Leitura no Postgres (Catálogo)
  let getRes = http.get(`${BASE_URL}/shows?Genre=Musical&Page=1&PageSize=10`);
  check(getRes, {
    'GET shows status 200': (r) => r.status === 200,
  });

  // 2. Teste de Escrita no MongoDB (Tracking de Interação)
  const interactionPayload = JSON.stringify({
    userId: "123e4567-e89b-12d3-a456-426614174000",
    eventId: "f3a1c2d4-0000-0000-0000-000000000001",
    type: "click", // Baseado no schema esperado para o Mongo
    timestamp: new Date().toISOString()
  });

  const params = {
    headers: { 'Content-Type': 'application/json' },
  };

  let postRes = http.post(`${BASE_URL}/interactions`, interactionPayload, params);
  check(postRes, {
    'POST interaction status 201': (r) => r.status === 201 || r.status === 202,
  });

  // Pausa curta para simular o tempo de pensamento do usuário
  sleep(1);
}