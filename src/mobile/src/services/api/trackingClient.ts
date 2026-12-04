/**
 * Cliente do Tracking Service. Encaminha eventos comportamentais para
 * `POST /tracking/interactions` via o API Gateway.
 *
 * Fundamental principle (issue: "without interrupting navigation on failure"):
 *   FIRE-AND-FORGET. Every call is resilient — network errors, 401, 5xx, timeout
 *   are silently swallowed and logged via console.warn in development.
 *   NO promise thrown by this module may break the UI.
 */

import { endpoint } from './apiConfig';
import { tokenStorage } from '../storage/tokenStorage';
import { getSessionId } from './sessionId';

// ─── Contrato dos eventos ────────────────────────────────────────────────────
// Tipos discriminados por `type` — a TS impede chamar o evento errado com o campo
// errado (ex.: dwell sem durationMs, search sem searchTerm). Espelham a taxonomia
// do tracking-service (taxonomia em InteractionValidator.cs).

export type TrackingEvent =
  | { type: 'view'; eventId: string }
  | { type: 'click'; eventId: string; fromScreen?: string; toScreen?: string }
  | { type: 'dwell'; eventId: string; durationMs: number }
  | { type: 'favorite'; eventId: string; value: boolean }
  | { type: 'buyLink'; eventId: string }
  | { type: 'search'; searchTerm: string };

// ─── Cliente ─────────────────────────────────────────────────────────────────

const TRACKING_PATH = 'tracking/interactions';
const REQUEST_TIMEOUT_MS = 4000;

async function postEvent(event: TrackingEvent): Promise<void> {
  const url = endpoint(TRACKING_PATH);
  const token = tokenStorage.getAccessToken();

  const headers: Record<string, string> = { 'Content-Type': 'application/json' };
  if (token) headers.Authorization = `Bearer ${token}`;

  const body = JSON.stringify({ ...event, sessionId: getSessionId() });

  // Own timeout: AbortController so the request does not hang navigation if
  // the backend is slow. fire-and-forget requires memory to be freed early.
  const controller = new AbortController();
  const timer = setTimeout(() => controller.abort(), REQUEST_TIMEOUT_MS);

  try {
    await fetch(url, {
      method: 'POST',
      headers,
      body,
      signal: controller.signal,
    });
    // We do not inspect response.ok — fully fire-and-forget. 401/4xx/5xx will be
    // discovered through the backend logs, not the app UI.
  } catch (error) {
    if (__DEV__) {
      // Dev only: helps debugging. In production, absolute silence.
      // eslint-disable-next-line no-console
      console.warn('[tracking] falha ignorada:', (error as Error)?.message ?? error);
    }
  } finally {
    clearTimeout(timer);
  }
}

/**
 * Dispara o evento sem aguardar — qualquer caller pode chamar sem await e a
 * navigation continues immediately. Even if you await it by mistake, the function
 * nunca rejeita (try/catch interno garante).
 */
export function track(event: TrackingEvent): void {
  // void makes it explicit that the promise is discarded on purpose.
  void postEvent(event);
}

// ─── Helpers tipados ─────────────────────────────────────────────────────────
// Sugar for the call sites — so nobody forgets the `type` or builds a wrong payload.

export const trackingClient = {
  view(eventId: string): void {
    track({ type: 'view', eventId });
  },

  click(eventId: string, fromScreen?: string, toScreen?: string): void {
    track({ type: 'click', eventId, fromScreen, toScreen });
  },

  dwell(eventId: string, durationMs: number): void {
    if (durationMs <= 0) return;
    track({ type: 'dwell', eventId, durationMs });
  },

  favorite(eventId: string, value: boolean): void {
    track({ type: 'favorite', eventId, value });
  },

  buyLink(eventId: string): void {
    track({ type: 'buyLink', eventId });
  },

  search(searchTerm: string): void {
    const trimmed = searchTerm.trim();
    if (trimmed.length === 0) return;
    track({ type: 'search', searchTerm: trimmed });
  },
};
