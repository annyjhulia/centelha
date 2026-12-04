import React from 'react';
import { StyleSheet, Text, View } from 'react-native';
import type { NearbyTheatersMapProps } from './NearbyTheatersMap';
import { useColors } from '../../services/themeStore';

export function NearbyTheatersMap({ userLatitude, userLongitude, theaters, hasUserLocation = true }: NearbyTheatersMapProps) {
  const colors = useColors();
  const nearest = theaters.slice(0, 3);

  return (
    <View style={[styles.wrapper, { borderColor: colors.surface, backgroundColor: colors.surface }]}>
      <Text style={[styles.title, { color: colors.text }]}>Teatros perto de voce</Text>
      <Text style={[styles.coords, { color: colors.muted }]}>
        {hasUserLocation && Number.isFinite(userLatitude) && Number.isFinite(userLongitude)
          ? `Referencia: ${userLatitude.toFixed(4)}, ${userLongitude.toFixed(4)}`
          : 'Localizacao nao disponivel'}
      </Text>
      {nearest.length > 0 ? (
        nearest.map((theater) => (
          <View key={theater.id} style={[styles.row, { borderColor: colors.border }]}>
            <Text style={[styles.name, { color: colors.text }]}>{theater.name}</Text>
            <Text style={[styles.distance, { color: colors.muted }]}>
              {theater.distanceKm.toFixed(1)} km
            </Text>
          </View>
        ))
      ) : (
        <Text style={[styles.empty, { color: colors.muted }]}>Nenhum teatro proximo encontrado.</Text>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  wrapper: {
    borderRadius: 16,
    borderWidth: 1,
    minHeight: 220,
    padding: 18,
    justifyContent: 'center',
  },
  title: { fontSize: 16, fontWeight: '800', marginBottom: 6 },
  coords: { fontSize: 12, marginBottom: 14 },
  row: { borderTopWidth: 1, paddingVertical: 10 },
  name: { fontSize: 14, fontWeight: '700' },
  distance: { fontSize: 12, marginTop: 2 },
  empty: { fontSize: 13 },
});
