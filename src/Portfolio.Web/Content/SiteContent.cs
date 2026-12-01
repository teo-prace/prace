namespace Portfolio.Web.Content;

// Modelo dos textos do site. Os valores ficam em Content/{pt,en}/site.json.
// Nos textos, *assim* vira destaque na cor de acento e **assim** vira negrito (veja Rich.cs).
public sealed class SiteContent
{
    public BrandContent Brand { get; init; } = new();
    public NavContent Nav { get; init; } = new();
    public HomeContent Home { get; init; } = new();
    public ProjectsContent Projects { get; init; } = new();
    public ExperienceContent Experience { get; init; } = new();
    public TestimonialsContent Testimonials { get; init; } = new();
    public AboutContent About { get; init; } = new();
    public ContactContent Contact { get; init; } = new();
    public ArticlesContent Articles { get; init; } = new();
    public PrivacyContent Privacy { get; init; } = new();
    public FooterContent Footer { get; init; } = new();
}

public sealed class BrandContent
{
    // Subtítulo do logo (header e rodapé).
    public string LogoSubtitle { get; init; } = "";
}

public sealed class NavContent
{
    public string Home { get; init; } = "";
    public string Projects { get; init; } = "";
    public string Articles { get; init; } = "";
    public string About { get; init; } = "";
    public string Contact { get; init; } = "";
    public string Privacy { get; init; } = "";
    // Botão do header (vai para o Contato).
    public string Cta { get; init; } = "";
    public string SwitchLanguage { get; init; } = "";
    public string ThemeToggle { get; init; } = "";
    public string Menu { get; init; } = "";
    // aria-label dos menus principal e do rodapé.
    public string MainAria { get; init; } = "";
    public string FooterAria { get; init; } = "";
    public string SkipToContent { get; init; } = "";
    // aria-label do logo (link para a Home).
    public string HomeAria { get; init; } = "";
}

public sealed class HomeContent
{
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";
    public string Eyebrow { get; init; } = "";
    // Selo "aberto a vagas" (Features:OpenToRoles). Também aparece no Contato.
    public string OpenToRoles { get; init; } = "";
    public string Headline { get; init; } = "";
    public string Lead { get; init; } = "";
    public string CtaPrimary { get; init; } = "";
    public string CtaSecondary { get; init; } = "";
    public EdgeContent Edge { get; init; } = new();
    public string ProjectsTag { get; init; } = "";
    public string ProjectsTitle { get; init; } = "";
    public string AllProjects { get; init; } = "";
    // Só usados com Features:HomeArticles ligado.
    public string LatestArticlesTag { get; init; } = "";
    public string LatestArticlesTitle { get; init; } = "";
    public string ClosingTag { get; init; } = "";
    public string ClosingTitle { get; init; } = "";
    public string ClosingText { get; init; } = "";
    public string ClosingCta { get; init; } = "";
}

public sealed class EdgeContent
{
    public string Tag { get; init; } = "";
    public string Title { get; init; } = "";
    public List<EdgeItem> Items { get; init; } = [];
}

public sealed class EdgeItem
{
    // Ícone do bloco (veja Shared/Icon.razor). Igual nos dois idiomas.
    public string? Icon { get; init; }
    public string Title { get; init; } = "";
    public string Text { get; init; } = "";
    // Opcional: tecnologias mostradas como chips no bloco.
    public List<string> Chips { get; init; } = [];
}

// Lista de projetos (Home e /{lang}/projects). Para adicionar um projeto, inclua um item em
// projects.items nos dois site.json, na mesma posição. Nenhuma mudança de código.
public sealed class ProjectsContent
{
    public string MetaTitle { get; init; } = "";
    public string Description { get; init; } = "";
    public string Title { get; init; } = "";
    public string Intro { get; init; } = "";
    public ProjectStatusLabels StatusLabels { get; init; } = new();
    public List<ProjectItem> Items { get; init; } = [];
    // Card provisório depois dos itens. Opcional: sem a chave, não aparece.
    public ProjectNext? Next { get; init; }
}

public sealed class ProjectStatusLabels
{
    public string Live { get; init; } = "";
    public string Open { get; init; } = "";
    public string Wip { get; init; } = "";
    public string Soon { get; init; } = "";

    public string For(string status) => status switch
    {
        "live" => Live,
        "open" => Open,
        "wip" => Wip,
        "soon" => Soon,
        _ => status
    };
}

public sealed class ProjectItem
{
    // Identificador estável (âncora), igual nos dois idiomas.
    public string Slug { get; init; } = "";
    // Reservado: ordem de destaque na Home no futuro.
    public bool Featured { get; init; }
    // live | open | wip | soon (chave em statusLabels)
    public string Status { get; init; } = "";
    public string Title { get; init; } = "";
    public string Tagline { get; init; } = "";
    public string? Note { get; init; }
    // Até 4 linhas curtas (o card mostra no máximo 4).
    public List<string> Highlights { get; init; } = [];
    // Até 4. Só números reais e públicos.
    public List<ProjectMetric> Metrics { get; init; } = [];
    // Como a IA foi usada (curto e honesto).
    public string? AiNote { get; init; }
    // Opcional: etapas de entrega (ex.: o CI/CD do projeto), mostradas como uma faixa no card.
    public ProjectPipeline? Pipeline { get; init; }
    public List<string> Tags { get; init; } = [];
    public List<ProjectLink> Links { get; init; } = [];
}

