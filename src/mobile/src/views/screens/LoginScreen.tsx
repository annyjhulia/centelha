import React, { useMemo } from 'react';
import {
  KeyboardAvoidingView,
  Platform,
  SafeAreaView,
  ScrollView,
  StyleSheet,
  Text,
  TouchableOpacity,
  View,
} from 'react-native';
import type { NativeStackScreenProps } from '@react-navigation/native-stack';
import type { AuthStackParamList } from '../../navigation/AuthNavigator';
import { AuthInput } from '../components/AuthInput';
import { PrimaryButton } from '../components/PrimaryButton';
import { AuthDivider } from '../components/AuthDivider';
import { useLoginViewModel } from '../../view-models/useLoginViewModel';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = NativeStackScreenProps<AuthStackParamList, 'Login'>;

export function LoginScreen({ navigation }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const {
    email,
    password,
    setEmail,
    setPassword,
    isPasswordVisible,
    togglePasswordVisibility,
    error,
    loading,
    handleLogin,
    handleGoogleLogin,
  } = useLoginViewModel({
    onSuccess: () => navigation.replace('Home'),
  });

  return (
    <SafeAreaView style={styles.safeArea}>
      <KeyboardAvoidingView style={styles.keyboard} behavior={Platform.OS === 'ios' ? 'padding' : undefined}>
        <ScrollView contentContainerStyle={styles.container} keyboardShouldPersistTaps="handled" showsVerticalScrollIndicator={false}>
          <View style={styles.logoWrapper}>
            <View style={styles.logoBox}>
              <Text style={styles.logoLetter}>A</Text>
            </View>
            <Text style={styles.brand}>Aventura<Text style={styles.brandDot}>.</Text></Text>
          </View>

          <View style={styles.header}>
            <Text style={styles.title}>Bem-vindo de volta</Text>
            <Text style={styles.subtitle}>Entre para descobrir espetáculos</Text>
          </View>

          <View style={styles.form}>
            <AuthInput label="E-MAIL" placeholder="seu@email.com" value={email} onChangeText={setEmail} keyboardType="email-address" autoCapitalize="none" />
            <AuthInput label="SENHA" placeholder="••••••••" value={password} onChangeText={setPassword} secureTextEntry={!isPasswordVisible} rightText={isPasswordVisible ? '🙈' : '👁'} onPressRight={togglePasswordVisibility} />
            <TouchableOpacity style={styles.forgotWrapper}>
              <Text style={styles.link}>Esqueci minha senha?</Text>
            </TouchableOpacity>
            {error ? <Text style={styles.error}>{error}</Text> : null}
            <PrimaryButton title="Entrar →" onPress={handleLogin} loading={loading} />
            <AuthDivider />
            <TouchableOpacity style={styles.googleButton} activeOpacity={0.8} onPress={handleGoogleLogin}>
              <Text style={styles.googleIcon}>G</Text>
              <Text style={styles.googleText}>Continuar com Google</Text>
            </TouchableOpacity>
          </View>

          <View style={styles.footer}>
            <Text style={styles.footerText}>Não tem conta? </Text>

            <TouchableOpacity onPress={() => navigation.replace('Register')}>
              <Text style={styles.footerLink}>Cadastre-se</Text>
            </TouchableOpacity>
          </View>
        </ScrollView>
      </KeyboardAvoidingView>
    </SafeAreaView>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    safeArea: { flex: 1, backgroundColor: c.background },
    keyboard: { flex: 1 },
    container: { flexGrow: 1, paddingHorizontal: 26, paddingTop: 86, paddingBottom: 32 },
    logoWrapper: { alignItems: 'center', marginBottom: 72 },
    logoBox: { width: 56, height: 56, borderRadius: 14, borderWidth: 1, borderColor: c.border, backgroundColor: c.surface, alignItems: 'center', justifyContent: 'center', marginBottom: 28 },
    logoLetter: { color: c.text, fontSize: 28, fontFamily: Platform.OS === 'ios' ? 'Georgia' : 'serif' },
    brand: { color: c.text, fontSize: 34, fontFamily: Platform.OS === 'ios' ? 'Georgia' : 'serif', letterSpacing: 0.4 },
    brandDot: { color: c.primary },
    header: { marginBottom: 44 },
    title: { color: c.text, fontSize: 28, fontWeight: '800', letterSpacing: 1.2, marginBottom: 14 },
    subtitle: { color: c.muted, fontSize: 17, fontWeight: '500' },
    form: { gap: 20 },
    forgotWrapper: { alignSelf: 'flex-end', marginTop: -8 },
    link: { color: c.primary, fontSize: 16, fontWeight: '700' },
    error: { color: c.error, fontSize: 14, fontWeight: '600' },
    googleButton: { height: 58, borderRadius: 12, borderWidth: 1, borderColor: c.border, backgroundColor: c.surface, flexDirection: 'row', alignItems: 'center', justifyContent: 'center', gap: 18 },
    googleIcon: { color: c.text, fontSize: 26, fontWeight: '800' },
    googleText: { color: c.text, fontSize: 18, fontWeight: '800', letterSpacing: 0.5 },
    footer: { marginTop: 'auto', paddingTop: 80, flexDirection: 'row', justifyContent: 'center', alignItems: 'center' },
    footerText: { color: c.muted, fontSize: 16, fontWeight: '600' },
    footerLink: { color: c.primary, fontSize: 16, fontWeight: '800', textDecorationLine: 'underline' },
  });
}
