import { HttpInterceptorFn } from '@angular/common/http';

/**
 * Envia credenciais do navegador (necessário para o Windows Auth / Negotiate no corporativo).
 * Em dev (auth simulada) é inofensivo.
 */
export const credenciaisInterceptor: HttpInterceptorFn = (req, next) =>
  next(req.clone({ withCredentials: true }));
