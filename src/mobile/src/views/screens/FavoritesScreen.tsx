import React, { useMemo } from 'react';
import {
  Image,
  SafeAreaView,
  ScrollView,
  StyleSheet,
  Text,
  TouchableOpacity,
  View,
} from 'react-native';
import type { NativeStackScreenProps } from '@react-navigation/native-stack';
import type { AuthStackParamList } from '../../navigation/AuthNavigator';
import { useFavoritesViewModel } from '../../view-models/useFavoritesViewModel';
import { BottomTabBar } from '../components/BottomTabBar';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = NativeStackScreenProps<AuthStackParamList, 'Favorites'>;

export function FavoritesScreen({ navigation }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);
  const { favorites, removeFavorite } = useFavoritesViewModel();

  return (
    <SafeAreaView style={styles.safeArea}>
      {/* Header */}
      <View style={styles.header}>
        <Text style={styles.logo}>
          Aventura<Text style={styles.logoDot}>.</Text>
        </Text>
        <View style={styles.notifButton}>
          <Image
            source={require('../../../assets/icons/ic-bell.png')}
            style={styles.bellIcon}
            resizeMode="contain"
          />
        </View>
      </View>

      <Text style={styles.pageTitle}>Meus Favoritos</Text>

      <ScrollView
        showsVerticalScrollIndicator={false}
        contentContainerStyle={styles.scrollContent}
      >
        {favorites.length === 0 ? (
          <View style={styles.emptyState}>
            <Text style={styles.emptyIcon}>🤍</Text>
            <Text style={styles.emptyTitle}>Nenhum favorito ainda</Text>
            <Text style={styles.emptySubtitle}>
              Toque no coração em qualquer espetáculo para salvá-lo aqui.
            </Text>
            <TouchableOpacity
              style={styles.exploreButton}
              activeOpacity={0.8}
              onPress={() => navigation.navigate('Home')}
            >
              <Text style={styles.exploreButtonText}>Explorar espetáculos</Text>
            </TouchableOpacity>
          </View>
        ) : (
          <View style={styles.list}>
            {favorites.map((show) => (
              <TouchableOpacity
                key={show.id}
                style={styles.card}
                activeOpacity={0.85}
                onPress={() =>
                  navigation.navigate('ShowDetails', { showId: show.id })
                }
              >
                <Image
                  source={show.coverImage}
                  style={styles.cardImage}
                  resizeMode="cover"
                />

                <View style={styles.cardContent}>
                  <View style={styles.cardBadge}>
                    <Text style={styles.cardBadgeText}>
                      {show.category.toUpperCase()}
                    </Text>
                  </View>

                  <Text style={styles.cardTitle} numberOfLines={2}>
                    {show.title}
                  </Text>

                  <View style={styles.cardMeta}>
                    <Text style={styles.cardStar}>★</Text>
                    <Text style={styles.cardRating}>
                      {show.rating.toFixed(1)}
                    </Text>
                    <Text style={styles.cardPrice}>{show.priceFrom}</Text>
                  </View>
                </View>

                {/* Remove favorite button */}
                <TouchableOpacity
                  style={styles.removeButton}
                  activeOpacity={0.75}
                  onPress={() => removeFavorite(show.id)}
                  hitSlop={{ top: 8, bottom: 8, left: 8, right: 8 }}
                >
                  <Image
                    source={require('../../../assets/icons/ic-heart-filled.png')}
                    style={styles.heartIcon}
                    resizeMode="contain"
                  />
                </TouchableOpacity>
              </TouchableOpacity>
            ))}
          </View>
        )}
      </ScrollView>

      <BottomTabBar
        active="favorites"
        onPressTab={(key) => {
          if (key === 'home') navigation.navigate('Home');
          else if (key === 'search') navigation.navigate('Search');
          else if (key === 'profile') navigation.navigate('Profile');
        }}
      />
    </SafeAreaView>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    safeArea: { flex: 1, backgroundColor: c.background },
    header: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingHorizontal: 22, paddingTop: 16, paddingBottom: 10 },
    logo: { color: c.text, fontSize: 26, fontWeight: '900' },
    logoDot: { color: c.primary },
    notifButton: { width: 40, height: 40, borderRadius: 20, backgroundColor: c.surface, alignItems: 'center', justifyContent: 'center' },
    bellIcon: { width: 20, height: 20, tintColor: c.text },
    pageTitle: { color: c.text, fontSize: 22, fontWeight: '800', paddingHorizontal: 22, paddingBottom: 16 },
    scrollContent: { paddingBottom: 24, flexGrow: 1 },
    emptyState: { flex: 1, alignItems: 'center', justifyContent: 'center', paddingHorizontal: 40, paddingTop: 80 },
    emptyIcon: { fontSize: 56, marginBottom: 20 },
    emptyTitle: { color: c.text, fontSize: 20, fontWeight: '800', marginBottom: 10, textAlign: 'center' },
    emptySubtitle: { color: c.muted, fontSize: 15, textAlign: 'center', lineHeight: 22, marginBottom: 32 },
    exploreButton: { backgroundColor: c.text, paddingHorizontal: 28, paddingVertical: 14, borderRadius: 12 },
    exploreButtonText: { color: c.background, fontSize: 15, fontWeight: '800' },
    list: { paddingHorizontal: 22, gap: 12 },
    card: { flexDirection: 'row', backgroundColor: c.surface, borderRadius: 12, overflow: 'hidden' },
    cardImage: { width: 110, height: 130, backgroundColor: c.surfaceSoft },
    cardContent: { flex: 1, paddingHorizontal: 14, paddingVertical: 12, justifyContent: 'space-between' },
    cardBadge: { alignSelf: 'flex-start', backgroundColor: 'rgba(47, 128, 237, 0.18)', paddingHorizontal: 10, paddingVertical: 3, borderRadius: 6, marginBottom: 6 },
    cardBadgeText: { color: c.primary, fontSize: 11, fontWeight: '800', letterSpacing: 0.5 },
    cardTitle: { color: c.text, fontSize: 16, fontWeight: '800', marginBottom: 6 },
    cardMeta: { flexDirection: 'row', alignItems: 'center', gap: 4 },
    cardStar: { color: '#F5C518', fontSize: 13 },
    cardRating: { color: c.text, fontSize: 13, fontWeight: '700' },
    cardPrice: { color: c.muted, fontSize: 12, flex: 1 },
    removeButton: { padding: 14, alignSelf: 'flex-start' },
    heartIcon: { width: 22, height: 22, tintColor: '#E53935' },
  });
}
