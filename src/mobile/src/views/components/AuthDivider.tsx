import React, { useMemo } from 'react';
import { StyleSheet, Text, View } from 'react-native';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

export function AuthDivider() {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  return (
    <View style={styles.wrapper}>
      <View style={styles.line} />
      <Text style={styles.text}>ou</Text>
      <View style={styles.line} />
    </View>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    wrapper: { flexDirection: 'row', alignItems: 'center', gap: 18, marginVertical: 24 },
    line: { flex: 1, height: 1, backgroundColor: c.border, opacity: 0.55 },
    text: { color: c.muted, fontSize: 17, fontWeight: '700' },
  });
}
