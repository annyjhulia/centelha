/**
 * Helpers shared by the mobile catalog layer (showService,
 * searchService e recommendationService). Centraliza o tipo de resposta,
 * category normalization and access to the real catalog, avoiding duplication.
 */

import type { ShowCategory } from '../models/show';
import { apiClient } from './apiClient';

export type CatalogApiShow = {
  id: string;
  sourceItemId?: number;
  title: string;
  description?: string | null;
  startDate?: string;
  endDate?: string | null;
  genre?: string;
  genres?: string[];
  ratingAverage?: number | null;
  ratingCount?: number;
  priceFrom?: string;
  venues?: Array<{ name?: string; address?: string }>;
};

type PagedShows = {
  data: CatalogApiShow[];
  pagination: { page: number; pageSize: number; totalItems: number; totalPages: number };
};

export function normalizeText(value: string): string {
  return value
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .toLowerCase()
    .trim();
}

/** Catalog genre ("Espetáculo Musical", "Show Stand-Up", ...) → mobile category. */
export function normalizeCategory(value?: string): ShowCategory {
  const normalized = normalizeText(value ?? '');

  if (normalized.includes('danca')) return 'Dança';
  if (normalized.includes('comedia')) return 'Comédia';
  if (normalized.includes('drama') || normalized.includes('teatral')) return 'Drama';
  if (normalized.includes('infantil')) return 'Infantil';
  if (normalized.includes('classico')) return 'Clássico';
  if (normalized.includes('show')) return 'Show';

  return 'Musical';
}

const PAGE_SIZE = 100; // máximo aceito pelo backend por página.

// The catalog is small (hundreds) and stable within the session: fetches all pages once
// vez e cacheia. Evita refetch a cada tecla na busca.
let allShowsCache: Promise<CatalogApiShow[]> | null = null;

async function fetchAllShows(): Promise<CatalogApiShow[]> {
  const first = await apiClient.get<PagedShows>(`/shows?pageSize=${PAGE_SIZE}`);
  const totalPages = first.pagination.totalPages;
  if (totalPages <= 1) {
    return first.data;
  }

  // Fetches the remaining pages in parallel (instead of one by one), greatly reducing
  // the time of the first catalog load.
  const rest = await Promise.all(
    Array.from({ length: totalPages - 1 }, (_, index) =>
      apiClient.get<PagedShows>(`/shows?pageSize=${PAGE_SIZE}&page=${index + 2}`),
    ),
  );

  return [first.data, ...rest.map((page) => page.data)].flat();
}

export function listAllShows(): Promise<CatalogApiShow[]> {
  if (!allShowsCache) {
    allShowsCache = fetchAllShows().catch((error) => {
      allShowsCache = null; // permite nova tentativa após falha
      throw error;
    });
  }
  return allShowsCache;
}

/**
 * "Curated" = has a real synopsis. In the historical seed, non-curated ones have the description
 * as a copy of the title; the ones selected for the MVP have their own text.
 */
export function isCurated(show: CatalogApiShow): boolean {
  const description = (show.description ?? '').trim();
  return description.length > 0 && normalizeText(description) !== normalizeText(show.title);
}

/** Curados primeiro, preservando a ordem original dentro de cada grupo. */
export function curatedFirst(shows: CatalogApiShow[]): CatalogApiShow[] {
  return [...shows.filter(isCurated), ...shows.filter((show) => !isCurated(show))];
}
