import React, { useMemo } from 'react';
import { StyleSheet, Text, View } from 'react-native';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = {
  label: string;
  variant?: 'solid' | 'outline';
};

export function InfoChip({ label, variant = 'outline' }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const isSolid = variant === 'solid';

  return (
    <View style={[styles.chip, isSolid && styles.chipSolid]}>
      <Text style={[styles.text, isSolid && styles.textSolid]}>{label}</Text>
    </View>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    chip: { minHeight: 36, borderRadius: 20, borderWidth: 1, borderColor: c.border, backgroundColor: 'transparent', paddingHorizontal: 18, alignItems: 'center', justifyContent: 'center' },
    chipSolid: { backgroundColor: c.text, borderColor: c.text },
    text: { color: c.text, fontSize: 14, fontWeight: '700' },
    textSolid: { color: c.background },
  });
}
