import React, { useState, useMemo, useRef, useEffect, useCallback } from 'react';
import {
  ActivityIndicator,
  Dimensions,
  Image,
  NativeScrollEvent,
  NativeSyntheticEvent,
  SafeAreaView,
  ScrollView,
  StyleSheet,
  Text,
  TouchableOpacity,
  View,
} from 'react-native';
import type { NativeStackScreenProps } from '@react-navigation/native-stack';
import type { AuthStackParamList } from '../../navigation/AuthNavigator';
import { useHomeViewModel, HOME_GENRE_FILTERS } from '../../view-models/useHomeViewModel';
import { useNearbyViewModel } from '../../view-models/useNearbyViewModel';
import { GenreChip } from '../components/GenreChip';
import { ShowSearchCard } from '../components/ShowSearchCard';
import { RecommendationCard } from '../components/RecommendationCard';
import { BottomTabBar } from '../components/BottomTabBar';
import { NotificationsModal } from '../components/NotificationsModal';
import { NearbyTheatersMap } from '../components/NearbyTheatersMap';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = NativeStackScreenProps<AuthStackParamList, 'Home'>;

const { width: SCREEN_WIDTH } = Dimensions.get('window');
const HERO_MARGIN = 22;
const HERO_WIDTH = SCREEN_WIDTH - HERO_MARGIN * 2;
const CAROUSEL_INTERVAL = 3500; // ms