public sealed class ProjectMetric
{
    public string Value { get; init; } = "";
    public string Label { get; init; } = "";
}

public sealed class ProjectLink
{
    public string Text { get; init; } = "";
    public string Url { get; init; } = "";
    // repo | site | article | post
    public string Kind { get; init; } = "";

    public bool IsExternal => Url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
        || Url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
}

public sealed class ProjectPipeline
{
    // aria-label da lista.
    public string Label { get; init; } = "";
    public List<string> Steps { get; init; } = [];
    // Opcional: o que acontece quando uma etapa falha (ex.: rollback). Os dois juntos ou nenhum.
    public string? OnFailLabel { get; init; }
    public string? OnFail { get; init; }
}

public sealed class ProjectNext
{
    public string Tag { get; init; } = "";
    public string Title { get; init; } = "";
    public string Text { get; init; } = "";
    // O link vai para Site:LinkedInUrl.
    public string LinkText { get; init; } = "";
}

// Experiência profissional: resumo na Home, detalhe no Sobre.
public sealed class ExperienceContent
{
    public string Tag { get; init; } = "";
    public string Title { get; init; } = "";
    public string More { get; init; } = "";
    public List<ExperienceItem> Items { get; init; } = [];
}

public sealed class ExperienceItem
{
    public string Org { get; init; } = "";
    // Ícone do bloco: bank | map-pin | stack | spark | archive (veja Shared/Icon.razor). Igual nos dois idiomas.
    public string? Icon { get; init; }
    public string Sector { get; init; } = "";
    public string Role { get; init; } = "";
    public string Short { get; init; } = "";
    public string Detail { get; init; } = "";
    public List<string> Tags { get; init; } = [];
}

// Só aparece no site quando houver itens. Use apenas depoimentos reais, com autorização.
public sealed class TestimonialsContent
{
    public string Tag { get; init; } = "";
    public string Title { get; init; } = "";
    public List<Testimonial> Items { get; init; } = [];
}

public sealed class Testimonial
{
    public string Quote { get; init; } = "";
    public string Author { get; init; } = "";
    public string Role { get; init; } = "";
}

public sealed class AboutContent
{
    public string MetaTitle { get; init; } = "";
    public string Description { get; init; } = "";
    public string Title { get; init; } = "";
    public string Lead { get; init; } = "";
    // Texto alternativo do retrato (leitores de tela).
    public string PortraitAlt { get; init; } = "";
    public List<string> Paragraphs { get; init; } = [];
    public string StackTag { get; init; } = "";
    public string StackTitle { get; init; } = "";
    public List<StackGroup> Stack { get; init; } = [];
    public string HowTag { get; init; } = "";
    public string HowTitle { get; init; } = "";
    public List<string> How { get; init; } = [];
}

public sealed class StackGroup
{
    public string Name { get; init; } = "";
    public List<string> Items { get; init; } = [];
}

public sealed class ContactContent
{
    public string MetaTitle { get; init; } = "";
    public string Description { get; init; } = "";
    public string Title { get; init; } = "";
    public string Intro { get; init; } = "";
    public string Name { get; init; } = "";
    public string Email { get; init; } = "";
    public string Message { get; init; } = "";
    public string Send { get; init; } = "";
    public string Success { get; init; } = "";
    public string Failure { get; init; } = "";
    public string Required { get; init; } = "";
    public string InvalidEmail { get; init; } = "";
    public string DirectTitle { get; init; } = "";
    // Frase abaixo do botão; o link para a política de privacidade vem logo depois (Nav.Privacy).
    public string PrivacyNote { get; init; } = "";
}

// Política de privacidade (LGPD). Revise ao mudar o que o site coleta ou os serviços usados.
public sealed class PrivacyContent
{
    public string MetaTitle { get; init; } = "";
    public string Description { get; init; } = "";
    public string Title { get; init; } = "";
    public string Lead { get; init; } = "";
    public string Updated { get; init; } = "";
    public List<PrivacySection> Sections { get; init; } = [];
}

public sealed class PrivacySection
{
    public string Title { get; init; } = "";
    public string Text { get; init; } = "";
}

public sealed class ArticlesContent
{
    public string MetaTitle { get; init; } = "";
    public string Description { get; init; } = "";
    public string Title { get; init; } = "";
    public string Intro { get; init; } = "";
    public string Empty { get; init; } = "";
    public string ReadMore { get; init; } = "";
    public string BackToList { get; init; } = "";
    public string Draft { get; init; } = "";
}

public sealed class FooterContent
{
    public string Tagline { get; init; } = "";
    // Discreto, na linha do copyright.
    public string Location { get; init; } = "";
}
