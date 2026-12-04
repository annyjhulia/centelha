export const darkColors = {
  background: '#000000',
  surface: '#151617',
  surfaceSoft: '#1A1B1D',
  border: '#2B2C2F',
  text: '#FFFFFF',
  muted: '#8F9095',
  placeholder: '#5F6065',
  primary: '#2F80ED',
  error: '#FF5A5F',
};

export const lightColors = {
  background: '#F2F2F7',
  surface: '#FFFFFF',
  surfaceSoft: '#E5E5EA',
  border: '#C7C7CC',
  text: '#000000',
  muted: '#6C6C70',
  placeholder: '#AEAEB2',
  primary: '#2F80ED',
  error: '#FF3B30',
};

// Compatibilidade retroativa — componentes que importam `colors` diretamente
export const colors = darkColors;

export type AppColors = typeof darkColors;
