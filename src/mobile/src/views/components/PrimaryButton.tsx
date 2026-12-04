import React, { useMemo } from 'react';
import {
  ActivityIndicator,
  StyleSheet,
  Text,
  TouchableOpacity,
} from 'react-native';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = {
  title: string;
  onPress: () => void;
  loading?: boolean;
};

export function PrimaryButton({ title, onPress, loading = false }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  return (
    <TouchableOpacity
      style={styles.button}
      activeOpacity={0.85}
      onPress={onPress}
      disabled={loading}
    >
      {loading ? (
        <ActivityIndicator color={colors.background} />
      ) : (
        <Text style={styles.text}>{title}</Text>
      )}
    </TouchableOpacity>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    button: { height: 62, borderRadius: 12, backgroundColor: c.text, alignItems: 'center', justifyContent: 'center' },
    text: { color: c.background, fontSize: 20, fontWeight: '800', letterSpacing: 0.4 },
  });
}
