import React, { useState, useMemo } from 'react';
import {
  Modal,
  SafeAreaView,
  ScrollView,
  StyleSheet,
  Switch,
  Text,
  TouchableOpacity,
  View,
} from 'react-native';
import { useColors, themeStore } from '../../services/themeStore';
import type { ThemeOption } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Screen = 'main' | 'notifications' | 'privacy' | 'appearance' | 'about';

type Props = {
  visible: boolean;
  onClose: () => void;
  onLogout: () => void;
};

// ─── Screen: Notifications ───────────────────────────────────────────────────
function NotificationsScreen() {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const [pushEnabled, setPushEnabled] = useState(true);
  const [premieresEnabled, setPremieresEnabled] = useState(true);
  const [lastTicketsEnabled, setLastTicketsEnabled] = useState(true);
  const [recommendationsEnabled, setRecommendationsEnabled] = useState(false);
  const [newsletter, setNewsletter] = useState(false);

  const rows: { label: string; sub: string; value: boolean; set: (v: boolean) => void }[] = [
    { label: 'Notificações push', sub: 'Ativar ou desativar todas', value: pushEnabled, set: setPushEnabled },
    { label: 'Novas estreias', sub: 'Avise quando um espetáculo estrear', value: premieresEnabled, set: setPremieresEnabled },
    { label: 'Últimos ingressos', sub: 'Alerta quando restarem poucas vagas', value: lastTicketsEnabled, set: setLastTicketsEnabled },
    { label: 'Recomendações', sub: 'Sugestões baseadas no seu perfil', value: recommendationsEnabled, set: setRecommendationsEnabled },
    { label: 'Newsletter', sub: 'Novidades por e-mail', value: newsletter, set: setNewsletter },
  ];

  return (
    <ScrollView showsVerticalScrollIndicator={false}>
      {rows.map((row, i) => (
        <View key={i} style={[styles.settingRow, i < rows.length - 1 && styles.rowBorder]}>
          <View style={styles.rowText}>
            <Text style={styles.rowLabel}>{row.label}</Text>
            <Text style={styles.rowSub}>{row.sub}</Text>
          </View>
          <Switch
            value={row.value}
            onValueChange={row.set}
            trackColor={{ false: colors.border, true: colors.primary }}
            thumbColor={colors.text}
          />
        </View>
      ))}
    </ScrollView>
  );
}

// ─── Tela: Privacidade ────────────────────────────────────────────────────────
function PrivacyScreen() {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const [shareHistory, setShareHistory] = useState(false);
  const [analytics, setAnalytics] = useState(true);
  const [personalized, setPersonalized] = useState(true);

  const rows: { label: string; sub: string; value: boolean; set: (v: boolean) => void }[] = [
    { label: 'Compartilhar histórico', sub: 'Permitir uso do histórico para recomendações', value: shareHistory, set: setShareHistory },
    { label: 'Análise de uso', sub: 'Dados anônimos para melhorar o app', value: analytics, set: setAnalytics },
    { label: 'Anúncios personalizados', sub: 'Exibir ofertas relevantes ao seu perfil', value: personalized, set: setPersonalized },
  ];

  return (
    <ScrollView showsVerticalScrollIndicator={false}>
      <Text style={styles.sectionNote}>
        Seus dados são tratados conforme a LGPD. Nunca compartilhamos informações pessoais com terceiros sem seu consentimento.
      </Text>
      {rows.map((row, i) => (
        <View key={i} style={[styles.settingRow, i < rows.length - 1 && styles.rowBorder]}>
          <View style={styles.rowText}>
            <Text style={styles.rowLabel}>{row.label}</Text>
            <Text style={styles.rowSub}>{row.sub}</Text>
          </View>
          <Switch
            value={row.value}
            onValueChange={row.set}
            trackColor={{ false: colors.border, true: colors.primary }}
            thumbColor={colors.text}
          />
        </View>
      ))}
    </ScrollView>
  );
}

