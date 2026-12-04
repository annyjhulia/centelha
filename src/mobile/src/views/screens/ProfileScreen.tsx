/**
 * ProfileScreen.tsx
 * View layer — rendering and visual components of the Profile screen.
 * No business logic; consumes only what the ViewModel exposes.
 */

import React, { useMemo, useEffect } from 'react';
import {
  View,
  Text,
  TouchableOpacity,
  ScrollView,
  FlatList,
  Image,
  ActivityIndicator,
  SafeAreaView,
  StatusBar,
  StyleSheet,
  RefreshControl,
} from 'react-native';
import type { NativeStackScreenProps } from '@react-navigation/native-stack';
import type { AuthStackParamList } from '../../navigation/AuthNavigator';
import { useProfileViewModel } from '../../view-models/useProfileViewModel';
import { Interest, Show, RecommendedShow } from '../../models/ProfileModel';
import { BottomTabBar } from '../components/BottomTabBar';
import { EditProfileModal } from '../components/EditProfileModal';
import { EditInterestsModal } from '../components/EditInterestsModal';
import { SettingsModal } from '../components/SettingsModal';
import { useColors } from '../../services/themeStore';
import { authService } from '../../services/authService';
import type { AppColors } from '../../theme/colors';


// ─── Sub-componentes ──────────────────────────────────────────────────────────

const Avatar: React.FC<{ avatar?: import('react-native').ImageSourcePropType; name: string; size?: number }> = ({
  avatar,
  name,
  size = 58,
}) => {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const initials = name
    .split(' ')
    .map((n: string) => n[0])
    .slice(0, 2)
    .join('')
    .toUpperCase();

  return (
    <View style={[styles.avatar, { width: size, height: size, borderRadius: size / 2 }]}>
      {avatar ? (
        <Image source={avatar} style={{ width: size, height: size, borderRadius: size / 2 }} resizeMode="cover" />
      ) : (
        <Text style={[styles.avatarText, { fontSize: size * 0.33 }]}>{initials}</Text>
      )}
    </View>
  );
};

const Chip: React.FC<{ interest: Interest }> = ({ interest }) => {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  return (
    <View style={styles.chip}>
      <Text style={styles.chipText}>{interest.label}</Text>
    </View>
  );
};

const ShowItem: React.FC<{ show: Show; onPress: (s: Show) => void }> = ({ show, onPress }) => {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  return (
    <TouchableOpacity style={styles.showItem} onPress={() => onPress(show)} activeOpacity={0.7}>
      <View style={styles.showThumb}>
        {show.image ? (
          <Image source={show.image} style={styles.showThumbImage} resizeMode="cover" />
        ) : (
          <Text style={styles.showThumbEmoji}>🎭</Text>
        )}
      </View>
      <View style={styles.showInfo}>
        <Text style={styles.showTitle}>{show.title}</Text>
        <Text style={styles.showDate}>{show.date}</Text>
      </View>
      <Text style={styles.chevron}>›</Text>
    </TouchableOpacity>
  );
};

const RecCard: React.FC<{ show: RecommendedShow; onPress: (s: RecommendedShow) => void }> = ({
  show,
  onPress,
}) => {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  return (
    <TouchableOpacity style={styles.recCard} onPress={() => onPress(show)} activeOpacity={0.75}>
      {show.image ? (
        <Image source={show.image} style={[StyleSheet.absoluteFill, styles.recImage]} resizeMode="cover" />
      ) : (
        <View style={styles.recPlaceholder}>
          <Text style={styles.recEmoji}>🎭</Text>
        </View>
      )}
      <View style={styles.recOverlay}>
        <Text style={styles.recTitle} numberOfLines={2}>{show.title}</Text>
      </View>
    </TouchableOpacity>
  );
};


// ─── ProfileScreen ────────────────────────────────────────────────────────────

type Props = NativeStackScreenProps<AuthStackParamList, 'Profile'>;

