import React, { useMemo } from 'react';
import { StyleSheet, Text, View } from 'react-native';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type StarRatingSize = 'sm' | 'lg';

type Props = {
  rating: number;
  ratingCount?: number;
  size?: StarRatingSize;
};

const TOTAL_STARS = 5;
const STAR_FULL = '★';
const STAR_EMPTY = '☆';

export function StarRating({ rating, ratingCount, size = 'lg' }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const rounded = Math.round(rating);
  const stars = Array.from({ length: TOTAL_STARS }, (_, index) =>
    index < rounded ? STAR_FULL : STAR_EMPTY,
  );

  const isLg = size === 'lg';

  return (
    <View style={[styles.wrapper, isLg ? styles.wrapperLg : styles.wrapperSm]}>
      <Text style={[styles.stars, isLg ? styles.starsLg : styles.starsSm]}>
        {stars.join(' ')}
      </Text>
      {ratingCount !== undefined && (
        <Text style={[styles.count, isLg ? styles.countLg : styles.countSm]}>
          ({ratingCount} avaliações)
        </Text>
      )}
    </View>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    wrapper: { flexDirection: 'row', alignItems: 'center' },
    wrapperLg: { gap: 10 },
    wrapperSm: { gap: 8 },
    stars: { color: '#F5C518' },
    starsLg: { fontSize: 18, letterSpacing: 2 },
    starsSm: { fontSize: 14, letterSpacing: 1 },
    count: { color: c.muted, fontWeight: '600' },
    countLg: { fontSize: 14 },
    countSm: { fontSize: 13 },
  });
}