// ─── Screen: Appearance ──────────────────────────────────────────────────────
function AppearanceScreen() {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  // Inicia com o tema atual do store
  const [selectedTheme, setSelectedTheme] = useState<ThemeOption>(themeStore.getTheme());

  const options: { key: ThemeOption; label: string; sub: string }[] = [
    { key: 'dark', label: '🌙 Escuro', sub: 'Tema escuro sempre ativo' },
    { key: 'light', label: '☀️ Claro', sub: 'Tema claro sempre ativo' },
    { key: 'system', label: '⚙️ Sistema', sub: 'Seguir configuração do dispositivo' },
  ];

  function handleSelect(key: ThemeOption) {
    setSelectedTheme(key);
    themeStore.setTheme(key);
  }

  return (
    <ScrollView showsVerticalScrollIndicator={false}>
      {options.map((opt, i) => (
        <TouchableOpacity
          key={opt.key}
          style={[styles.settingRow, i < options.length - 1 && styles.rowBorder]}
          activeOpacity={0.7}
          onPress={() => handleSelect(opt.key)}
        >
          <View style={styles.rowText}>
            <Text style={styles.rowLabel}>{opt.label}</Text>
            <Text style={styles.rowSub}>{opt.sub}</Text>
          </View>
          <View style={[styles.radio, selectedTheme === opt.key && styles.radioSelected]}>
            {selectedTheme === opt.key && <View style={styles.radioDot} />}
          </View>
        </TouchableOpacity>
      ))}
    </ScrollView>
  );
}

// ─── Tela: Sobre ──────────────────────────────────────────────────────────────
function AboutScreen() {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const rows = [
    { label: 'Versão do app', value: '1.0.0' },
    { label: 'Desenvolvido por', value: 'Grupo 01 — Inteli' },
    { label: 'Parceiro', value: 'Aventura Teatros' },
    { label: 'Módulo', value: 'ESMD6' },
  ];

  return (
    <ScrollView showsVerticalScrollIndicator={false}>
      <View style={styles.aboutHeader}>
        <View style={styles.aboutLogo}>
          <Text style={styles.aboutLogoText}>A</Text>
        </View>
        <Text style={styles.aboutAppName}>
          Aventura<Text style={{ color: colors.primary }}>.</Text>
        </Text>
        <Text style={styles.aboutTagline}>Descubra o melhor do teatro</Text>
      </View>
      {rows.map((row, i) => (
        <View key={i} style={[styles.aboutRow, i < rows.length - 1 && styles.rowBorder]}>
          <Text style={styles.rowLabel}>{row.label}</Text>
          <Text style={styles.aboutValue}>{row.value}</Text>
        </View>
      ))}
    </ScrollView>
  );
}

