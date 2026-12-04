/**
 * favoritesStore.ts
 * Store in-memory de favoritos — compartilhado entre todas as telas.
 * Stores the full ShowSummary for display on the favorites screen
 * without needing extra API calls.
 *
 * Telemetria: o toggle dispara um evento "favorite" no tracking. Centralizar
 * aqui captura TODOS os pontos do app que favoritam/desfavoritam (tela de
 * detalhes, tela de favoritos, eventuais futuros), sem precisar instrumentar
 * cada call site.
 */

import type { ShowSummary } from '../models/show';
import { trackingClient } from './api/trackingClient';

const favoritesMap = new Map<string, ShowSummary>();
const listeners = new Set<() => void>();

function notify() {
  listeners.forEach((l) => l());
}

export const favoritesStore = {
  toggle(show: ShowSummary): void {
    const wasFavorite = favoritesMap.has(show.id);
    if (wasFavorite) {
      favoritesMap.delete(show.id);
    } else {
      favoritesMap.set(show.id, show);
    }
    // fire-and-forget; novo estado = !antigo
    trackingClient.favorite(show.id, !wasFavorite);
    notify();
  },

  has(id: string): boolean {
    return favoritesMap.has(id);
  },

  getAll(): ShowSummary[] {
    return Array.from(favoritesMap.values());
  },

  subscribe(listener: () => void): () => void {
    listeners.add(listener);
    return () => listeners.delete(listener);
  },
};
