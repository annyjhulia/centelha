import type { ShowSummary } from '../models/show';
import { apiClient } from './apiClient';
import { searchService } from './searchService';
import { session } from './session';
import { showService } from './showService';
import { type CatalogApiShow, normalizeCategory } from './catalogShared';
import { coverFor } from './showCovers';

type RecommendationApiItem = {
  itemId: string;
  rank: number;
  score: number;
};

type RecommendationsApiResponse = {
  userId: string;
  strategy: string;
  count: number;
  items: RecommendationApiItem[];
};

export type RecommendationLocation = {
  latitude: number;
  longitude: number;
};

export type PersonalizedRecommendation = ShowSummary & {
  sourceItemId?: number;
  recommendationRank: number;
  recommendationScore: number;
  recommendationStrategy: string;
};

type CatalogShowSummary = ShowSummary & {
  sourceItemId?: number;
};

const DEFAULT_USER_ID = 'mobile-anonymous';

/** Resolves a recommended item (historical id) in the real catalog, via /shows/source/{id}. */
async function resolveRecommendedShow(
  item: RecommendationApiItem,
  strategy: string,
): Promise<PersonalizedRecommendation | null> {
  try {
    const show = await apiClient.get<CatalogApiShow>(
      `/shows/source/${encodeURIComponent(item.itemId)}`,
    );
    return {
      id: typeof show.sourceItemId === 'number' ? String(show.sourceItemId) : show.id,
      sourceItemId: show.sourceItemId,
      title: show.title,
      category: normalizeCategory(show.genre ?? show.genres?.[0]),
      rating: show.ratingAverage ?? 0,
      priceFrom: show.priceFrom ?? 'Consulte a ticketeira',
      coverImage: coverFor(show.title),
      recommendationRank: item.rank,
      recommendationScore: item.score,
      recommendationStrategy: strategy,
    };
  } catch {
    return null;
  }
}

/** Catalog fallback (top-N) used only when the engine returns no recommendations. */
async function getCatalogTopN(top: number): Promise<PersonalizedRecommendation[]> {
  const [featured, listed] = await Promise.all([
    showService.getFeaturedShows(),
    searchService.getShows('', 'Todos'),
  ]);

  const byId = new Map<string, CatalogShowSummary>();
  for (const show of [...featured, ...listed]) {
    byId.set(show.id, {
      id: show.id,
      title: show.title,
      category: show.category,
      rating: show.rating,
      priceFrom: show.priceFrom,
      coverImage: show.coverImage,
    });
  }

  return [...byId.values()].slice(0, top).map((show, index) => ({
    ...show,
    recommendationRank: index + 1,
    recommendationScore: 0,
    recommendationStrategy: 'fallback',
  }));
}

export const recommendationService = {
  async getPersonalizedRecommendations(
    top = 8,
    location?: RecommendationLocation,
  ): Promise<PersonalizedRecommendation[]> {
    const userId = session.getUser()?.id ?? DEFAULT_USER_ID;
    const params = new URLSearchParams({
      userId,
      top: String(top),
    });

    if (location) {
      params.set('lat', String(location.latitude));
      params.set('lon', String(location.longitude));
    }

    let payload: RecommendationsApiResponse;
    try {
      payload = await apiClient.get<RecommendationsApiResponse>(`/recommendations?${params.toString()}`);
    } catch {
      payload = { userId, strategy: 'fallback', count: 0, items: [] };
    }

    // Resolves each engine recommendation in the real catalog (historical id → /shows/source).
    if (payload.items.length > 0) {
      const resolved = (
        await Promise.all(payload.items.map((item) => resolveRecommendedShow(item, payload.strategy)))
      )
        .filter((rec): rec is PersonalizedRecommendation => rec !== null)
        .sort((a, b) => a.recommendationRank - b.recommendationRank);

      if (resolved.length > 0) {
        return resolved.slice(0, top);
      }
    }

    // Only reaches here if the engine returned nothing resolvable.
    return getCatalogTopN(top);
  },
};
