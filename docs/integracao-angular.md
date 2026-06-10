# Integração — apps Angular (17 e 19)

Como capturar erros e a **trilha de ações** (breadcrumbs) de um app Angular usando
`clients/angular/vigia-tracker`. O núcleo (`src/vigia-tracker.ts`) não depende de Angular;
`src/angular.ts` traz os adaptadores.

Copie a pasta `vigia-tracker/src` para o seu app (ex.: `src/app/vigia/`) ou publique como
lib interna. O tracker já instrumenta automaticamente: **erros globais**, **promessas
rejeitadas**, **cliques** e **console.error**. Navegação e HTTP entram via adaptadores.

---

## Angular 19 (standalone) — recomendado

`main.ts`:

```ts
import { bootstrapApplication } from '@angular/platform-browser';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideVigia, vigiaInterceptor } from './app/vigia/angular';
import { AppComponent } from './app/app.component';

bootstrapApplication(AppComponent, {
  providers: [
    provideHttpClient(withInterceptors([vigiaInterceptor])), // breadcrumbs de rede
    ...provideVigia({
      apiBase: 'http://vigia.intra/api',
      sistema: 'PortalCliente',
      ambiente: 'Producao',
      usuario: () => localStorage.getItem('usuario'), // opcional
    }),
  ],
});
```

`provideVigia` já registra o `VigiaErrorHandler` (captura exceções não tratadas) e passa a
gravar cada navegação de rota na trilha. Pronto.

---

## Angular 17 (NgModule)

`app.module.ts`:

```ts
import { provedoresVigia } from './vigia/angular';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { vigiaInterceptorClasse } from './vigia/angular-17'; // ver nota abaixo

@NgModule({
  // ...
  providers: [
    ...provedoresVigia({ apiBase: 'http://vigia.intra/api', sistema: 'PortalCliente' }),
  ],
})
export class AppModule {}
```

`provedoresVigia(...)` registra o `VigiaErrorHandler` e instrumenta o navegador. Para a
trilha de navegação no NgModule, injete o `Router` no `AppComponent` e chame:

```ts
this.router.events
  .pipe(filter(e => e instanceof NavigationEnd))
  .subscribe(e => this.vigia.registrarBreadcrumb('navegacao', (e as NavigationEnd).urlAfterRedirects));
```

> **Interceptor no Angular 17:** se o app ainda usa `HttpClientModule` (interceptores de
> classe), envolva `vigiaInterceptor` num `HttpInterceptor` de classe, ou migre para
> `provideHttpClient(withInterceptors([vigiaInterceptor]))` (suportado no 17+). A função
> `vigiaInterceptor` em `angular.ts` serve aos dois desde que use `provideHttpClient`.

---

## Envio manual e breadcrumbs customizados

```ts
import { inject } from '@angular/core';
import { VIGIA } from './vigia/angular';

const vigia = inject(VIGIA);

vigia.registrarBreadcrumb('acao', 'Abriu modal de pagamento');
try { /* ... */ } catch (e) { vigia.capturarErro(e, { tela: 'pagamento' }); }
vigia.registrar('Aviso', 'Token perto de expirar');
```

## O que vai na trilha

| Tipo | Origem |
|------|--------|
| `navegacao` | mudanças de rota (Router) |
| `clique` | cliques (seletor/id/texto do alvo) |
| `rede` | chamadas HTTP (método, URL, status) via `vigiaInterceptor` |
| `console` | `console.error` |
| (livre) | `registrarBreadcrumb(tipo, mensagem, detalhe?)` |

A trilha é um **ring buffer** (default 50 ações, configurável em `maxBreadcrumbs`) e é
enviada **junto com o erro** — é o nosso "session replay" leve. O envio usa `fetch` com
`keepalive`, então funciona mesmo durante navegação/unload, e nunca derruba o app.
