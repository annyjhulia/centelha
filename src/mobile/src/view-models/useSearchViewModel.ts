import { useEffect, useState } from 'react';
import type { ShowCategory, ShowSummary } from '../models/show';
import { searchService } from '../services/searchService';
import { trackingClient } from '../services/api/trackingClient';

const SEARCH_TRACK_DEBOUNCE_MS = 700;

export type GenreFilter = ShowCategory | 'Todos';

export const GENRE_FILTERS: GenreFilter[] = [
  'Todos',
  'Musical',
  'Dança',
  'Infantil',
  'Clássico',
  'Drama',
  'Comédia',
  'Show',
];

export function useSearchViewModel() {
  const [query, setQuery] = useState('');
  const [selectedGenre, setSelectedGenre] = useState<GenreFilter>('Todos');
  const [results, setResults] = useState<ShowSummary[]>([]);
  const [upcomingShows, setUpcomingShows] = useState<ShowSummary[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    searchService.getUpcomingShows().then(setUpcomingShows);
  }, []);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);

    searchService.getShows(query, selectedGenre).then((data) => {
      if (!cancelled) {
        setResults(data);
        setLoading(false);
      }
    });

    return () => {
      cancelled = true;
    };
  }, [query, selectedGenre]);

  // Telemetry: records the search ONLY after the user stops typing
  // (debounce). Disparar a cada tecla inundaria o tracking-service e poluiria
  // os logs com sub-strings ("a", "av", "ave", ..., "aventura").
  useEffect(() => {
    if (query.trim().length === 0) return;
    const handle = setTimeout(() => {
      trackingClient.search(query);
    }, SEARCH_TRACK_DEBOUNCE_MS);
    return () => clearTimeout(handle);
  }, [query]);

  return {
    query,
    setQuery,
    selectedGenre,
    setSelectedGenre,
    results,
    upcomingShows,
    loading,
  };
}
