using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Portfolio.Web.Tests;

// Sobe o site como em produção (sem o laboratório de marca e sem rascunhos) e confere o que o visitante recebe.
public class ProductionTests
{
    private static HttpClient Client(params (string Key, string Value)[] settings) =>
        new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b =>
            {
                b.UseEnvironment("Production");
                foreach (var (key, value) in settings)
                    b.UseSetting(key, value);
            })
            .CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    // HTML já decodificado (o Blazor codifica acentos e "·" como entidades).
    private static async Task<string> Page(HttpClient client, string url) =>
        WebUtility.HtmlDecode(await client.GetStringAsync(url));

    [Fact]
    public async Task Brand_lab_is_not_available()
    {
        var response = await Client().GetAsync("/brand");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Page_renders_only_one_header_logo_and_the_footer_logo()
    {
        var html = await Page(Client(), "/en");

        // Header: só a variante configurada. Rodapé: sempre o horizontal.
        Assert.Equal(2, Regex.Matches(html, "data-v=\"").Count);
        Assert.Contains("brand-mark-fixed", html);
        Assert.DoesNotContain("data-brand-lab=\"", html);
    }

    [Fact]
    public async Task Pages_link_to_privacy_policy_and_declare_x_default()
    {
        var html = await Page(Client(), "/pt/contact");
        Assert.Contains("href=\"/pt/privacy\"", html);
        Assert.Contains("hreflang=\"x-default\"", html);
    }

    [Fact]
    public async Task Sitemap_lists_current_pages_only()
    {
        var xml = await Page(Client(), "/sitemap.xml");

        foreach (var lang in new[] { "pt", "en" })
        {
            foreach (var page in new[] { "", "/projects", "/about", "/contact", "/privacy", "/articles", "/articles/case-modernizacao-consorcio" })
                Assert.Contains($"/{lang}{page}</loc>", xml);
        }
        Assert.DoesNotContain("/services", xml);
        Assert.DoesNotContain("/cases", xml);
        Assert.DoesNotContain("migrar-webforms-por-onde-comecar", xml); // rascunho
    }

    [Theory]
    [InlineData("/en", "AI ENGINEER · .NET")]
    [InlineData("/pt", "AI ENGINEER · .NET")]
    public async Task Home_shows_the_new_positioning(string url, string subtitle)
    {
        var html = await Page(Client(), url);

        Assert.Contains("AI Engineer", html);
        Assert.Contains(subtitle, html);
        Assert.DoesNotContain("LEGACY MODERNIZATION", html);
        Assert.DoesNotContain("MODERNIZAÇÃO DE LEGADO", html);
    }

    // O case do kit continua publicado em /articles, mas não aparece na Home nem em /projects.
    [Theory]
    [InlineData("/en")]
    [InlineData("/pt")]
    [InlineData("/en/projects")]
    [InlineData("/pt/projects")]
    public async Task Kit_is_not_featured(string url)
    {
        var html = await Page(Client(), url);

        Assert.DoesNotContain("/articles/case-modernizacao-consorcio", html);
        Assert.DoesNotContain("legacy-to-dotnet10-consorcio", html);
        Assert.DoesNotContain("CeCons", html);
        Assert.DoesNotContain("333,960", html);
        Assert.DoesNotContain("333.960", html);
        Assert.DoesNotContain("36 findings", html);
        Assert.DoesNotContain("26/26", html);
    }

    [Theory]
    [InlineData("/en")]
    [InlineData("/en/projects")]
    [InlineData("/pt/projects")]
    public async Task Projects_render_items_and_the_placeholder(string url)
    {
        var html = await Page(Client(), url);

        Assert.Contains("id=\"prace-dev\"", html);
        Assert.Contains("class=\"status status-live\"", html);
        Assert.Contains("href=\"https://github.com/teo-prace/prace\"", html);
        Assert.Matches("href=\"https://github.com/teo-prace/prace\"[^>]*rel=\"noopener\"[^>]*target=\"_blank\"", html);
        Assert.Contains("class=\"tile tile-dashed project-next\"", html);

        // Faixa de etapas (projects.items[].pipeline), com o rollback separado.
        Assert.Contains("class=\"pipeline\"", html);
        Assert.Equal(4, Regex.Matches(html, "class=\"pipeline-step\"").Count);
        Assert.Contains("class=\"pipeline-fallback\"", html);
        Assert.Contains("Rollback", html);
    }

    // Home e Sobre listam a versão em que o site roda (.NET 10 só aparece no artigo do kit).
    [Theory]
    [InlineData("/en")]
    [InlineData("/pt")]
    [InlineData("/en/about")]
    [InlineData("/pt/about")]
    public async Task Home_edge_lists_the_dotnet_version_this_site_runs_on(string url)
    {
        var html = await Page(Client(), url);
        Assert.Contains("<li>.NET 11</li>", html);
        Assert.DoesNotContain(".NET 10", html);
    }

    [Fact]
    public async Task Open_to_roles_follows_the_feature_switch()
    {
        var on = Client();
        Assert.Contains("pill open-to-roles", await Page(on, "/en"));
        Assert.Contains("pill open-to-roles", await Page(on, "/pt/contact"));

        var off = Client(("Features:OpenToRoles", "false"));
        Assert.DoesNotContain("pill open-to-roles", await Page(off, "/en"));
        Assert.DoesNotContain("pill open-to-roles", await Page(off, "/pt/contact"));
    }

    [Fact]
    public async Task Latest_articles_on_home_follow_the_feature_switch()
    {
        var off = await Page(Client(), "/en");
        Assert.DoesNotContain("href=\"/en/articles/", off);
        // O item "Articles" do menu continua.
        Assert.Contains("href=\"/en/articles\"", off);

        var on = await Page(Client(("Features:HomeArticles", "true")), "/en");
        Assert.Contains("href=\"/en/articles/case-modernizacao-consorcio\"", on);
    }

    // Sem linguagem de consultoria nas páginas públicas (o texto dos artigos fica de fora).
    [Theory]
    [InlineData("/en")]
    [InlineData("/pt")]
    [InlineData("/en/projects")]
    [InlineData("/pt/projects")]
    [InlineData("/en/about")]
    [InlineData("/pt/about")]
    [InlineData("/en/contact")]
    [InlineData("/pt/contact")]
    [InlineData("/en/privacy")]
    [InlineData("/pt/privacy")]
    [InlineData("/en/articles")]
    [InlineData("/pt/articles")]
    public async Task Pages_have_no_consulting_language(string url)
    {
        var html = await Page(Client(), url);
        var hits = ContentRules.ForbiddenPhrases.Where(p => html.Contains(p, StringComparison.OrdinalIgnoreCase)).ToList();
        Assert.True(hits.Count == 0, $"{url}: " + string.Join(", ", hits));
    }

    // O nome público é sempre "Mateus" (a marca continua Prace). O e-mail teo@ é minúsculo e não conta.
    [Theory]
    [InlineData("/en")]
    [InlineData("/pt")]
    [InlineData("/en/projects")]
    [InlineData("/pt/projects")]
    [InlineData("/en/about")]
    [InlineData("/pt/about")]
    [InlineData("/en/contact")]
    [InlineData("/pt/contact")]
    [InlineData("/en/privacy")]
    [InlineData("/pt/privacy")]
    [InlineData("/en/articles")]
    [InlineData("/pt/articles")]
    [InlineData("/en/articles/case-modernizacao-consorcio")]
    [InlineData("/pt/articles/case-modernizacao-consorcio")]
    [InlineData("/xx")]
    public async Task Pages_never_use_the_nickname(string url)
    {
        var response = await Client().GetAsync(url);
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        Assert.False(ContentRules.Nickname.IsMatch(html), $"{url}: contém \"{ContentRules.Nickname}\"");
    }

    // Arquivos estáticos não contam no limite por IP (navegar rápido não pode dar 429 por causa de CSS/JS/imagens).
    [Fact]
    public async Task Static_assets_are_not_rate_limited()
    {
        var client = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b => b.UseSetting("RateLimit:RequestsPerMinute", "2"))
            .CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        for (var i = 0; i < 6; i++)
        {
            Assert.NotEqual(HttpStatusCode.TooManyRequests, (await client.GetAsync("/app.css")).StatusCode);
            Assert.NotEqual(HttpStatusCode.TooManyRequests, (await client.GetAsync("/img/mateus-480.webp")).StatusCode);
            Assert.NotEqual(HttpStatusCode.TooManyRequests, (await client.GetAsync("/_framework/blazor.web.js")).StatusCode);
        }

        // Páginas continuam limitadas.
        await client.GetAsync("/en");
        await client.GetAsync("/en");
        Assert.Equal(HttpStatusCode.TooManyRequests, (await client.GetAsync("/en")).StatusCode);
    }

    [Fact]
    public async Task Not_found_page_is_not_indexed()
    {
        var response = await Client().GetAsync("/xx");
        var html = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("<meta name=\"robots\" content=\"noindex\"", html);
        Assert.Contains("<meta name=\"description\"", html);
        Assert.DoesNotContain("rel=\"canonical\"", html);
        Assert.DoesNotContain("rel=\"alternate\"", html);
    }

    // Títulos sem pular nível (h1 → h2 → h3).
    [Theory]
    [InlineData("/en")]
    [InlineData("/en/projects")]
    [InlineData("/en/about")]
    [InlineData("/en/contact")]
    [InlineData("/en/privacy")]
    [InlineData("/en/articles")]
    public async Task Headings_do_not_skip_levels(string url)
    {
        var html = await Page(Client(), url);
        var levels = Regex.Matches(html, "<h([1-6])[\\s>]").Select(m => int.Parse(m.Groups[1].Value)).ToList();
        Assert.Equal(1, levels.FirstOrDefault());
        for (var i = 1; i < levels.Count; i++)
            Assert.True(levels[i] <= levels[i - 1] + 1, $"{url}: h{levels[i - 1]} seguido de h{levels[i]}");
    }
}
