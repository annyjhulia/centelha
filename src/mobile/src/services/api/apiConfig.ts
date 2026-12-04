import { API_BASE_URL } from '../../config/api';

export { API_BASE_URL };

export function endpoint(path: string): string {
  const base = API_BASE_URL.replace(/\/+$/, '');
  const rel = path.replace(/^\/+/, '');
  return `${base}/${rel}`;
}