const ProfileScreen: React.FC<Props> = ({ navigation }) => {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const [state, actions] = useProfileViewModel();
  const [refreshing, setRefreshing] = React.useState(false);
  const [editProfileVisible, setEditProfileVisible] = React.useState(false);
  const [editInterestsVisible, setEditInterestsVisible] = React.useState(false);
  const [settingsVisible, setSettingsVisible] = React.useState(false);

  // Redireciona ao Login quando a sessão expirou sem possibilidade de refresh.
  useEffect(() => {
    if (state.sessionExpired) {
      navigation.replace('Login');
    }
  }, [state.sessionExpired, navigation]);

  const handleRefresh = async () => {
    setRefreshing(true);
    await actions.refresh();
    setRefreshing(false);
  };

  if (state.isLoading) {
    return (
      <SafeAreaView style={styles.container}>
        <StatusBar barStyle="light-content" backgroundColor={colors.background} />
        <View style={styles.centered}>
          <ActivityIndicator size="large" color={colors.primary} />
        </View>
      </SafeAreaView>
    );
  }

  if (state.error) {
    return (
      <SafeAreaView style={styles.container}>
        <StatusBar barStyle="light-content" backgroundColor={colors.background} />
        <View style={styles.centered}>
          <Text style={styles.errorText}>{state.error}</Text>
          <TouchableOpacity style={styles.retryBtn} onPress={actions.refresh}>
            <Text style={styles.retryBtnText}>Tentar novamente</Text>
          </TouchableOpacity>
        </View>
      </SafeAreaView>
    );
  }

  const { user, interests, showHistory, recommendations, recommendationsOrigin, recommendationsError } = state;
  if (!user) return null;

  const navigateToShowDetails = (id: string) =>
    navigation.navigate('ShowDetails', { showId: id });

  const recommendationsTitle =
    recommendationsOrigin === 'catalogFallback'
      ? 'SUGESTÕES GERAIS DO CATÁLOGO'
      : recommendationsOrigin === 'empty'
      ? 'SUGESTÕES'
      : 'RECOMENDADOS PARA VOCÊ';

  return (
    <SafeAreaView style={styles.container}>
      <StatusBar barStyle="light-content" backgroundColor={colors.background} />

      <ScrollView
        showsVerticalScrollIndicator={false}
        contentContainerStyle={styles.scrollContent}
        refreshControl={
          <RefreshControl refreshing={refreshing} onRefresh={handleRefresh} tintColor={colors.primary} />
        }
      >
        {/* Header */}
        <View style={styles.header}>
          <View style={styles.titleRow}>
            <Text style={styles.appTitle}>Aventura</Text>
            <View style={styles.titleDot} />
          </View>
          <TouchableOpacity onPress={() => setSettingsVisible(true)} hitSlop={{ top: 8, bottom: 8, left: 8, right: 8 }}>
            <Image
              source={require('../../../assets/icons/ic-config.png')}
              style={styles.settingsIcon}
              resizeMode="contain"
            />
          </TouchableOpacity>
        </View>

        {/* User */}
        <View style={styles.userRow}>
          <Avatar avatar={user.avatar} name={user.name} />
          <View style={styles.userInfo}>
            <Text style={styles.userName}>{user.name}</Text>
            <Text style={styles.userEmail}>{user.email}</Text>
          </View>
          <TouchableOpacity style={styles.editBtn} onPress={() => setEditProfileVisible(true)} activeOpacity={0.75}>
            <Text style={styles.editBtnText}>Editar perfil</Text>
          </TouchableOpacity>
        </View>

        <View style={styles.divider} />

        {/* Interesses */}
        <View style={styles.section}>
          <View style={styles.sectionHeader}>
            <Text style={styles.sectionLabel}>MEUS INTERESSES</Text>
            <TouchableOpacity onPress={() => setEditInterestsVisible(true)}>
              <Text style={styles.sectionAction}>Editar</Text>
            </TouchableOpacity>
          </View>
          <View style={styles.chipsRow}>
            {interests.map((item) => (
              <Chip key={item.id} interest={item} />
            ))}
          </View>
        </View>

        <View style={styles.divider} />

        {/* History */}
        <View style={styles.section}>
          <Text style={styles.sectionLabel}>HISTÓRICO DE ESPETÁCULOS</Text>
          <View style={{ marginTop: 12 }}>
            {showHistory.map((show) => (
              <ShowItem
                key={show.id}
                show={show}
                onPress={(s) => navigateToShowDetails(s.id)}
              />
            ))}
          </View>
        </View>

        <View style={styles.divider} />

        {/* Recomendados */}
        <View style={styles.section}>
          <Text style={styles.sectionLabel}>{recommendationsTitle}</Text>
          {recommendationsError ? (
            <Text style={styles.emptyText}>
              Não foi possível carregar sugestões. Tente novamente mais tarde.
            </Text>
          ) : recommendations.length === 0 ? (
            <Text style={styles.emptyText}>
              Ainda não há sugestões disponíveis para o seu perfil.
            </Text>
          ) : (
            <FlatList
              data={recommendations}
              keyExtractor={(item) => item.id}
              horizontal
              showsHorizontalScrollIndicator={false}
              style={{ marginTop: 12 }}
              renderItem={({ item }) => (
                <RecCard show={item} onPress={(s) => navigateToShowDetails(s.id)} />
              )}
            />
          )}
        </View>

        <View style={{ height: 32 }} />
      </ScrollView>

      <BottomTabBar
        active="profile"
        onPressTab={(key) => {
          if (key === 'home') navigation.navigate('Home');
          else if (key === 'search') navigation.navigate('Search');
          else if (key === 'favorites') navigation.navigate('Favorites');
        }}
      />

      <EditProfileModal
        visible={editProfileVisible}
        onClose={() => setEditProfileVisible(false)}
        initialName={user.name}
        initialEmail={user.email}
      />

      <EditInterestsModal
        visible={editInterestsVisible}
        onClose={() => setEditInterestsVisible(false)}
        initialInterests={interests.map((i) => i.label)}
      />

      <SettingsModal
        visible={settingsVisible}
        onClose={() => setSettingsVisible(false)}
        onLogout={() => {
          setSettingsVisible(false);
          void authService.logout().then(() => navigation.replace('Login'));
        }}
      />
    </SafeAreaView>
  );
};

