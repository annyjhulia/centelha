import type { ComponentType } from 'react';
import type { NearbyTheater } from '../../view-models/useNearbyViewModel';

export type NearbyTheatersMapProps = {
  userLatitude: number;
  userLongitude: number;
  theaters: NearbyTheater[];
  hasUserLocation?: boolean;
};

export const NearbyTheatersMap: ComponentType<NearbyTheatersMapProps>;
