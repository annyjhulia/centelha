import React, { useMemo } from 'react';
import {
  KeyboardTypeOptions,
  StyleSheet,
  Text,
  TextInput,
  TextInputProps,
  TouchableOpacity,
  View,
} from 'react-native';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = {
  label: string;
  value: string;
  onChangeText: (text: string) => void;
  placeholder?: string;
  secureTextEntry?: boolean;
  keyboardType?: KeyboardTypeOptions;
  autoCapitalize?: TextInputProps['autoCapitalize'];
  rightText?: string;
  onPressRight?: () => void;
};

export function AuthInput({
  label,
  value,
  onChangeText,
  placeholder,
  secureTextEntry = false,
  keyboardType = 'default',
  autoCapitalize = 'sentences',
  rightText,
  onPressRight,
}: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  return (
    <View style={styles.wrapper}>
      <View style={styles.labelWrapper}>
        <Text style={styles.label}>{label}</Text>
      </View>

      <View style={styles.inputWrapper}>
        <TextInput
          value={value}
          onChangeText={onChangeText}
          placeholder={placeholder}
          placeholderTextColor={secureTextEntry ? colors.text : colors.placeholder}
          secureTextEntry={secureTextEntry}
          keyboardType={keyboardType}
          autoCapitalize={autoCapitalize}
          style={styles.input}
          selectionColor={colors.text}
          keyboardAppearance="dark"
          autoCorrect={false}
        />

        {rightText ? (
          <TouchableOpacity
            onPress={onPressRight}
            disabled={!onPressRight}
            activeOpacity={0.7}
          >
            <Text style={styles.rightText}>{rightText}</Text>
          </TouchableOpacity>
        ) : null}
      </View>
    </View>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    wrapper: { position: 'relative' },
    labelWrapper: { position: 'absolute', top: -11, left: 18, zIndex: 2, backgroundColor: c.background, paddingHorizontal: 6 },
    label: { color: c.muted, fontSize: 13, fontWeight: '800', letterSpacing: 2 },
    inputWrapper: { height: 62, borderRadius: 12, borderWidth: 1, borderColor: c.border, backgroundColor: c.surface, paddingHorizontal: 18, flexDirection: 'row', alignItems: 'center' },
    input: { flex: 1, color: c.text, fontSize: 19, fontWeight: '600', paddingVertical: 0 },
    rightText: { color: c.muted, fontSize: 22, marginLeft: 12 },
  });
}