export function HomeScreen({ navigation }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);
  const nearby = useNearbyViewModel();

  const {
    featuredShows,
    recommendations,
    recommendationsLoading,
    nowShowing,
    highlights,
    selectedGenre,
    setSelectedGenre,
    loading,
  } = useHomeViewModel({
    locationResolved: !nearby.isLoading,
    recommendationLocation: nearby.hasUserLocation
      ? {
          latitude: nearby.userLatitude,
          longitude: nearby.userLongitude,
        }
      : undefined,
  });

  const [notifVisible, setNotifVisible] = useState(false);
  const [activeSlide, setActiveSlide] = useState(0);
  const carouselRef = useRef<ScrollView>(null);
  const activeSlideRef = useRef(0); // ref to avoid stale closure inside setInterval

  // Sync ref with state
  useEffect(() => {
    activeSlideRef.current = activeSlide;
  }, [activeSlide]);

  // Auto-advance carousel
  useEffect(() => {
    if (featuredShows.length <= 1) return;

    const interval = setInterval(() => {
      const next = (activeSlideRef.current + 1) % featuredShows.length;
      carouselRef.current?.scrollTo({ x: next * HERO_WIDTH, animated: true });
      setActiveSlide(next);
    }, CAROUSEL_INTERVAL);

    return () => clearInterval(interval);
  }, [featuredShows.length]);

  // Update active dot when user swipes manually
  const handleScrollEnd = useCallback(
    (e: NativeSyntheticEvent<NativeScrollEvent>) => {
      const index = Math.round(e.nativeEvent.contentOffset.x / HERO_WIDTH);
      setActiveSlide(index);
    },
    [],
  );

  return (
    <SafeAreaView style={styles.safeArea}>
      <ScrollView showsVerticalScrollIndicator={false} contentContainerStyle={styles.scrollContent}>
        {/* Header */}
        <View style={styles.header}>
          <Text style={styles.logo}>Aventura<Text style={styles.logoDot}>.</Text></Text>
          <TouchableOpacity style={styles.notifButton} activeOpacity={0.8} onPress={() => setNotifVisible(true)}>
            <Image
              source={require('../../../assets/icons/ic-bell.png')}
              style={styles.bellIcon}
              resizeMode="contain"
            />
          </TouchableOpacity>
        </View>

        {/* ── Carrossel hero ── */}
        {featuredShows.length > 0 && (
          <View style={styles.heroWrapper}>
            <ScrollView
              ref={carouselRef}
              horizontal
              pagingEnabled
              showsHorizontalScrollIndicator={false}
              scrollEventThrottle={16}
              onMomentumScrollEnd={handleScrollEnd}
              decelerationRate="fast"
              style={styles.heroScroll}
            >
              {featuredShows.map((show) => (
                <TouchableOpacity
                  key={show.id}
                  style={styles.heroSlide}
                  activeOpacity={0.9}
                  onPress={() => navigation.navigate('ShowDetails', { showId: show.id })}
                >
                  <Image source={show.coverImage} style={styles.heroImage} resizeMode="cover" />
                  <View style={styles.heroOverlay} />
                  <View style={styles.heroContent}>
                    <Text style={styles.heroLabel}>ESTREIA EXCLUSIVA</Text>
                    <Text style={styles.heroTitle}>{show.title}</Text>
                    <Text style={styles.heroSubtitle} numberOfLines={2}>{show.description}</Text>
                    <Text style={styles.heroDate}>Temporada: {show.dateRange}</Text>
                  </View>
                </TouchableOpacity>
              ))}
            </ScrollView>

            {/* Pagination dots */}
            <View style={styles.dotsRow}>
              {featuredShows.map((_, i) => (
                <TouchableOpacity
                  key={i}
                  onPress={() => {
                    carouselRef.current?.scrollTo({ x: i * HERO_WIDTH, animated: true });
                    setActiveSlide(i);
                  }}
                >
                  <View style={[styles.dot, i === activeSlide && styles.dotActive]} />
                </TouchableOpacity>
              ))}
            </View>
          </View>
        )}

        {/* Genre chips */}
        <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={styles.chipsContainer}>
          {HOME_GENRE_FILTERS.map((genre) => (
            <GenreChip key={genre} label={genre} selected={selectedGenre === genre} onPress={() => setSelectedGenre(genre)} />
          ))}
        </ScrollView>

        {/* Real recommendations */}
        <View style={styles.section}>
          <Text style={styles.sectionTitle}>Recomendados para você</Text>
          {recommendationsLoading ? (
            <ActivityIndicator color={colors.text} style={styles.loader} />
          ) : (
            <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={styles.highlightsList}>
              {recommendations.map((show) => (
                <RecommendationCard
                  key={`${show.id}-${show.recommendationRank}`}
                  show={show}
                  onPress={() => navigation.navigate('ShowDetails', { showId: show.id })}
                />
              ))}
            </ScrollView>
          )}
        </View>

        {/* Em cartaz agora */}
        <View style={styles.section}>
          <View style={styles.sectionHeader}>
            <Text style={styles.sectionTitle}>Em cartaz agora</Text>
            <TouchableOpacity activeOpacity={0.75} onPress={() => navigation.navigate('Search')}>
              <Text style={styles.seeAll}>Ver todos</Text>
            </TouchableOpacity>
          </View>
          {loading ? (
            <ActivityIndicator color={colors.text} style={styles.loader} />
          ) : (
            nowShowing.map((show) => (
              <ShowSearchCard key={show.id} show={show} onPress={() => navigation.navigate('ShowDetails', { showId: show.id })} />
            ))
          )}
        </View>

        {/* Destaques */}
        {highlights.length > 0 && (
          <View style={styles.section}>
            <Text style={styles.sectionTitle}>Destaques da Temporada</Text>
            <ScrollView horizontal showsHorizontalScrollIndicator={false} contentContainerStyle={styles.highlightsList}>
              {highlights.map((show) => (
                <RecommendationCard key={show.id} show={show} onPress={() => navigation.navigate('ShowDetails', { showId: show.id })} />
              ))}
            </ScrollView>
          </View>
        )}

        {/* ── Nearby Theaters ─────────────────────────────────────────────── */}
        <View style={styles.section}>
          <View style={styles.sectionHeader}>
            <Text style={styles.sectionTitle}>Teatros Próximos</Text>
          </View>

          {nearby.isLoading ? (
            <ActivityIndicator color={colors.text} style={styles.loader} />
          ) : (
            <>
              {nearby.locationMessage ? (
                <Text style={styles.nearbyMessage}>{nearby.locationMessage}</Text>
              ) : null}
              {nearby.error ? (
                <Text style={styles.nearbyMessage}>{nearby.error}</Text>
              ) : null}
              <NearbyTheatersMap
                userLatitude={nearby.userLatitude}
                userLongitude={nearby.userLongitude}
                theaters={nearby.theaters}
                hasUserLocation={nearby.hasUserLocation}
              />
            </>
          )}
        </View>

      </ScrollView>

      <BottomTabBar active="home" onPressTab={(key) => {
        if (key === 'search') navigation.navigate('Search');
        else if (key === 'favorites') navigation.navigate('Favorites');
        else if (key === 'profile') navigation.navigate('Profile');
      }} />

      <NotificationsModal visible={notifVisible} onClose={() => setNotifVisible(false)} />
    </SafeAreaView>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    safeArea: { flex: 1, backgroundColor: c.background },
    scrollContent: { paddingBottom: 24 },
    header: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', paddingHorizontal: 22, paddingTop: 16, paddingBottom: 14 },
    logo: { color: c.text, fontSize: 26, fontWeight: '900' },
    logoDot: { color: c.primary },
    notifButton: { width: 40, height: 40, borderRadius: 20, backgroundColor: c.surface, alignItems: 'center', justifyContent: 'center' },
    bellIcon: { width: 20, height: 20, tintColor: c.text },

    // Hero / carrossel
    heroWrapper: { marginHorizontal: 22, marginBottom: 20, borderRadius: 16, overflow: 'hidden', height: 240 },
    heroScroll: { height: 240 },
    heroSlide: { width: HERO_WIDTH, height: 240 },
    heroImage: { ...StyleSheet.absoluteFillObject },
    heroOverlay: { ...StyleSheet.absoluteFillObject, backgroundColor: 'rgba(0,0,0,0.55)' },
    heroContent: { position: 'absolute', bottom: 0, left: 0, right: 0, padding: 18, paddingBottom: 36 },
    heroLabel: { color: c.primary, fontSize: 11, fontWeight: '800', letterSpacing: 1.4, marginBottom: 6 },
    heroTitle: { color: '#FFFFFF', fontSize: 24, fontWeight: '900', lineHeight: 28, marginBottom: 4 },
    heroSubtitle: { color: 'rgba(255,255,255,0.7)', fontSize: 12, fontStyle: 'italic', marginBottom: 4, lineHeight: 17 },
    heroDate: { color: 'rgba(255,255,255,0.6)', fontSize: 11, fontWeight: '500' },

    // Dots
    dotsRow: { position: 'absolute', bottom: 10, left: 0, right: 0, flexDirection: 'row', justifyContent: 'center', gap: 6 },
    dot: { width: 6, height: 6, borderRadius: 3, backgroundColor: 'rgba(255,255,255,0.35)' },
    dotActive: { width: 20, backgroundColor: '#FFFFFF' },

    chipsContainer: { paddingLeft: 22, paddingRight: 8, gap: 10, marginBottom: 24 },
    section: { paddingHorizontal: 22, marginBottom: 28 },
    sectionHeader: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', marginBottom: 14 },
    sectionTitle: { color: c.text, fontSize: 20, fontWeight: '800' },
    seeAll: { color: c.primary, fontSize: 14, fontWeight: '700' },
    loader: { marginTop: 32 },
    highlightsList: { paddingRight: 8, gap: 0 },


    nearbyMessage: { color: c.muted, fontSize: 13, lineHeight: 18, marginBottom: 12 },

  });
}
