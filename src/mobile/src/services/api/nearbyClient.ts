import { endpoint } from './apiConfig';
import { tokenStorage } from '../storage/tokenStorage';

export interface NearbyTheaterResponse {
  id: string;
  name: string;
  address: string;
  latitude: number;
  longitude: number;
  distanceKm: number;
  formattedAddress: string;
}

export async function getNearbyTheaters(
  latitude: number,
  longitude: number,
  radiusKm = 50,
): Promise<NearbyTheaterResponse[]> {
  const params = new URLSearchParams({
    lat: String(latitude),
    lng: String(longitude),
    radiusKm: String(radiusKm),
  });

  const token = tokenStorage.getAccessToken();
  const headers: Record<string, string> = {};
  if (token) headers.Authorization = `Bearer ${token}`;

  const url = endpoint(`api/nearby?${params.toString()}`);

  if (__DEV__) {
    console.log('[nearby] GET', url, token ? 'with token' : 'without token');
  }

  let response: Response;
  try {
    response = await fetch(url, { headers });
  } catch (error) {
    const message = error instanceof Error ? error.message : 'network error';
    throw new Error(`Nearby request failed: ${message}. URL: ${url}`);
  }

  if (!response.ok) {
    throw new Error(`Nearby request failed with status ${response.status}. URL: ${url}`);
  }

  return response.json() as Promise<NearbyTheaterResponse[]>;
}
