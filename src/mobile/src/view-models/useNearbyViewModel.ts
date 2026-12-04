/**
 * useNearbyViewModel.ts
 * ViewModel responsible for capturing the user location
 * and providing the data for the nearby theaters map.
 */

import { useState, useEffect } from 'react';
import * as Location from 'expo-location';
import { getNearbyTheaters } from '../services/api/nearbyClient';

export interface NearbyTheater {
  id: string;
  name: string;
  address: string;
  latitude: number;
  longitude: number;
  distanceKm: number;
  formattedAddress: string;
}

export interface NearbyUIState {
  isLoading: boolean;
  userLatitude: number;
  userLongitude: number;
  theaters: NearbyTheater[];
  hasUserLocation: boolean;
  locationMessage?: string;
  error?: string;
}

// Default coordinate (center of RJ) used when permission is denied
const DEFAULT_COORDS = { latitude: -22.9068, longitude: -43.1729 };
const DEFAULT_RADIUS_KM = 50;

export function useNearbyViewModel(): NearbyUIState {
  const [uiState, setUiState] = useState<NearbyUIState>({
    isLoading: true,
    userLatitude: DEFAULT_COORDS.latitude,
    userLongitude: DEFAULT_COORDS.longitude,
    theaters: [],
    hasUserLocation: false,
  });

  useEffect(() => {
    (async () => {
      let coords = DEFAULT_COORDS;
      let hasUserLocation = false;

      try {
        const { status } = await Location.requestForegroundPermissionsAsync();
        if (status === 'granted') {
          const location = await Location.getCurrentPositionAsync({});
          coords = {
            latitude: location.coords.latitude,
            longitude: location.coords.longitude,
          };
          hasUserLocation = true;
        }

        const theaters = await getNearbyTheaters(
          coords.latitude,
          coords.longitude,
          DEFAULT_RADIUS_KM,
        );

        setUiState({
          isLoading: false,
          userLatitude: coords.latitude,
          userLongitude: coords.longitude,
          theaters,
          hasUserLocation,
          locationMessage: hasUserLocation
            ? undefined
            : 'Localizacao nao permitida. Mostrando teatros proximos ao centro do Rio de Janeiro.',
        });
      } catch (error) {
        const details = error instanceof Error ? error.message : 'erro desconhecido';
        setUiState({
          isLoading: false,
          userLatitude: coords.latitude,
          userLongitude: coords.longitude,
          theaters: [],
          hasUserLocation,
          locationMessage: hasUserLocation
            ? undefined
            : 'Localizacao nao permitida. Mostrando teatros proximos ao centro do Rio de Janeiro.',
          error: __DEV__
            ? `Nao foi possivel carregar teatros proximos agora. ${details}`
            : 'Nao foi possivel carregar teatros proximos agora.',
        });
      }
    })();
  }, []);

  return uiState;
}
