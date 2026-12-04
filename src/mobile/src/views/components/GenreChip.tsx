import React, { useMemo } from 'react';
import { StyleSheet, Text, TouchableOpacity } from 'react-native';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = {
  label: string;
  selected: boolean;
  onPress: () => void;
};

export function GenreChip({ label, selected, onPress }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  return (
    <TouchableOpacity
      style={[styles.chip, selected && styles.chipSelected]}
      onPress={onPress}
      activeOpacity={0.8}
    >
      <Text style={[styles.text, selected && styles.textSelected]}>
        {label}
      </Text>
    </TouchableOpacity>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    chip: { minWidth: 92, height: 42, borderRadius: 22, borderWidth: 1, borderColor: c.border, backgroundColor: c.background, alignItems: 'center', justifyContent: 'center', paddingHorizontal: 18 },
    chipSelected: { backgroundColor: c.text, borderColor: c.text },
    text: { color: c.muted, fontSize: 16, fontWeight: '800', letterSpacing: 0.7 },
    textSelected: { color: c.background },
  });
}
