import React from 'react';
import { StyleSheet, View } from 'react-native';
import MapView, { Marker } from 'react-native-maps';
import type { NearbyTheatersMapProps } from './NearbyTheatersMap';
import { useColors } from '../../services/themeStore';

export function NearbyTheatersMap({ userLatitude, userLongitude, theaters, hasUserLocation = true }: NearbyTheatersMapProps) {
  const colors = useColors();

  return (
    <View style={[styles.mapWrapper, { borderColor: colors.surface }]}>
      <MapView
        style={styles.map}
        initialRegion={{
          latitude: userLatitude,
          longitude: userLongitude,
          latitudeDelta: 0.15,
          longitudeDelta: 0.15,
        }}
      >
        {hasUserLocation && (
          <Marker
            coordinate={{ latitude: userLatitude, longitude: userLongitude }}
            title="Voce esta aqui"
            pinColor={colors.primary}
          />
        )}

        {theaters.map((theater) => (
          <Marker
            key={theater.id}
            coordinate={{
              latitude: theater.latitude,
              longitude: theater.longitude,
            }}
            title={theater.name}
          />
        ))}
      </MapView>
    </View>
  );
}

const styles = StyleSheet.create({
  mapWrapper: { borderRadius: 16, overflow: 'hidden', borderWidth: 1 },
  map: { width: '100%', height: 280 },
});
