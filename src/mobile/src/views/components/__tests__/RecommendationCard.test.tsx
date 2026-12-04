import React from 'react';
import { render, screen, fireEvent } from '@testing-library/react-native';
import { RecommendationCard } from '../RecommendationCard';
import type { ShowSummary } from '../../../models/show';

// Fixture mínima da vitrine; o componente lê title, category e coverImage.
const show = {
  id: 'show-1',
  title: 'O Rei Leão',
  category: 'Musical',
  coverImage: { uri: 'https://example.com/cover.jpg' },
} as ShowSummary;

describe('RecommendationCard (card de recomendação da vitrine)', () => {
  it('renderiza o título e a categoria do espetáculo', () => {
    render(<RecommendationCard show={show} />);

    expect(screen.getByText('O Rei Leão')).toBeOnTheScreen();
    expect(screen.getByText('Musical')).toBeOnTheScreen();
  });

  it('dispara a navegação (onPress) ao tocar no card', () => {
    // onPress é o mecanismo de navegação: a HomeScreen liga este callback ao
    // navigation.navigate(...) da tela de detalhes do espetáculo.
    const onPress = jest.fn();
    render(<RecommendationCard show={show} onPress={onPress} />);

    fireEvent.press(screen.getByText('O Rei Leão'));

    expect(onPress).toHaveBeenCalledTimes(1);
  });

  it('não quebra quando onPress não é informado', () => {
    render(<RecommendationCard show={show} />);

    // Sem handler, o toque é um no-op silencioso (não lança).
    expect(() => fireEvent.press(screen.getByText('O Rei Leão'))).not.toThrow();
  });
});
