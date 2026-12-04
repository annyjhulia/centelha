import { useEffect, useState } from 'react';
import { darkColors, lightColors, type AppColors } from '../theme/colors';

export type ThemeOption = 'dark' | 'light' | 'system';

let currentTheme: ThemeOption = 'dark';
let currentColors: AppColors = darkColors;
const listeners = new Set<() => void>();

export const themeStore = {
  getTheme: (): ThemeOption => currentTheme,
  getColors: (): AppColors => currentColors,

  setTheme: (theme: ThemeOption) => {
    currentTheme = theme;
    currentColors = theme === 'light' ? lightColors : darkColors;
    listeners.forEach((l) => l());
  },

  subscribe: (listener: () => void): (() => void) => {
    listeners.add(listener);
    return () => listeners.delete(listener);
  },
};

/** Hook — returns the current theme colors and reacts to changes */
export function useColors(): AppColors {
  const [colors, setColors] = useState<AppColors>(themeStore.getColors());

  useEffect(() => {
    return themeStore.subscribe(() => setColors(themeStore.getColors()));
  }, []);

  return colors;
}
