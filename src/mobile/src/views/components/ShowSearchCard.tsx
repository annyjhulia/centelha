import React, { useMemo } from 'react';
import { Image, StyleSheet, Text, TouchableOpacity, View } from 'react-native';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';
import type { ShowSummary } from '../../models/show';

type Props = {
  show: ShowSummary;
  onPress?: () => void;
};

export function ShowSearchCard({ show, onPress }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  return (
    <TouchableOpacity
      style={styles.card}
      activeOpacity={0.85}
      onPress={onPress}
    >
      <Image source={show.coverImage} style={styles.image} resizeMode="cover" />

      <View style={styles.content}>
        <View style={styles.badge}>
          <Text style={styles.badgeText}>{show.category.toUpperCase()}</Text>
        </View>

        <Text style={styles.title} numberOfLines={2}>
          {show.title}
        </Text>

        <View style={styles.ratingRow}>
          <Text style={styles.star}>★</Text>
          <Text style={styles.ratingText}>{show.rating.toFixed(1)}</Text>
          <Text style={styles.price}>{show.priceFrom}</Text>
        </View>

        <View style={styles.moreRow}>
          <Text style={styles.moreText}>Ver mais →</Text>
        </View>
      </View>
    </TouchableOpacity>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    card: { flexDirection: 'row', backgroundColor: c.surface, borderRadius: 12, overflow: 'hidden', marginBottom: 12 },
    image: { width: 110, height: 130, backgroundColor: c.surfaceSoft },
    content: { flex: 1, paddingHorizontal: 14, paddingVertical: 12, justifyContent: 'space-between' },
    badge: { alignSelf: 'flex-start', backgroundColor: 'rgba(47, 128, 237, 0.18)', paddingHorizontal: 10, paddingVertical: 3, borderRadius: 6, marginBottom: 6 },
    badgeText: { color: c.primary, fontSize: 11, fontWeight: '800', letterSpacing: 0.5 },
    title: { color: c.text, fontSize: 16, fontWeight: '800', flexShrink: 1, marginBottom: 6 },
    ratingRow: { flexDirection: 'row', alignItems: 'center', gap: 4, marginBottom: 8 },
    star: { color: '#F5C518', fontSize: 13 },
    ratingText: { color: c.text, fontSize: 13, fontWeight: '700' },
    price: { color: c.muted, fontSize: 12, flex: 1 },
    moreRow: { alignItems: 'flex-end' },
    moreText: { color: c.primary, fontSize: 13, fontWeight: '700' },
  });
}
