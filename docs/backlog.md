# Backlog

Pendências de infraestrutura e ajustes pequenos. Ideias de funcionalidade ficam no [roadmap](roadmap.md).

## Domínio e DNS

- [ ] **`www.prace.dev` redirecionando para `prace.dev`** (hoje o `www` não existe no DNS).
  Fazer pela Cloudflare, sem mexer no Azure:
  1. DNS → registro `AAAA`, nome `www`, conteúdo `100::`, **proxy ligado** (nuvem laranja).
     O `prace.dev` continua com proxy desligado.
  2. Rules → Redirect Rules → template "Redirect from WWW to root" (ou: hostname igual a
     `www.prace.dev` → `concat("https://prace.dev", http.request.uri.path)`, 301, manter query string).
  3. Conferir: `curl -sI https://www.prace.dev/en` deve devolver `301` com `location: https://prace.dev/en`.

  Alternativa não recomendada: segundo domínio no Container App. O `main.bicep` só aceita um
  `customDomain`, então um `az deployment group create` removeria o `www`.

- [ ] **Proxy da Cloudflare no domínio principal (opcional).** Se ligar, trocar no `Program.cs` o IP do
  limite de requisições para o cabeçalho `CF-Connecting-IP` (comentário no próprio código).

## Aplicação

- [x] **`HEAD /` devolve 405.** Algumas ferramentas de SEO e verificadores de link usam `HEAD`.
  Mapear `/` para `GET` e `HEAD` (`app.MapMethods("/", ["GET", "HEAD"], ...)`).
