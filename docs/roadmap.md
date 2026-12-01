# Roteiro de funcionalidades

O site é o portfólio pessoal de Mateus Prado Ceccagno (marca Prace): **AI Engineer** em .NET moderno e Azure, com base em legado
Microsoft. Público: engenheiros sêniores e recrutadores técnicos. Inglês é o idioma padrão.

Ideias para o site se destacar e **onde cada uma se encaixa** na estrutura atual.
Regra geral para algo novo:

1. Textos em `Content/{pt,en}/site.json` (o teste de paridade obriga a ter os dois idiomas)
2. Uma chave em `FeatureOptions.cs` + `appsettings.json` → `Features`, para ligar/desligar
3. Uma seção em `Components/Sections/` (se aparece na Home) ou uma página em `Components/Pages/`
4. Se for página: incluir no menu (`MainLayout.razor`), no `sitemap.xml` (`Program.cs`) e nos testes (`RouteTests.cs`)

## Adicionar um projeto

Inclua **um objeto** em `projects.items` nos **dois** `site.json`, na mesma posição. Nenhuma mudança de código:
ele aparece na Home e em `/{lang}/projects`.

- `slug`, `status` (`live` | `open` | `wip`), `featured` e URLs externas iguais nos dois idiomas (um teste confere)
- `highlights`: até 4 linhas curtas · `metrics`: só números reais e públicos (ou `[]`)
- Opcionais (`note`, `aiNote`, `pipeline`): nos dois idiomas ou em nenhum
- `pipeline`: `{ "label", "steps": [...], "onFailLabel", "onFail" }`. Etapas reais do CI/CD do projeto, mostradas como uma faixa numerada no card (o `onFail`, ex.: rollback, aparece tracejado)
- O card provisório `projects.next` some quando a chave é removida

## Pronto

- [x] Site bilíngue EN/PT com troca de idioma, `hreflang` e redirecionamento pelo navegador (EN padrão)
- [x] Home montada por seções
- [x] Artigos em Markdown (`Content/{lang}/articles/*.md`), com rascunhos só em desenvolvimento
- [x] Formulário de contato (log local; e-mail real via Resend no Azure)
- [x] Docker + CI/CD + infraestrutura do Azure como código
- [x] **Projetos** (`projects` no `site.json` + `/{lang}/projects`) e **Experiência** no Sobre
- [x] Selo "aberto a vagas" (`Features:OpenToRoles`)

## Próximos (maior impacto primeiro)

| # | Funcionalidade | Onde entra | Observação |
|---|---|---|---|
| 1 | **Antes e depois** (código legado → moderno) | `Sections/BeforeAfterSection.razor`, exemplos em `Content/shared/showcase/` | Funciona sem JavaScript usando abas em CSS ou `<details>` |
| 2 | ~~Diagnóstico interativo de modernização~~ | | **Descartado**: era voltado à consultoria |
| 3 | **Como este site foi feito** | Um artigo ou `Pages/BuiltWith.razor` | Diagrama da arquitetura + link do repositório |
| 4 | ~~Como funciona um projeto comigo~~ | | **Descartado**: era voltado à consultoria |
| 5 | **Recomendações** | Lista `testimonials` no `site.json` + `Sections/TestimonialsSection.razor` | Só reais e com autorização |
| 6 | ~~Projetos open source / demos~~ | `projects` no `site.json` + `Pages/Projects.razor` | **Pronto** (veja "Adicionar um projeto") |
| 7 | ~~Agendar conversa com clientes~~ | | **Descartado**: era voltado à consultoria |
| 8 | **Métricas de visita** | Campo de script em `SiteOptions`, renderizado no `App.razor` | Prefira ferramentas sem cookies (ex.: Plausible, Umami) para não precisar de banner LGPD |
| 9 | **Foto e vídeo de apresentação** | `wwwroot/img/`, seção na Home ou no Sobre | Vídeo em PT com legenda em EN |
| 10 | **Terceiro idioma (ex.: espanhol)** | `ContentService.Languages` + `Content/es/` | O teste de paridade aponta tudo que falta traduzir |
| 11 | **Últimos artigos na Home** | `Features:HomeArticles` (já existe, desligado) | Ligar quando houver artigos novos para destacar |
