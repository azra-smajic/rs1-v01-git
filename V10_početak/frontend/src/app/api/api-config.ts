import { HttpErrorResponse } from '@angular/common/http';

export const API_URL = 'https://localhost:7100';
// Samo za lokalnu vježbu: zalijepi accessToken iz Swaggera.
export const TOKEN = '';

export function apiError(err: HttpErrorResponse): string {
  if (err.status === 0) return 'API nije dostupan. Provjerite HTTPS i CORS.';
  if (err.status === 401) return 'Token nedostaje ili je istekao.';
  if (err.status === 403) return 'Potrebna je administratorska uloga.';
  const errors = err.error?.errors;
  if (Array.isArray(errors) && errors.length) {
    return errors.map(e => `${e.field}: ${e.message}`).join('; ');
  }
  return err.error?.message || `HTTP greška ${err.status}`;
}
