using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Net.Http.Headers;
using Portfolio.Web.Content;

namespace Portfolio.Web.Tests;

// Sobe o site em memória e confere que as páginas respondem.
public class RouteTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private HttpClient Client() => factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    [Theory]
    [InlineData("/pt")]
    [InlineData("/en")]
    [InlineData("/pt/projects")]
    [InlineData("/en/projects")]
    [InlineData("/pt/about")]
    [InlineData("/en/about")]
    [InlineData("/pt/contact")]
    [InlineData("/en/contact")]
    [InlineData("/pt/privacy")]
    [InlineData("/en/privacy")]
    [InlineData("/pt/articles")]
    [InlineData("/en/articles")]
    [InlineData("/pt/articles/case-modernizacao-consorcio")]
    [InlineData("/en/articles/case-modernizacao-consorcio")]
    [InlineData("/healthz")]
    [InlineData("/sitemap.xml")]
    [InlineData("/robots.txt")]
    [InlineData("/brand")]
    public async Task Page_responds_ok(string url)
    {
        var response = await Client().GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("/xx")]
    [InlineData("/xx/services")]
    [InlineData("/xx/cases")]
    [InlineData("/xx/projects")]
    [InlineData("/pt/does-not-exist")]
    [InlineData("/pt/articles/does-not-exist")]
    public async Task Unknown_page_returns_404(string url)
    {
        var response = await Client().GetAsync(url);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Páginas do site antigo: redirecionamento permanente para o equivalente atual.
    [Theory]
    [InlineData("/pt/services", "/pt/about")]
    [InlineData("/en/services", "/en/about")]
    [InlineData("/pt/cases", "/pt/projects")]
    [InlineData("/en/cases", "/en/projects")]
    public async Task Old_pages_redirect_permanently(string url, string expected)
    {
        var response = await Client().GetAsync(url);
        Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
        Assert.Equal(expected, response.Headers.Location?.OriginalString);
    }

    [Theory]
    [InlineData(null, "/en")]
    [InlineData("", "/en")]
    [InlineData("en-US,en;q=0.9", "/en")]
    [InlineData("es-ES", "/en")]
    [InlineData("en-US,pt-BR;q=0.9", "/en")]
    [InlineData("pt-BR,pt;q=0.9", "/pt")]
    [InlineData("pt-PT", "/pt")]
    [InlineData("pt", "/pt")]
    [InlineData("es;q=0.5,pt-BR;q=0.8", "/pt")]
    public async Task Root_redirects_by_browser_language(string? acceptLanguage, string expected)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/");
        if (acceptLanguage is not null)
            request.Headers.TryAddWithoutValidation("Accept-Language", acceptLanguage);

        var response = await Client().SendAsync(request);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(expected, response.Headers.Location?.OriginalString);
        Assert.Contains(HeaderNames.AcceptLanguage, response.Headers.Vary);
    }

    [Fact]
    public async Task Root_accepts_head()
    {
        var response = await Client().SendAsync(new HttpRequestMessage(HttpMethod.Head, "/"));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/en", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public void Default_language_is_english() => Assert.Equal("en", ContentService.DefaultLanguage);

    [Fact]
    public async Task Html_lang_matches_route()
    {
        var pt = await Client().GetStringAsync("/pt");
        var en = await Client().GetStringAsync("/en");
        Assert.Contains("<html lang=\"pt-BR\"", pt);
        Assert.Contains("<html lang=\"en\"", en);
    }

    [Theory]
    [InlineData("/en")]
    [InlineData("/pt/projects")]
    [InlineData("/en/about")]
    [InlineData("/pt/contact")]
    [InlineData("/en/privacy")]
    [InlineData("/pt/articles")]
    public async Task Pages_have_description_and_language_alternates(string url)
    {
        var html = await Client().GetStringAsync(url);
        Assert.Contains("<meta name=\"description\" content=\"", html);
        Assert.Contains("hreflang=\"pt-BR\"", html);
        Assert.Contains("hreflang=\"en\"", html);
        Assert.Contains("hreflang=\"x-default\"", html);
    }

    [Fact]
    public async Task Navigation_points_to_the_new_pages()
    {
        var html = await Client().GetStringAsync("/en");
        Assert.Contains("href=\"/en/projects\"", html);
        Assert.Contains("href=\"/en/about\"", html);
        Assert.Contains("href=\"/en/contact\"", html);
        Assert.DoesNotContain("/en/services", html);
        Assert.DoesNotContain("/en/cases", html);
        Assert.DoesNotContain("#process", html);
    }
}
