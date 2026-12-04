import type { ShowCategory, ShowSummary } from '../models/show';
import {
  type CatalogApiShow,
  listAllShows,
  curatedFirst,
  isCurated,
  normalizeCategory,
} from './catalogShared';
import {
  CURATED_SUMMARIES,
  CURATED_TITLES,
  normalizeShowTitle,
} from './curatedCatalog';
import { coverFor } from './showCovers';

/** Filters the curated showcase by search term and selected genre. */
function filterCurated(term: string, genre: ShowCategory | 'Todos'): ShowSummary[] {
  return CURATED_SUMMARIES.filter((show) => {
    const matchesGenre = genre === 'Todos' || show.category === genre;
    const matchesQuery = term === '' || normalizeShowTitle(show.title).includes(term);
    return matchesGenre && matchesQuery;
  });
}

/** Maps the real catalog summary to the `ShowSummary` screen model. */
function mapSummary(show: CatalogApiShow): ShowSummary {
  return {
    id: typeof show.sourceItemId === 'number' ? String(show.sourceItemId) : show.id,
    title: show.title,
    category: normalizeCategory(show.genre ?? show.genres?.[0]),
    // The catalog listing does not provide an average rating.
    rating: show.ratingAverage ?? 0,
    priceFrom: show.priceFrom ?? 'Consulte a ticketeira',
    coverImage: coverFor(show.title),
  };
}

export const searchService = {
  async getShows(query: string, genre: ShowCategory | 'Todos'): Promise<ShowSummary[]> {
    const term = normalizeShowTitle(query);
    // Vitrine curada do parceiro vem sempre primeiro, mesmo sem backend.
    const curated = filterCurated(term, genre);

    let fromCatalog: ShowSummary[] = [];
    try {
      const all = await listAllShows();
      const filtered = all.filter((show) => {
        const matchesGenre =
          genre === 'Todos' || normalizeCategory(show.genre ?? show.genres?.[0]) === genre;
        const matchesQuery = term === '' || normalizeShowTitle(show.title).includes(term);
        // Hides catalog duplicates already present in the curation.
        const notCurated = !CURATED_TITLES.has(normalizeShowTitle(show.title));
        return matchesGenre && matchesQuery && notCurated;
      });
      fromCatalog = curatedFirst(filtered).map(mapSummary);
    } catch {
      // Backend unavailable: the curated showcase guarantees content on screen.
    }

    return [...curated, ...fromCatalog];
  },

  async getUpcomingShows(): Promise<ShowSummary[]> {
    // Highlights = partner curated showcase + curated items from the historical catalog.
    let fromCatalog: ShowSummary[] = [];
    try {
      const all = await listAllShows();
      fromCatalog = all
        .filter(isCurated)
        .filter((show) => !CURATED_TITLES.has(normalizeShowTitle(show.title)))
        .map(mapSummary);
    } catch {
      // Backend unavailable: keeps only the curated showcase.
    }
    return [...CURATED_SUMMARIES, ...fromCatalog];
  },
};
