import { useState, useEffect } from 'react';
import { recommendationService } from '../services/recommendationService';
import { searchService } from '../services/searchService';
import { showService } from '../services/showService';
import type { PersonalizedRecommendation, RecommendationLocation } from '../services/recommendationService';
import type { ShowSummary } from '../models/show';
import type { Show } from '../models/show';

export const HOME_GENRE_FILTERS = ['Musical', 'Dança', 'Infantil', 'Drama', 'Comédia', 'Show'];

type UseHomeViewModelParams = {
  recommendationLocation?: RecommendationLocation;
  locationResolved?: boolean;
};

export function useHomeViewModel({
  recommendationLocation,
  locationResolved = true,
}: UseHomeViewModelParams = {}) {
  const [featuredShows, setFeaturedShows] = useState<Show[]>([]);
  const [recommendations, setRecommendations] = useState<PersonalizedRecommendation[]>([]);
  const [nowShowing, setNowShowing] = useState<ShowSummary[]>([]);
  const [highlights, setHighlights] = useState<ShowSummary[]>([]);
  const [selectedGenre, setSelectedGenre] = useState('Musical');
  const [loading, setLoading] = useState(true);
  const [recommendationsLoading, setRecommendationsLoading] = useState(true);

  // Loads featured and highlights only once.
  useEffect(() => {
    async function loadStatic() {
      try {
        const [featured, upcoming] = await Promise.all([
          showService.getFeaturedShows(),
          searchService.getUpcomingShows(),
        ]);
        setFeaturedShows(featured);
        setHighlights(upcoming);
      } catch {
        setFeaturedShows([]);
        setHighlights([]);
      }
    }
    loadStatic();
  }, []);

  // Recomendacoes esperam a localizacao resolver para enviar lat/lon apenas quando reais.
  useEffect(() => {
    let active = true;
    if (!locationResolved) return;

    setRecommendationsLoading(true);
    recommendationService
      .getPersonalizedRecommendations(8, recommendationLocation)
      .then((personalized) => {
        if (active) {
          setRecommendations(personalized);
        }
      })
      .catch(() => {
        if (active) {
          setRecommendations([]);
        }
      })
      .finally(() => {
        if (active) {
          setRecommendationsLoading(false);
        }
      });

    return () => {
      active = false;
    };
  }, [
    locationResolved,
    recommendationLocation?.latitude,
    recommendationLocation?.longitude,
  ]);

  // Reloads the "Now playing" list whenever the selected genre changes
  useEffect(() => {
    let active = true;
    setLoading(true);

    searchService
      .getShows('', selectedGenre as any)
      .then((shows) => {
        if (active) {
          setNowShowing(shows.slice(0, 4));
          setLoading(false);
        }
      })
      .catch(() => {
        if (active) {
          setNowShowing([]);
          setLoading(false);
        }
      });

    return () => { active = false; };
  }, [selectedGenre]);

  return {
    featuredShows,
    recommendations,
    recommendationsLoading,
    nowShowing,
    highlights,
    selectedGenre,
    setSelectedGenre,
    loading,
  };
}
