import type { Show } from '../models/show';
import { apiClient } from './apiClient';
import {
  type CatalogApiShow,
  normalizeText,
  normalizeCategory,
} from './catalogShared';
import { CURATED_SHOWS, curatedShowById } from './curatedCatalog';
import { coverFor } from './showCovers';

function wait(milliseconds: number) {
  return new Promise<void>((resolve) => {
    setTimeout(() => resolve(), milliseconds);
  });
}

function formatShortDate(value?: string | null): string {
  if (!value) return '';

  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return '';

  const day = String(date.getUTCDate()).padStart(2, '0');
  const month = String(date.getUTCMonth() + 1).padStart(2, '0');
  const year = date.getUTCFullYear();
  return `${day}/${month}/${year}`;
}

function formatDateRange(startDate?: string, endDate?: string | null): string {
  const start = formatShortDate(startDate);
  const end = formatShortDate(endDate);

  if (start && end) return `${start} - ${end}`;
  if (start) return `A partir de ${start}`;
  return 'Temporada a confirmar';
}

function mapCatalogShow(show: CatalogApiShow): Show {
  // The catalog does not provide duration/rating/price; we do not invent values.
  // The historical seed description is a copy of the title — in that case it stays empty.
  const hasRealDescription =
    !!show.description && normalizeText(show.description) !== normalizeText(show.title);

  return {
    id: typeof show.sourceItemId === 'number' ? String(show.sourceItemId) : show.id,
    title: show.title,
    category: normalizeCategory(show.genre ?? show.genres?.[0]),
    duration: '—',
    ageRating: '—',
    rating: show.ratingAverage ?? 0,
    ratingCount: show.ratingCount ?? 0,
    description: hasRealDescription ? (show.description as string) : '',
    dateRange: formatDateRange(show.startDate, show.endDate),
    venue: show.venues?.[0]?.name ?? '—',
    priceFrom: show.priceFrom ?? 'Consulte a ticketeira',
    coverImage: coverFor(show.title),
    recommendations: [],
  };
}

const noviceRebelde: Show = {
  id: '20',
  title: 'A Noviça Rebelde',
  category: 'Musical',
  duration: '2h 40min',
  ageRating: 'Livre',
  rating: 4.8,
  ratingCount: 312,
  description:
    'A clássica história de Maria, uma jovem noviça que vai trabalhar como governanta na casa do Capitão Von Trapp e transforma a vida da família com música, coragem e amor enquanto a Áustria vive os dias que antecedem a Segunda Guerra.',
  dateRange: '15 Set – 18 Dez',
  venue: 'Teatro Municipal SP',
  priceFrom: 'A partir de R$ 120',
  coverImage: require('../../assets/images/events/novica-rebelde.jpg'),
  recommendations: [
    { id: '288', title: 'Lago dos Cisnes', category: 'Dança', image: require('../../assets/images/events/lago-cisnes.jpg') },
    { id: '294', title: 'Les Misérables', category: 'Musical', image: require('../../assets/images/events/les-miserables.jpg') },
    { id: '14', title: 'A Cor Púrpura', category: 'Musical', image: require('../../assets/images/events/cor-purpura.jpg') },
    { id: '121', title: 'Romeu e Julieta', category: 'Dança', image: require('../../assets/images/events/romeu-julieta.jpg') },
    { id: '195', title: 'Elis, A Musical', category: 'Musical', image: require('../../assets/images/events/elis-musical.jpg') },
    { id: '344', title: 'Musical Hairspray', category: 'Musical', image: require('../../assets/images/events/hairspray.jpg') },
    { id: '456', title: 'Renato Russo, O Musical', category: 'Musical', image: require('../../assets/images/events/renato-russo.jpg') },
    { id: '78', title: 'Bibi, Uma Vida em Musical', category: 'Musical', image: require('../../assets/images/events/bibi-musical.jpg') },
  ],
};

