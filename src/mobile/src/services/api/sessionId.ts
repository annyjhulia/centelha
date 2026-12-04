/**
 * Identifier of the current app usage session — groups correlated events for the
 * recommendation pipeline (Architecture §1: "sessionId groups events of the same
 * session"). Generated once on the first call and kept while the module
 * JS estiver vivo (sobrevive a re-renders, reseta no reload do bundle).
 *
 * It is not cryptographically strong — it is just a short opaque identifier, which is enough
 * for server-side correlation; nothing sensitive travels through it.
 */

let currentSessionId: string | null = null;

function generate(): string {
  // 12 pseudo-random bytes in hex → enough to avoid collisions over the app lifetime.
  const bytes = new Uint8Array(12);
  // Math.random is OK here: it is not a secret, it is just correlation.
  for (let i = 0; i < bytes.length; i++) bytes[i] = Math.floor(Math.random() * 256);
  const hex = Array.from(bytes, (b) => b.toString(16).padStart(2, '0')).join('');
  return `sess_${hex}`;
}

export function getSessionId(): string {
  if (currentSessionId === null) currentSessionId = generate();
  return currentSessionId;
}

/** Resets the id — call on logout/login so sessions of different users are not tied together. */
export function resetSessionId(): void {
  currentSessionId = null;
}