export default ProfileScreen;


// ─── Estilos ──────────────────────────────────────────────────────────────────

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    container: { flex: 1, backgroundColor: c.background },
    scrollContent: { paddingHorizontal: 16, paddingTop: 16 },
    centered: { flex: 1, alignItems: 'center', justifyContent: 'center' },

    header: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginBottom: 24 },
    titleRow: { flexDirection: 'row', alignItems: 'flex-end' },
    appTitle: { fontSize: 28, fontWeight: '700', color: c.text, letterSpacing: -0.5 },
    titleDot: { width: 7, height: 7, borderRadius: 4, backgroundColor: c.primary, marginLeft: 3, marginBottom: 6 },
    settingsIcon: { width: 22, height: 22, tintColor: c.text },

    userRow: { flexDirection: 'row', alignItems: 'center' },
    avatar: { backgroundColor: '#3A3A3C', alignItems: 'center', justifyContent: 'center', overflow: 'hidden' },
    avatarText: { color: c.text, fontWeight: '700' },
    userInfo: { flex: 1, marginLeft: 14 },
    userName: { fontSize: 18, fontWeight: '700', color: c.text },
    userEmail: { fontSize: 13, color: c.muted, marginTop: 2 },
    editBtn: { borderWidth: 1, borderColor: c.border, borderRadius: 999, paddingHorizontal: 18, paddingVertical: 10 },
    editBtnText: { fontSize: 13, fontWeight: '600', color: c.text, textAlign: 'center' },

    divider: { height: 1, backgroundColor: c.border, marginVertical: 20 },

    section: { marginBottom: 4 },
    sectionHeader: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12 },
    sectionLabel: { fontSize: 11, fontWeight: '600', color: c.muted, letterSpacing: 0.8 },
    sectionAction: { fontSize: 14, color: c.primary, fontWeight: '500' },

    chipsRow: { flexDirection: 'row', flexWrap: 'wrap' },
    chip: { borderWidth: 1, borderColor: c.border, borderRadius: 50, paddingHorizontal: 16, paddingVertical: 6, marginRight: 8, marginTop: 4 },
    chipText: { fontSize: 14, color: c.text, fontWeight: '500' },

    showItem: { flexDirection: 'row', alignItems: 'center', backgroundColor: c.surface, borderRadius: 12, padding: 14, marginBottom: 8 },
    showThumb: { width: 52, height: 52, borderRadius: 8, backgroundColor: c.surfaceSoft, alignItems: 'center', justifyContent: 'center', marginRight: 14, overflow: 'hidden' },
    showThumbImage: { width: '100%', height: '100%' },
    showThumbEmoji: { fontSize: 20 },
    showInfo: { flex: 1 },
    showTitle: { fontSize: 15, fontWeight: '600', color: c.text },
    showDate: { fontSize: 12, color: c.muted, marginTop: 2 },
    chevron: { fontSize: 22, color: c.muted, marginLeft: 8 },

    recCard: { width: 110, height: 140, borderRadius: 12, overflow: 'hidden', marginRight: 10, backgroundColor: c.surfaceSoft },
    recImage: { borderRadius: 12 },
    recPlaceholder: { flex: 1, alignItems: 'center', justifyContent: 'center' },
    recEmoji: { fontSize: 36 },
    recOverlay: { position: 'absolute', bottom: 0, left: 0, right: 0, backgroundColor: 'rgba(0,0,0,0.5)', padding: 6 },
    recTitle: { fontSize: 11, fontWeight: '600', color: '#FFFFFF' },

    errorText: { color: c.muted, fontSize: 15, textAlign: 'center', marginBottom: 20, paddingHorizontal: 32 },
    emptyText: { color: c.muted, fontSize: 14, lineHeight: 20, marginTop: 12 },
    retryBtn: { backgroundColor: c.primary, borderRadius: 50, paddingHorizontal: 24, paddingVertical: 10 },
    retryBtnText: { color: c.text, fontWeight: '600', fontSize: 14 },
  });
}
