import React, { useMemo } from 'react';
import {
  Image,
  ImageSourcePropType,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = {
  icon: string | ImageSourcePropType;
  label: string;
};

export function ShowDetailItem({ icon, label }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  return (
    <View style={styles.wrapper}>
      {typeof icon === 'string' ? (
        <Text style={styles.iconEmoji}>{icon}</Text>
      ) : (
        <Image
          source={icon}
          style={styles.iconImage}
          resizeMode="contain"
        />
      )}

      <Text style={styles.label}>{label}</Text>
    </View>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    wrapper: { flex: 1, alignItems: 'center', justifyContent: 'flex-start', paddingHorizontal: 6, gap: 8 },
    iconEmoji: { fontSize: 20, color: c.text },
    iconImage: { width: 22, height: 22, tintColor: c.text },
    label: { color: c.muted, fontSize: 13, fontWeight: '600', textAlign: 'center' },
  });
}
