import { useEffect, useState } from 'react';
import { Linking } from 'react-native';
import type { Show } from '../models/show';
import { showService } from '../services/showService';
import { favoritesStore } from '../services/favoritesStore';
import { trackingClient } from '../services/api/trackingClient';

type UseShowDetailsViewModelParams = {
  showId?: string;
};

export function useShowDetailsViewModel({
  showId,
}: UseShowDetailsViewModelParams = {}) {
  const [show, setShow] = useState<Show | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [isFavorite, setIsFavorite] = useState(false);

  useEffect(() => {
    let isMounted = true;

    async function loadShow() {
      setLoading(true);
      setError('');

      try {
        const data = showId
          ? await showService.getShowById(showId)
          : await showService.getFeaturedShow();

        if (isMounted) {
          setShow(data);
          setIsFavorite(favoritesStore.has(data.id));
          // Telemetry: details view. Fires AFTER ensuring
          // que o show foi carregado com sucesso, evitando logar erros de fetch.
          trackingClient.view(data.id);
        }
      } catch {
        if (isMounted) {
          setError('Não foi possível carregar o espetáculo.');
        }
      } finally {
        if (isMounted) {
          setLoading(false);
        }
      }
    }

    loadShow();

    return () => {
      isMounted = false;
    };
  }, [showId]);

  // Sincroniza com o store caso outro lugar altere
  useEffect(() => {
    const unsubscribe = favoritesStore.subscribe(() => {
      if (show) setIsFavorite(favoritesStore.has(show.id));
    });
    return unsubscribe;
  }, [show]);

  function toggleFavorite() {
    if (!show) return;
    favoritesStore.toggle({
      id: show.id,
      title: show.title,
      category: show.category,
      rating: show.rating,
      priceFrom: show.priceFrom,
      coverImage: show.coverImage,
    });
    setIsFavorite(favoritesStore.has(show.id));
  }

  async function handleBuyTicket() {
    // Telemetry: clicking the purchase link is the strongest conversion signal
    // (Arquitetura §3, peso=5 no KNN). Dispara ANTES do Linking.openURL — se o
    // the app loses focus to the external browser, the event has already been sent.
    if (show) trackingClient.buyLink(show.id);

    const url = 'https://www.sympla.com.br/';
    const canOpen = await Linking.canOpenURL(url);
    if (canOpen) {
      await Linking.openURL(url);
    }
  }

  return {
    show,
    loading,
    error,
    isFavorite,
    toggleFavorite,
    handleBuyTicket,
  };
}