const lesMiserables: Show = {
  id: '294',
  title: 'Les Misérables',
  category: 'Musical',
  duration: '2h 50min',
  ageRating: '12+',
  rating: 4.9,
  ratingCount: 428,
  description:
    'A épica história de Jean Valjean e sua busca por redenção na França do século XIX. Um musical grandioso que emociona plateias ao redor do mundo há décadas.',
  dateRange: '10 Out – 15 Jan',
  venue: 'Teatro Alfa SP',
  priceFrom: 'A partir de R$ 140',
  coverImage: require('../../assets/images/events/les-miserables.jpg'),
  recommendations: [
    { id: '20', title: 'A Noviça Rebelde', category: 'Musical', image: require('../../assets/images/events/novica-rebelde.jpg') },
    { id: '14', title: 'A Cor Púrpura', category: 'Musical', image: require('../../assets/images/events/cor-purpura.jpg') },
    { id: '344', title: 'Musical Hairspray', category: 'Musical', image: require('../../assets/images/events/hairspray.jpg') },
  ],
};

const hairspray: Show = {
  id: '344',
  title: 'Musical Hairspray',
  category: 'Musical',
  duration: '2h 20min',
  ageRating: 'Livre',
  rating: 4.7,
  ratingCount: 215,
  description:
    'Baltimore, anos 60. Tracy Turnblad sonha em dançar no programa de TV mais popular da cidade e lutar pela igualdade racial. Um musical cheio de energia, cor e mensagens poderosas.',
  dateRange: '01 Nov – 31 Mar',
  venue: 'Teatro Bradesco SP',
  priceFrom: 'A partir de R$ 90',
  coverImage: require('../../assets/images/events/hairspray.jpg'),
  recommendations: [
    { id: '20', title: 'A Noviça Rebelde', category: 'Musical', image: require('../../assets/images/events/novica-rebelde.jpg') },
    { id: '294', title: 'Les Misérables', category: 'Musical', image: require('../../assets/images/events/les-miserables.jpg') },
    { id: '288', title: 'Lago dos Cisnes', category: 'Dança', image: require('../../assets/images/events/lago-cisnes.jpg') },
  ],
};

const lagoCisnes: Show = {
  id: '288',
  title: 'Lago dos Cisnes',
  category: 'Dança',
  duration: '2h 10min',
  ageRating: 'Livre',
  rating: 4.8,
  ratingCount: 189,
  description:
    'O balé clássico mais amado do mundo. A princesa Odette é transformada em cisne por um feiticeiro maligno e só o amor verdadeiro pode quebrar o encanto. Tchaikovsky em sua forma mais sublime.',
  dateRange: '05 Set – 20 Dez',
  venue: 'Teatro Municipal RJ',
  priceFrom: 'A partir de R$ 110',
  coverImage: require('../../assets/images/events/lago-cisnes.jpg'),
  recommendations: [
    { id: '121', title: 'Romeu e Julieta', category: 'Dança', image: require('../../assets/images/events/romeu-julieta.jpg') },
    { id: '294', title: 'Les Misérables', category: 'Musical', image: require('../../assets/images/events/les-miserables.jpg') },
    { id: '20', title: 'A Noviça Rebelde', category: 'Musical', image: require('../../assets/images/events/novica-rebelde.jpg') },
  ],
};

const FEATURED_SHOWS: Show[] = [noviceRebelde, lesMiserables, hairspray, lagoCisnes];

export const showService = {
  async getShowById(id: string): Promise<Show> {
    // Show from the curated showcase (textual id): full detail already bundled.
    const curated = curatedShowById(id);
    if (curated) {
      return curated;
    }

    // Numeric IDs come from recommendations (historical id): resolves the real detail
    // from the catalog via /shows/source/{id}.
    if (/^\d+$/.test(id)) {
      try {
        const realShow = await apiClient.get<CatalogApiShow>(`/shows/source/${id}`);
        return mapCatalogShow(realShow);
      } catch {
        // Keeps the local fallback for offline navigation or an unavailable backend.
      }
    }

    await wait(400);
    return FEATURED_SHOWS.find((s) => s.id === id) ?? noviceRebelde;
  },

  async getFeaturedShow(): Promise<Show> {
    return CURATED_SHOWS[0] ?? noviceRebelde;
  },

  async getFeaturedShows(): Promise<Show[]> {
    // Hero da Home: vitrine curada do parceiro (sinopse + imagem reais).
    return CURATED_SHOWS.slice(0, 6);
  },
};
