// Adaptadores Angular para o VigiaTracker. Compatível com Angular 17 e 19.
import {
  APP_INITIALIZER,
  ErrorHandler,
  EnvironmentProviders,
  InjectionToken,
  Injectable,
  Provider,
  inject,
  makeEnvironmentProviders,
} from '@angular/core';
import { HttpInterceptorFn } from '@angular/common/http';
import { Router, NavigationEnd } from '@angular/router';
import { filter, tap } from 'rxjs';
import { VigiaConfig, VigiaTracker } from './vigia-tracker';

export const VIGIA = new InjectionToken<VigiaTracker>('VigiaTracker');

/** ErrorHandler que reporta exceções não tratadas ao Vigia. */
@Injectable()
export class VigiaErrorHandler implements ErrorHandler {
  private readonly tracker = inject(VIGIA);
  handleError(erro: unknown): void {
    this.tracker.capturarErro(erro);
    console.error(erro);
  }
}

/** Interceptor (Angular 17+/19) que registra chamadas HTTP na trilha. */
export const vigiaInterceptor: HttpInterceptorFn = (req, next) => {
  const tracker = inject(VIGIA);
  return next(req).pipe(
    tap({
      next: (ev: any) => {
        if (ev?.status !== undefined) {
          tracker.registrarBreadcrumb('rede', `${req.method} ${req.urlWithParams}`, `HTTP ${ev.status}`);
        }
      },
      error: (e: any) => {
        tracker.registrarBreadcrumb('rede', `${req.method} ${req.urlWithParams}`, `HTTP ${e?.status ?? 'falha'}`);
      },
    }),
  );
};

/**
 * Provê o Vigia para apps STANDALONE (Angular 19):
 *   bootstrapApplication(App, { providers: [
 *     provideHttpClient(withInterceptors([vigiaInterceptor])),
 *     ...provideVigia({ apiBase: '...', sistema: 'MeuApp' }),
 *   ]});
 */
export function provideVigia(config: VigiaConfig): EnvironmentProviders {
  const tracker = new VigiaTracker(config);
  tracker.instrumentarNavegador();

  return makeEnvironmentProviders([
    { provide: VIGIA, useValue: tracker },
    { provide: ErrorHandler, useClass: VigiaErrorHandler },
    {
      provide: APP_INITIALIZER,
      multi: true,
      useFactory: () => {
        const router = inject(Router);
        return () => {
          router.events
            .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd))
            .subscribe((e) => tracker.registrarBreadcrumb('navegacao', e.urlAfterRedirects));
        };
      },
    },
  ]);
}

/** Providers para apps com NgModule (Angular 17): coloque em AppModule.providers. */
export function provedoresVigia(config: VigiaConfig): Provider[] {
  const tracker = new VigiaTracker(config);
  tracker.instrumentarNavegador();
  return [
    { provide: VIGIA, useValue: tracker },
    { provide: ErrorHandler, useClass: VigiaErrorHandler },
  ];
}
