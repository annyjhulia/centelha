import React, { useMemo } from 'react';
import { Image, StyleSheet, Text, TouchableOpacity, View } from 'react-native';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';
import type { ShowSummary } from '../../models/show';

type Props = {
  show: ShowSummary;
  onPress?: () => void;
};

export function RecommendationCard({ show, onPress }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  return (
    <TouchableOpacity
      style={styles.wrapper}
      activeOpacity={0.85}
      onPress={onPress}
    >
      <Image
        source={show.coverImage}
        style={styles.image}
        resizeMode="cover"
      />

      <Text style={styles.title} numberOfLines={2}>
        {show.title}
      </Text>

      <View style={styles.tag}>
        <Text style={styles.tagText}>{show.category}</Text>
      </View>
    </TouchableOpacity>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    wrapper: { width: 110, marginRight: 14 },
    image: { width: '100%', height: 130, borderRadius: 10, backgroundColor: c.surface, marginBottom: 10 },
    title: { color: c.text, fontSize: 14, fontWeight: '700', marginBottom: 6 },
    tag: { alignSelf: 'flex-start', backgroundColor: 'rgba(47, 128, 237, 0.18)', paddingHorizontal: 10, paddingVertical: 3, borderRadius: 6 },
    tagText: { color: c.primary, fontSize: 11, fontWeight: '700' },
  });
}
