import React, { useMemo } from 'react';
import {
  ActivityIndicator,
  Image,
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
import { useShowDetailsViewModel } from '../../view-models/useShowDetailsViewModel';
import { InfoChip } from '../components/InfoChip';
import { StarRating } from '../components/StarRating';
import { ShowDetailItem } from '../components/ShowDetailItem';
import { RelatedShowCard } from '../components/RelatedShowCard';
import { BottomTabBar } from '../components/BottomTabBar';
import { PrimaryButton } from '../components/PrimaryButton';
import { useColors } from '../../services/themeStore';
import type { AppColors } from '../../theme/colors';

type Props = NativeStackScreenProps<AuthStackParamList, 'ShowDetails'>;

export function ShowDetailsScreen({ navigation, route }: Props) {
  const colors = useColors();
  const styles = useMemo(() => makeStyles(colors), [colors]);

  const { show, loading, error, isFavorite, toggleFavorite, handleBuyTicket } =
    useShowDetailsViewModel({ showId: route.params?.showId });

  if (loading) {
    return (
      <SafeAreaView style={styles.loadingContainer}>
        <ActivityIndicator color={colors.text} size="large" />
      </SafeAreaView>
    );
  }

  if (error || !show) {
    return (
      <SafeAreaView style={styles.loadingContainer}>
        <Text style={styles.errorText}>
          {error || 'Espetáculo não encontrado.'}
        </Text>
      </SafeAreaView>
    );
  }

  return (
    <SafeAreaView style={styles.safeArea}>
      <ScrollView
        contentContainerStyle={styles.scrollContent}
        showsVerticalScrollIndicator={false}
      >
        <View style={styles.heroWrapper}>
          <Image
            source={show.coverImage}
            style={styles.hero}
            resizeMode="cover"
          />

          <View style={styles.heroOverlay} pointerEvents="none" />

          <View style={styles.heroActions}>
            <TouchableOpacity
              style={styles.iconButton}
              activeOpacity={0.85}
              onPress={() => navigation.goBack()}
            >
              <Image
                source={require('../../../assets/icons/ic-arrow.png')}
                style={styles.heroIcon}
                resizeMode="contain"
              />
            </TouchableOpacity>

            <TouchableOpacity
              style={styles.iconButton}
              activeOpacity={0.85}
              onPress={toggleFavorite}
            >
              <Image
                source={
                  isFavorite
                    ? require('../../../assets/icons/ic-heart-filled.png')
                    : require('../../../assets/icons/ic-heart.png')
                }
                style={[
                  styles.heroIcon,
                  isFavorite && styles.heroIconHeartActive,
                ]}
                resizeMode="contain"
              />
            </TouchableOpacity>
          </View>
        </View>

        <View style={styles.content}>
          <View style={styles.chipsRow}>
            <InfoChip label={show.category} variant="solid" />
            <InfoChip label={show.duration} />
            <InfoChip label={show.ageRating} />
          </View>

          <Text style={styles.title}>{show.title}</Text>

          <View style={styles.ratingWrapper}>
            <StarRating
              rating={show.rating}
              ratingCount={show.ratingCount}
            />
          </View>

          <Text style={styles.description}>{show.description}</Text>

          <View style={styles.detailsCard}>
            <ShowDetailItem
              icon={require('../../../assets/icons/ic-calendar.png')}
              label={show.dateRange}
            />
            <View style={styles.detailsDivider} />
            <ShowDetailItem icon={require('../../../assets/icons/ic-local.png')} label={show.venue} />
            <View style={styles.detailsDivider} />
            <ShowDetailItem icon={require('../../../assets/icons/ic-tickets.png')} label={show.priceFrom} />
          </View>

          <View style={styles.ctaWrapper}>
            <PrimaryButton
              title="Comprar ingresso →"
              onPress={handleBuyTicket}
            />
          </View>

          <View style={styles.recommendationsHeader}>
            <Text style={styles.recommendationsTitle}>
              VOCÊ TAMBÉM PODE GOSTAR
            </Text>
          </View>

          <ScrollView
            horizontal
            showsHorizontalScrollIndicator={false}
            contentContainerStyle={styles.recommendationsList}
          >
            {show.recommendations.map((recommendation) => (
              <RelatedShowCard
                key={recommendation.id}
                recommendation={recommendation}
                onPress={() =>
                  navigation.navigate('ShowDetails', { showId: recommendation.id })
                }
              />
            ))}
          </ScrollView>
        </View>
      </ScrollView>

      <BottomTabBar
        active="home"
        onPressTab={(key) => {
          if (key === 'home') navigation.navigate('Home');
          else if (key === 'search') navigation.navigate('Search');
          else if (key === 'favorites') navigation.navigate('Favorites');
          else if (key === 'profile') navigation.navigate('Profile');
        }}
      />
    </SafeAreaView>
  );
}

function makeStyles(c: AppColors) {
  return StyleSheet.create({
    safeArea: { flex: 1, backgroundColor: c.background },
    loadingContainer: { flex: 1, backgroundColor: c.background, alignItems: 'center', justifyContent: 'center' },
    errorText: { color: c.error, fontSize: 16, fontWeight: '600' },
    scrollContent: { paddingBottom: 32 },
    heroWrapper: { width: '100%', height: 340, backgroundColor: c.surface },
    hero: { width: '100%', height: '100%' },
    heroOverlay: { position: 'absolute', left: 0, right: 0, bottom: 0, height: 80, backgroundColor: c.background, opacity: 0.45 },
    heroActions: { position: 'absolute', top: Platform.OS === 'ios' ? 12 : 24, left: 18, right: 18, flexDirection: 'row', justifyContent: 'space-between' },
    iconButton: { width: 42, height: 42, borderRadius: 21, backgroundColor: 'rgba(255, 255, 255, 0.95)', alignItems: 'center', justifyContent: 'center' },
    heroIcon: { width: 18, height: 18, tintColor: '#111' },
    heroIconHeartActive: { tintColor: c.error },
    content: { paddingHorizontal: 22, paddingTop: 18 },
    chipsRow: { flexDirection: 'row', gap: 10, marginBottom: 18 },
    title: { color: c.text, fontSize: 36, fontWeight: '800', fontFamily: Platform.OS === 'ios' ? 'Georgia' : 'serif', marginBottom: 12 },
    ratingWrapper: { marginBottom: 18 },
    description: { color: c.muted, fontSize: 15, lineHeight: 22, marginBottom: 22 },
    detailsCard: { flexDirection: 'row', alignItems: 'stretch', borderTopWidth: 1, borderBottomWidth: 1, borderColor: c.border, paddingVertical: 18, marginBottom: 24 },
    detailsDivider: { width: 1, height: 36, backgroundColor: c.border },
    ctaWrapper: { marginBottom: 32 },
    recommendationsHeader: { marginBottom: 16 },
    recommendationsTitle: { color: c.text, fontSize: 13, fontWeight: '800', letterSpacing: 1.2 },
    recommendationsList: { paddingRight: 22 },
  });
}
