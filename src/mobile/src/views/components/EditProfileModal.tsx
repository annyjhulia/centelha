import React, { useState, useMemo } from 'react';
import {
  KeyboardAvoidingView,
  Modal,
  Platform,
  SafeAreaView,
  ScrollView,
  StyleSheet,
  Text,
  TouchableOpacity,
  View,
} from 'react-native';
import { AuthInput } from './AuthInput';
import { PrimaryButton } from './PrimaryButton';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = {
  visible: boolean;
  onClose: () => void;
  initialName: string;
  initialEmail: string;
};

export function EditProfileModal({ visible, onClose, initialName, initialEmail }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const [name, setName] = useState(initialName);
  const [email, setEmail] = useState(initialEmail);
  const [saved, setSaved] = useState(false);

  function handleSave() {
    setSaved(true);
    setTimeout(() => {
      setSaved(false);
      onClose();
    }, 900);
  }

  return (
    <Modal
      visible={visible}
      animationType="slide"
      presentationStyle="pageSheet"
      onRequestClose={onClose}
    >
      <SafeAreaView style={styles.container}>
        <KeyboardAvoidingView
          style={{ flex: 1 }}
          behavior={Platform.OS === 'ios' ? 'padding' : undefined}
        >
          <ScrollView
            contentContainerStyle={styles.content}
            keyboardShouldPersistTaps="handled"
            showsVerticalScrollIndicator={false}
          >
            {/* Header */}
            <View style={styles.header}>
              <TouchableOpacity onPress={onClose} activeOpacity={0.7}>
                <Text style={styles.cancel}>Cancelar</Text>
              </TouchableOpacity>
              <Text style={styles.title}>Editar Perfil</Text>
              <View style={{ width: 64 }} />
            </View>

            {/* Avatar placeholder */}
            <View style={styles.avatarSection}>
              <View style={styles.avatarCircle}>
                <Text style={styles.avatarInitials}>
                  {name.split(' ').map((n) => n[0]).slice(0, 2).join('').toUpperCase()}
                </Text>
              </View>
              <TouchableOpacity activeOpacity={0.7}>
                <Text style={styles.changePhoto}>Alterar foto</Text>
              </TouchableOpacity>
            </View>

            <View style={styles.form}>
              <AuthInput
                label="NOME COMPLETO"
                placeholder="Seu nome"
                value={name}
                onChangeText={setName}
              />
              <AuthInput
                label="E-MAIL"
                placeholder="seu@email.com"
                value={email}
                onChangeText={setEmail}
                keyboardType="email-address"
                autoCapitalize="none"
              />
            </View>

            {saved && (
              <Text style={styles.savedMsg}>✓ Perfil atualizado!</Text>
            )}

            <PrimaryButton title="Salvar alterações" onPress={handleSave} />
          </ScrollView>
        </KeyboardAvoidingView>
      </SafeAreaView>
    </Modal>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    container: { flex: 1, backgroundColor: c.background },
    content: { paddingHorizontal: 24, paddingBottom: 32 },
    header: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingVertical: 20, borderBottomWidth: 1, borderBottomColor: c.border, marginBottom: 28 },
    cancel: { color: c.primary, fontSize: 16, fontWeight: '600', width: 64 },
    title: { color: c.text, fontSize: 18, fontWeight: '800' },
    avatarSection: { alignItems: 'center', marginBottom: 32, gap: 10 },
    avatarCircle: { width: 80, height: 80, borderRadius: 40, backgroundColor: '#3A3A3C', alignItems: 'center', justifyContent: 'center' },
    avatarInitials: { color: c.text, fontSize: 28, fontWeight: '700' },
    changePhoto: { color: c.primary, fontSize: 15, fontWeight: '600' },
    form: { gap: 20, marginBottom: 28 },
    savedMsg: { color: '#4CAF50', fontSize: 15, fontWeight: '700', textAlign: 'center', marginBottom: 16 },
  });
}