// ─── Modal principal ──────────────────────────────────────────────────────────
export function SettingsModal({ visible, onClose, onLogout }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const [screen, setScreen] = useState<Screen>('main');

  function handleClose() {
    setScreen('main');
    onClose();
  }

  const subScreenTitle: Record<Screen, string> = {
    main: 'Configurações',
    notifications: 'Notificações',
    privacy: 'Privacidade',
    appearance: 'Aparência',
    about: 'Sobre o Aventura',
  };

  const mainItems = [
    { icon: '🔔', label: 'Notificações', screen: 'notifications' as Screen },
    { icon: '🔒', label: 'Privacidade', screen: 'privacy' as Screen },
    { icon: '🎨', label: 'Aparência', screen: 'appearance' as Screen },
    { icon: 'ℹ️', label: 'Sobre o Aventura', screen: 'about' as Screen },
  ];

  return (
    <Modal
      visible={visible}
      animationType="slide"
      presentationStyle="pageSheet"
      onRequestClose={handleClose}
    >
      <SafeAreaView style={styles.container}>
        {/* Header */}
        <View style={styles.header}>
          {screen !== 'main' ? (
            <TouchableOpacity onPress={() => setScreen('main')} activeOpacity={0.7}>
              <Text style={styles.back}>← Voltar</Text>
            </TouchableOpacity>
          ) : (
            <View style={{ width: 72 }} />
          )}
          <Text style={styles.title}>{subScreenTitle[screen]}</Text>
          <TouchableOpacity style={styles.closeBtn} onPress={handleClose} activeOpacity={0.7}>
            <Text style={styles.closeBtnText}>✕</Text>
          </TouchableOpacity>
        </View>

        <View style={styles.body}>
          {screen === 'main' && (
            <View style={styles.list}>
              {mainItems.map((item, index) => (
                <TouchableOpacity
                  key={item.screen}
                  style={[styles.item, index < mainItems.length - 1 && styles.itemBorder]}
                  activeOpacity={0.7}
                  onPress={() => setScreen(item.screen)}
                >
                  <Text style={styles.itemIcon}>{item.icon}</Text>
                  <Text style={styles.itemLabel}>{item.label}</Text>
                  <Text style={styles.chevron}>›</Text>
                </TouchableOpacity>
              ))}
              <TouchableOpacity
                style={[styles.item, styles.itemBorderTop]}
                activeOpacity={0.7}
                onPress={onLogout}
              >
                <Text style={styles.itemIcon}>🚪</Text>
                <Text style={[styles.itemLabel, styles.itemDanger]}>Sair da conta</Text>
              </TouchableOpacity>
            </View>
          )}

          {screen === 'notifications' && <NotificationsScreen />}
          {screen === 'privacy' && <PrivacyScreen />}
          {screen === 'appearance' && <AppearanceScreen />}
          {screen === 'about' && <AboutScreen />}
        </View>
      </SafeAreaView>
    </Modal>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    container: { flex: 1, backgroundColor: c.background },
    header: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingHorizontal: 22, paddingTop: 20, paddingBottom: 16, borderBottomWidth: 1, borderBottomColor: c.border, marginBottom: 12 },
    back: { color: c.primary, fontSize: 15, fontWeight: '600', width: 72 },
    title: { color: c.text, fontSize: 18, fontWeight: '800' },
    closeBtn: { width: 36, height: 36, borderRadius: 18, backgroundColor: c.surface, alignItems: 'center', justifyContent: 'center' },
    closeBtnText: { color: c.muted, fontSize: 14, fontWeight: '700' },
    body: { flex: 1, paddingHorizontal: 22 },
    list: { backgroundColor: c.surface, borderRadius: 14, overflow: 'hidden' },
    item: { flexDirection: 'row', alignItems: 'center', paddingHorizontal: 18, paddingVertical: 16, gap: 14 },
    itemBorder: { borderBottomWidth: 1, borderBottomColor: c.border },
    itemBorderTop: { borderTopWidth: 1, borderTopColor: c.border },
    itemIcon: { fontSize: 20, width: 28, textAlign: 'center' },
    itemLabel: { flex: 1, color: c.text, fontSize: 16, fontWeight: '600' },
    itemDanger: { color: '#E53935' },
    chevron: { color: c.muted, fontSize: 22, fontWeight: '300' },
    settingRow: { flexDirection: 'row', alignItems: 'center', backgroundColor: c.surface, paddingHorizontal: 18, paddingVertical: 14, gap: 14 },
    rowBorder: { borderBottomWidth: 1, borderBottomColor: c.border },
    rowText: { flex: 1, gap: 2 },
    rowLabel: { color: c.text, fontSize: 15, fontWeight: '600' },
    rowSub: { color: c.muted, fontSize: 12 },
    sectionNote: { color: c.muted, fontSize: 13, lineHeight: 19, marginBottom: 16 },
    radio: { width: 22, height: 22, borderRadius: 11, borderWidth: 2, borderColor: c.border, alignItems: 'center', justifyContent: 'center' },
    radioSelected: { borderColor: c.primary },
    radioDot: { width: 10, height: 10, borderRadius: 5, backgroundColor: c.primary },
    aboutHeader: { alignItems: 'center', paddingVertical: 28, gap: 8 },
    aboutLogo: { width: 64, height: 64, borderRadius: 16, backgroundColor: c.surface, borderWidth: 1, borderColor: c.border, alignItems: 'center', justifyContent: 'center', marginBottom: 4 },
    aboutLogoText: { color: c.text, fontSize: 32, fontWeight: '800' },
    aboutAppName: { color: c.text, fontSize: 26, fontWeight: '900' },
    aboutTagline: { color: c.muted, fontSize: 14 },
    aboutRow: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', backgroundColor: c.surface, paddingHorizontal: 18, paddingVertical: 14 },
    aboutValue: { color: c.muted, fontSize: 14 },
  });
}
