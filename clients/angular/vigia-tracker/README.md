# vigia-tracker (Angular)

SDK de captura de erros e trilha de ações (breadcrumbs) para apps Angular.

- `src/vigia-tracker.ts` — núcleo agnóstico (sem Angular): trilha + envio + instrumentação
  de navegador (erros globais, cliques, console).
- `src/angular.ts` — adaptadores: `provideVigia` (standalone/Angular 19),
  `provedoresVigia` (NgModule/Angular 17), `VigiaErrorHandler`, `vigiaInterceptor` e o token `VIGIA`.

Guia completo de uso (17 e 19): [`docs/integracao-angular.md`](../../../docs/integracao-angular.md).
