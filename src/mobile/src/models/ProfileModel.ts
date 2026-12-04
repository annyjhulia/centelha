import type { ImageSourcePropType } from 'react-native';
import { apiClient } from '../services/apiClient';
import { recommendationService } from '../services/recommendationService';

// ─── Tipos ────────────────────────────────────────────────────────────────────

export interface UserProfile {
  id: string;
  name: string;
  email: string;
  avatar?: ImageSourcePropType;
}

export interface Interest {
  id: string;
  label: string;
}

export interface Show {
  id: string;
  title: string;
  date: string;
  image?: ImageSourcePropType;
}

export interface RecommendedShow {
  id: string;
  title: string;
  image?: ImageSourcePropType;
}

export type RecommendationOrigin = 'personalized' | 'catalogFallback' | 'empty';

export interface ProfileData {
  user: UserProfile;
  interests: Interest[];
  showHistory: Show[];
  recommendations: RecommendedShow[];
  recommendationsOrigin: RecommendationOrigin;
  recommendationsError: boolean;
}

// ─── Mocked data (history — not yet integrated) ──────────────────────────────

const MOCK_SHOW_HISTORY: Show[] = [
  {
    id: '20',
    title: 'A Noviça Rebelde',
    date: '22 Out, 2023',
    image: require('../../assets/images/events/novica-rebelde.jpg'),
  },
  {
    id: '294',
    title: 'Les Misérables',
    date: '15 Nov, 2023',
    image: require('../../assets/images/events/les-miserables.jpg'),
  },
];

// Estratégias que indicam conteúdo geral do catálogo (não personalizado por usuário).
// Manter sincronizado com os valores retornados pelo recommendation-service.
const GENERAL_RECOMMENDATION_STRATEGIES = new Set(['fallback', 'popularity']);

// ─── Repository ──────────────────────────────────────────────────────────────

export interface IProfileRepository {
  getProfileData(userId: string): Promise<ProfileData>;
  updateInterests(userId: string, interests: string[]): Promise<void>;
}

export class ProfileRepository implements IProfileRepository {
  async getProfileData(_userId: string): Promise<ProfileData> {
    type ApiUserProfile = {
      id: string;
      email: string;
      name: string | null;
      preferences: string[];
    };

    // Dispara em paralelo: as duas chamadas são independentes entre si.
    const [apiProfile, recResult] = await Promise.all([
      apiClient.get<ApiUserProfile>('/auth/profile'),
      getProfileRecommendations(),
    ]);

    // Guard contra body vazio com status 200 (apiClient retorna null nesses casos).
    if (!apiProfile) throw new Error('O servidor retornou uma resposta inválida para o perfil.');

    const user: UserProfile = {
      id: apiProfile.id,
      name: apiProfile.name ?? apiProfile.email,
      email: apiProfile.email,
    };

    const interests: Interest[] = (apiProfile.preferences ?? []).map(
      (label, index) => ({ id: String(index), label })
    );

    const recommendations: RecommendedShow[] = recResult.data.map((show) => ({
      id: show.id,
      title: show.title,
      image: show.coverImage,
    }));

    const recommendationsOrigin = getRecommendationsOrigin(
      recResult.data.map((show) => show.recommendationStrategy),
    );

    return {
      user,
      interests,
      showHistory: MOCK_SHOW_HISTORY,
      recommendations,
      recommendationsOrigin,
      recommendationsError: recResult.failed,
    };
  }

  async updateInterests(_userId: string, _interests: string[]): Promise<void> {
    // Preferences update requires a Supabase user metadata PATCH — not yet implemented.
  }
}

function getRecommendationsOrigin(strategies: string[]): RecommendationOrigin {
  if (strategies.length === 0) return 'empty';

  return strategies.every((strategy) => GENERAL_RECOMMENDATION_STRATEGIES.has(strategy))
    ? 'catalogFallback'
    : 'personalized';
}

async function getProfileRecommendations(): Promise<{
  data: Awaited<ReturnType<typeof recommendationService.getPersonalizedRecommendations>>;
  failed: boolean;
}> {
  try {
    const data = await recommendationService.getPersonalizedRecommendations(8);
    return { data, failed: false };
  } catch {
    return { data: [], failed: true };
  }
}
