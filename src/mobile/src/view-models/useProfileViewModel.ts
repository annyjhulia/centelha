/**
 * useProfileViewModel.ts
 * Camada ViewModel — gerencia estado da UI e orquestra chamadas ao Model.
 */

import { useState, useCallback, useEffect, useRef } from 'react';
import {
  ProfileData,
  UserProfile,
  Interest,
  Show,
  RecommendedShow,
  RecommendationOrigin,
  IProfileRepository,
  ProfileRepository,
} from '../models/ProfileModel';
import { AuthError } from '../services/apiClient';

// ─── Types exposed to the View ────────────────────────────────────────────────

export interface ProfileUIState {
  isLoading: boolean;
  error: string | null;
  sessionExpired: boolean;
  user: UserProfile | null;
  interests: Interest[];
  showHistory: Show[];
  recommendations: RecommendedShow[];
  recommendationsOrigin: RecommendationOrigin;
  recommendationsError: boolean;
}

export interface ProfileActions {
  onEditProfile: () => void;
  onEditInterests: () => void;
  onShowPress: (show: Show) => void;
  onRecommendationPress: (show: RecommendedShow) => void;
  onSettingsPress: () => void;
  refresh: () => Promise<void>;
}

// ─── Hook ─────────────────────────────────────────────────────────────────────

export function useProfileViewModel(
  userId: string = '1',
  repository?: IProfileRepository,
): [ProfileUIState, ProfileActions] {
  // useRef ensures the repository instance is created only once,
  // evitando que um novo objeto a cada render cause loop infinito no useCallback.
  const repositoryRef = useRef<IProfileRepository>(repository ?? new ProfileRepository());

  const [uiState, setUiState] = useState<ProfileUIState>({
    isLoading: true,
    error: null,
    sessionExpired: false,
    user: null,
    interests: [],
    showHistory: [],
    recommendations: [],
    recommendationsOrigin: 'empty',
    recommendationsError: false,
  });

  const loadProfile = useCallback(async () => {
    setUiState((prev) => ({ ...prev, isLoading: true, error: null }));
    try {
      const data: ProfileData = await repositoryRef.current.getProfileData(userId);
      setUiState({
        isLoading: false,
        error: null,
        sessionExpired: false,
        user: data.user,
        interests: data.interests,
        showHistory: data.showHistory,
        recommendations: data.recommendations,
        recommendationsOrigin: data.recommendationsOrigin,
        recommendationsError: data.recommendationsError,
      });
    } catch (err) {
      if (err instanceof AuthError) {
        // Sessão expirada sem possibilidade de refresh — sinaliza a View para
        // redirecionar ao Login em vez de exibir um botão de retry inútil.
        setUiState((prev) => ({
          ...prev,
          isLoading: false,
          sessionExpired: true,
        }));
        return;
      }
      setUiState((prev) => ({
        ...prev,
        isLoading: false,
        error: 'Não foi possível carregar o perfil. Tente novamente.',
      }));
    }
  }, [userId]);

  useEffect(() => {
    loadProfile();
  }, [loadProfile]);

  const actions: ProfileActions = {
    onEditProfile: () => console.log('[ViewModel] Navegar → EditProfile'),
    onEditInterests: () => console.log('[ViewModel] Navegar → EditInterests'),
    onShowPress: (show) => console.log('[ViewModel] Show selecionado:', show.title),
    onRecommendationPress: (show) => console.log('[ViewModel] Recomendação:', show.title),
    onSettingsPress: () => console.log('[ViewModel] Navegar → Settings'),
    refresh: loadProfile,
  };

  return [uiState, actions];
}
