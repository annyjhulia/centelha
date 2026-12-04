import type { ImageSourcePropType } from 'react-native';

export type ShowCategory =
  | 'Musical'
  | 'Dança'
  | 'Comédia'
  | 'Drama'
  | 'Infantil'
  | 'Clássico'
  | 'Show';

export type ShowSummary = {
  id: string;
  title: string;
  category: ShowCategory;
  rating: number;
  priceFrom: string;
  coverImage: ImageSourcePropType;
};

export type Recommendation = {
  id: string;
  title: string;
  category: ShowCategory;
  image: ImageSourcePropType;
};

export type Show = {
  id: string;
  title: string;
  category: ShowCategory;
  duration: string;
  ageRating: string;
  rating: number;
  ratingCount: number;
  description: string;
  dateRange: string;
  venue: string;
  priceFrom: string;
  coverImage: ImageSourcePropType;
  recommendations: Recommendation[];
};
