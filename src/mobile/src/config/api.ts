import { NativeModules, Platform } from 'react-native';
import Constants from 'expo-constants';

// Port where the API Gateway is exposed (see infra/docker-compose.yml).
const GATEWAY_PORT = 5050;

/**
 * In development, discovers the host (the dev machine's IP) from the same address
 * that Expo/Metro used to serve the app — that is where the local backend runs.
 * This way each person runs `npm start`, scans it in Expo Go, and the app points
 * itself to the backend on its own machine, on any Wi-Fi, with no manual IP setup.
 *
 * Works on iOS Simulator, physical iOS/Android (Expo Go) and Android emulator.
 * Explicit override (deploy/production): set EXPO_PUBLIC_API_BASE_URL.
 */
function metroHost(): string | null {
  // Most reliable source (Expo Go and dev build): hostUri = "192.168.x.x:8081".
  const fromExpo =
    Constants.expoConfig?.hostUri ??
    (Constants as any).expoGoConfig?.debuggerHost ??
    (Constants as any).manifest2?.extra?.expoGo?.debuggerHost ??
    (Constants as any).manifest?.debuggerHost ??
    (Constants as any).manifest?.hostUri ??
    null;
  if (fromExpo) {
    const host = String(fromExpo).split(':')[0];
    if (host) return host;
  }

  // Fallback: the Metro bundle URL.
  const scriptUrl: string | undefined = NativeModules?.SourceCode?.scriptURL;
  const match = scriptUrl?.match(/^https?:\/\/([^/:]+)/);
  return match ? match[1] : null;
}

function devHost(): string | null {
  let host = metroHost();
  // On the Android emulator, 'localhost'/'127.0.0.1' points to the emulator itself;
  // the host machine is reachable through the 10.0.2.2 alias.
  if (host && Platform.OS === 'android' && (host === 'localhost' || host === '127.0.0.1')) {
    host = '10.0.2.2';
  }
  return host;
}

const envUrl = (process.env.EXPO_PUBLIC_API_BASE_URL ?? '').trim();
const host = __DEV__ ? devHost() : null;

// In production builds, EXPO_PUBLIC_API_BASE_URL must be set at build time
// (e.g. EXPO_PUBLIC_API_BASE_URL=https://<aws-host>). The localhost fallback
// below only makes sense for local development.
if (!__DEV__ && !envUrl) {
  console.warn(
    '[api] EXPO_PUBLIC_API_BASE_URL is not set in a production build; ' +
      'falling back to localhost, which will not reach a remote backend.',
  );
}

export const API_BASE_URL =
  envUrl || (host ? `http://${host}:${GATEWAY_PORT}` : `http://localhost:${GATEWAY_PORT}`);
