import React, { useMemo } from 'react';
import {
  Alert,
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
import { GenreChip } from '../components/GenreChip';
import { AuthDivider } from '../components/AuthDivider';
import { useRegisterViewModel } from '../../view-models/useRegisterViewModel';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = NativeStackScreenProps<AuthStackParamList, 'Register'>;

export function RegisterScreen({ navigation }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const {
    fullName,
    email,
    password,
    confirmPassword,
    selectedGenres,
    acceptedTerms,
    error,
    loading,
    setFullName,
    setEmail,
    setPassword,
    setConfirmPassword,
    toggleGenre,
    toggleAcceptedTerms,
    handleRegister,
    handleGoogleRegister,
  } = useRegisterViewModel({
    onSuccess: () => navigation.replace('Home'),
    onEmailConfirmationRequired: (message) => {
      Alert.alert('Confirme seu e-mail', message, [
        {
          text: 'Entendi',
          onPress: () => navigation.replace('Login'),
        },
      ]);
    },
  });

  const genres = ['Musical', 'Infantil', 'Dança', 'Drama', 'Ópera', 'Circo'];

  return (
    <SafeAreaView style={styles.safeArea}>
      <KeyboardAvoidingView
        style={styles.keyboard}
        behavior={Platform.OS === 'ios' ? 'padding' : undefined}
      >
        <ScrollView
          contentContainerStyle={styles.container}
          keyboardShouldPersistTaps="handled"
          showsVerticalScrollIndicator={false}
        >
          <View style={styles.topBar}>
            <TouchableOpacity
              style={styles.backButton}
              onPress={() => navigation.replace('Login')}
              activeOpacity={0.7}
            >
              <Text style={styles.backText}>←</Text>
            </TouchableOpacity>

            <Text style={styles.screenTitle}>Criar conta</Text>

            <View style={styles.backButtonPlaceholder} />
          </View>

          <View style={styles.form}>
            <AuthInput
              label="NOME COMPLETO"
              placeholder="Alexandre Silva"
              value={fullName}
              onChangeText={setFullName}
            />

            <AuthInput
              label="E-MAIL"
              placeholder="alexandre@exemplo.com"
              value={email}
              onChangeText={setEmail}
              keyboardType="email-address"
              autoCapitalize="none"
            />

            <AuthInput
              label="SENHA"
              placeholder="••••••••••••"
              value={password}
              onChangeText={setPassword}
              secureTextEntry
              rightText="🔒"
            />

            <AuthInput
              label="CONFIRMAR SENHA"
              placeholder="••••••••••••"
              value={confirmPassword}
              onChangeText={setConfirmPassword}
              secureTextEntry
            />
          </View>

          <View style={styles.preferences}>
            <Text style={styles.preferencesTitle}>O que você curte?</Text>
            <Text style={styles.preferencesSubtitle}>
              Personalize suas recomendações
            </Text>

            <View style={styles.chipsWrapper}>
              {genres.map((genre) => (
                <GenreChip
                  key={genre}
                  label={genre}
                  selected={selectedGenres.includes(genre)}
                  onPress={() => toggleGenre(genre)}
                />
              ))}
            </View>
          </View>

          
          <View style={styles.termsWrapper}>
            <TouchableOpacity
              style={[
                styles.checkbox,
                acceptedTerms && styles.checkboxSelected,
              ]}
              onPress={toggleAcceptedTerms}
              activeOpacity={0.8}
            >
              {acceptedTerms ? <Text style={styles.check}>✓</Text> : null}
            </TouchableOpacity>

            <Text style={styles.termsText}>
              Concordo com os{' '}
              <Text style={styles.termsLink}>Termos</Text>
              {' '}de Uso e Privacidade
            </Text>
          </View>

          {error ? <Text style={styles.error}>{error}</Text> : null}

          <PrimaryButton
            title="Criar minha conta"
            onPress={handleRegister}
            loading={loading}
          />

          <AuthDivider />

          <TouchableOpacity
            style={styles.googleButton}
            activeOpacity={0.8}
            onPress={handleGoogleRegister}
            disabled={loading}
          >
            <Text style={styles.googleIcon}>G</Text>
            <Text style={styles.googleText}>Continuar com Google</Text>
          </TouchableOpacity>
        </ScrollView>
      </KeyboardAvoidingView>
    </SafeAreaView>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    safeArea: { flex: 1, backgroundColor: c.background },
    keyboard: { flex: 1 },
    container: { flexGrow: 1, paddingHorizontal: 30, paddingTop: 28, paddingBottom: 32 },
    topBar: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', marginBottom: 58 },
    backButton: { width: 42, height: 42, justifyContent: 'center' },
    backButtonPlaceholder: { width: 42, height: 42 },
    backText: { color: c.text, fontSize: 36, fontWeight: '300' },
    screenTitle: { color: c.text, fontSize: 25, fontWeight: '800', letterSpacing: 1 },
    form: { gap: 22 },
    preferences: { marginTop: 58 },
    preferencesTitle: { color: c.text, fontSize: 22, fontWeight: '800', marginBottom: 8 },
    preferencesSubtitle: { color: c.muted, fontSize: 17, fontWeight: '600', marginBottom: 24 },
    chipsWrapper: { flexDirection: 'row', flexWrap: 'wrap', gap: 12 },
    posterPreview: { flexDirection: 'row', gap: 18, marginTop: 28, marginBottom: 56 },
    posterRed: { width: 56, height: 48, borderRadius: 8, backgroundColor: '#1D0507', opacity: 0.65 },
    posterBlue: { width: 56, height: 48, borderRadius: 8, backgroundColor: '#071B24', opacity: 0.65 },
    termsWrapper: { flexDirection: 'row', alignItems: 'center', marginTop: 36, marginBottom: 32 },
    checkbox: { width: 28, height: 28, borderRadius: 5, borderWidth: 1, borderColor: c.border, backgroundColor: c.surface, alignItems: 'center', justifyContent: 'center', marginRight: 14 },
    checkboxSelected: { backgroundColor: c.primary, borderColor: c.primary },
    check: { color: c.text, fontSize: 20, fontWeight: '800' },
    termsText: { flex: 1, color: c.muted, fontSize: 15, fontWeight: '600' },
    termsLink: { color: c.primary, textDecorationLine: 'underline' },
    error: { color: c.error, fontSize: 14, fontWeight: '600', marginBottom: 14 },
    googleButton: { height: 58, borderRadius: 12, borderWidth: 1, borderColor: c.border, backgroundColor: c.surface, flexDirection: 'row', alignItems: 'center', justifyContent: 'center', gap: 18 },
    googleIcon: { color: c.text, fontSize: 26, fontWeight: '800' },
    googleText: { color: c.text, fontSize: 18, fontWeight: '800', letterSpacing: 0.5 },
  });
}
