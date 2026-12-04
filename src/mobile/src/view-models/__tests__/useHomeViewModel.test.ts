import { renderHook, waitFor } from '@testing-library/react-native';
import { useHomeViewModel } from '../useHomeViewModel';
import { recommendationService } from '../../services/recommendationService';
import { searchService } from '../../services/searchService';
import { showService } from '../../services/showService';

// A vitrine (Home) depende de três serviços; são dublês para isolar a LÓGICA do ViewModel
// (estados de carregamento, sucesso e falha), sem rede.
jest.mock('../../services/recommendationService', () => ({
  recommendationService: { getPersonalizedRecommendations: jest.fn() },
}));
jest.mock('../../services/searchService', () => ({
  searchService: { getUpcomingShows: jest.fn(), getShows: jest.fn() },
}));
jest.mock('../../services/showService', () => ({
  showService: { getFeaturedShows: jest.fn() },
}));

const recs = recommendationService.getPersonalizedRecommendations as jest.Mock;
const getShows = searchService.getShows as jest.Mock;
const getUpcoming = searchService.getUpcomingShows as jest.Mock;
const getFeatured = showService.getFeaturedShows as jest.Mock;

beforeEach(() => {
  jest.clearAllMocks();
  // Defaults neutros; cada teste sobrescreve o que lhe interessa.
  recs.mockResolvedValue([]);
  getShows.mockResolvedValue([]);
  getUpcoming.mockResolvedValue([]);
  getFeatured.mockResolvedValue([]);
});

describe('useHomeViewModel (lógica da vitrine)', () => {
  it('inicia com gênero "Musical" e consulta os shows desse gênero', async () => {
    const { result } = renderHook(() => useHomeViewModel());

    expect(result.current.selectedGenre).toBe('Musical');
    await waitFor(() => expect(result.current.loading).toBe(false));
    expect(getShows).toHaveBeenCalledWith('', 'Musical');
  });

  it('carrega as recomendações personalizadas no estado (cenário positivo)', async () => {
    recs.mockResolvedValue([
      { id: 'r1', title: 'Show A', category: 'Musical' },
      { id: 'r2', title: 'Show B', category: 'Drama' },
    ]);

    const { result } = renderHook(() => useHomeViewModel());

    await waitFor(() => expect(result.current.recommendationsLoading).toBe(false));
    expect(result.current.recommendations).toHaveLength(2);
    expect(recs).toHaveBeenCalledWith(8, undefined);
  });

  it('em falha do serviço de recomendação, mantém lista vazia e encerra o loading (cenário negativo)', async () => {
    recs.mockRejectedValue(new Error('network down'));

    const { result } = renderHook(() => useHomeViewModel());

    await waitFor(() => expect(result.current.recommendationsLoading).toBe(false));
    expect(result.current.recommendations).toEqual([]);
  });

  it('limita o "em cartaz" aos 4 primeiros resultados', async () => {
    getShows.mockResolvedValue([
      { id: '1' }, { id: '2' }, { id: '3' }, { id: '4' }, { id: '5' },
    ]);

    const { result } = renderHook(() => useHomeViewModel());

    await waitFor(() => expect(result.current.loading).toBe(false));
    expect(result.current.nowShowing).toHaveLength(4);
  });

  it('não envia localização quando ela ainda não foi resolvida', async () => {
    const { result } = renderHook(() => useHomeViewModel({ locationResolved: false }));

    // Aguarda os efeitos estáticos sem disparar o de recomendação.
    await waitFor(() => expect(getFeatured).toHaveBeenCalled());
    expect(recs).not.toHaveBeenCalled();
  });
});
