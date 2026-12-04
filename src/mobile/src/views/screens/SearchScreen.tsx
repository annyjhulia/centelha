import React, { useState, useMemo } from 'react';
import {
  ActivityIndicator,
  Image,
  SafeAreaView,
  ScrollView,
  StyleSheet,
  Text,
  TextInput,
  TouchableOpacity,
  View,
} from 'react-native';
import type { NativeStackScreenProps } from '@react-navigation/native-stack';
import type { AuthStackParamList } from '../../navigation/AuthNavigator';
import { useSearchViewModel, GENRE_FILTERS } from '../../view-models/useSearchViewModel';
import { GenreChip } from '../components/GenreChip';
import { ShowSearchCard } from '../components/ShowSearchCard';
import { RecommendationCard } from '../components/RecommendationCard';
import { BottomTabBar } from '../components/BottomTabBar';
import { NotificationsModal } from '../components/NotificationsModal';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = NativeStackScreenProps<AuthStackParamList, 'Search'>;

export function SearchScreen({ navigation }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const {
    query,
    setQuery,
    selectedGenre,
    setSelectedGenre,
    results,
    upcomingShows,
    loading,
  } = useSearchViewModel();

  const [notifVisible, setNotifVisible] = useState(false);

  return (
    <SafeAreaView style={styles.safeArea}>
      <ScrollView
        showsVerticalScrollIndicator={false}
        keyboardShouldPersistTaps="handled"
        contentContainerStyle={styles.scrollContent}
      >
        {/* Header */}
        <View style={styles.header}>
          <Text style={styles.logo}>
            Aventura<Text style={styles.logoDot}>.</Text>
          </Text>
          <TouchableOpacity
            style={styles.notifButton}
            activeOpacity={0.8}
            onPress={() => setNotifVisible(true)}
          >
            <Image
              source={require('../../../assets/icons/ic-bell.png')}
              style={styles.bellIcon}
              resizeMode="contain"
            />
          </TouchableOpacity>
        </View>

        {/* Search bar */}
        <View style={styles.searchRow}>
          <View style={styles.searchBar}>
            <Image
              source={require('../../../assets/icons/ic-search.png')}
              style={styles.searchIcon}
              resizeMode="contain"
            />
            <TextInput
              style={styles.searchInput}
              placeholder="Buscar espetáculos"
              placeholderTextColor={colors.placeholder}
              value={query}
              onChangeText={setQuery}
              returnKeyType="search"
              autoCorrect={false}
            />
            <TouchableOpacity style={styles.filterButton} activeOpacity={0.75}>
              <View style={styles.filterLines}>
                <View style={styles.filterLine} />
                <View style={[styles.filterLine, styles.filterLineMid]} />
                <View style={[styles.filterLine, styles.filterLineShort]} />
              </View>
            </TouchableOpacity>
          </View>
        </View>

        {/* Genre chips */}
        <ScrollView
          horizontal
          showsHorizontalScrollIndicator={false}
          contentContainerStyle={styles.chipsContainer}
        >
          {GENRE_FILTERS.map((genre) => (
            <GenreChip
              key={genre}
              label={genre}
              selected={selectedGenre === genre}
              onPress={() => setSelectedGenre(genre)}
            />
          ))}
        </ScrollView>

        {/* Results */}
        <View style={styles.results}>
          {loading ? (
            <ActivityIndicator color={colors.text} style={styles.loader} />
          ) : results.length === 0 ? (
            <Text style={styles.emptyText}>Nenhum espetáculo encontrado.</Text>
          ) : (
            results.map((show) => (
              <ShowSearchCard
                key={show.id}
                show={show}
                onPress={() => navigation.navigate('ShowDetails', { showId: show.id })}
              />
            ))
          )}
        </View>

        {/* Em breve */}
        {upcomingShows.length > 0 && (
          <View style={styles.upcomingSection}>
            <Text style={styles.upcomingTitle}>EM BREVE</Text>
            <ScrollView
              horizontal
              showsHorizontalScrollIndicator={false}
              contentContainerStyle={styles.upcomingList}
            >
              {upcomingShows.map((show) => (
                <RecommendationCard
                  key={show.id}
                  show={show}
                  onPress={() => navigation.navigate('ShowDetails', { showId: show.id })}
                />
              ))}
            </ScrollView>
          </View>
        )}
      </ScrollView>

      <BottomTabBar
        active="search"
        onPressTab={(key) => {
          if (key === 'home') navigation.navigate('Home');
          else if (key === 'favorites') navigation.navigate('Favorites');
          else if (key === 'profile') navigation.navigate('Profile');
        }}
      />

      <NotificationsModal
        visible={notifVisible}
        onClose={() => setNotifVisible(false)}
      />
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
    searchRow: { paddingHorizontal: 22, marginBottom: 14 },
    searchBar: { flexDirection: 'row', alignItems: 'center', backgroundColor: c.surface, borderRadius: 12, height: 48, paddingHorizontal: 14, gap: 10 },
    searchIcon: { width: 18, height: 18, tintColor: c.muted },
    searchInput: { flex: 1, color: c.text, fontSize: 15, fontWeight: '500' },
    filterButton: { padding: 4 },
    filterLines: { gap: 3, alignItems: 'flex-end' },
    filterLine: { width: 16, height: 1.5, backgroundColor: c.muted, borderRadius: 1 },
    filterLineMid: { width: 12 },
    filterLineShort: { width: 8 },
    chipsContainer: { paddingLeft: 22, paddingRight: 8, gap: 10, marginBottom: 20 },
    results: { paddingHorizontal: 22 },
    loader: { marginTop: 32 },
    emptyText: { color: c.muted, fontSize: 15, textAlign: 'center', marginTop: 40 },
    upcomingSection: { marginTop: 24 },
    upcomingTitle: { color: c.text, fontSize: 13, fontWeight: '800', letterSpacing: 1.2, paddingHorizontal: 22, marginBottom: 14 },
    upcomingList: { paddingLeft: 22, paddingRight: 8 },
  });
}
