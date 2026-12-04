import { useEffect, useState } from 'react';
import { favoritesStore } from '../services/favoritesStore';
import type { ShowSummary } from '../models/show';

export function useFavoritesViewModel() {
  const [favorites, setFavorites] = useState<ShowSummary[]>(
    favoritesStore.getAll(),
  );

  useEffect(() => {
    const unsubscribe = favoritesStore.subscribe(() => {
      setFavorites(favoritesStore.getAll());
    });
    return unsubscribe;
  }, []);

  function removeFavorite(id: string) {
    const show = favorites.find((s) => s.id === id);
    if (show) favoritesStore.toggle(show);
  }

  return { favorites, removeFavorite };
}
