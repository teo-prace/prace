using System.Text;
using System.Threading.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using Portfolio.Web;
using Portfolio.Web.Components;
using Portfolio.Web.Content;
using Portfolio.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents();

builder.Services.Configure<SiteOptions>(builder.Configuration.GetSection("Site"));
builder.Services.Configure<FeatureOptions>(builder.Configuration.GetSection("Features"));
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));

builder.Services.AddSingleton<ContentService>();
builder.Services.AddSingleton<ArticleService>();

// E-mail real quando configurado (Azure); senão, só log (máquina local).
var email = builder.Configuration.GetSection("Email").Get<EmailOptions>() ?? new();
if (email.IsConfigured)
    builder.Services.AddHttpClient<IContactSender, ResendContactSender>();
else
    builder.Services.AddSingleton<IContactSender, LoggingContactSender>();

// Limite de requisições por IP
// Com no máximo 1 instância no Azure
// appsettings.json (RateLimit).
var limits = builder.Configuration.GetSection("RateLimit").Get<RateLimitOptions>() ?? new();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    // Corpo próprio para o 429
    options.OnRejected = (context, ct) =>
        new ValueTask(context.HttpContext.Response.WriteAsync("Too many requests. Try again in a few minutes.", ct));

    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
    {
        // Sondas de saúde do Azure ficam fora do limite.
        if (ctx.Request.Path.StartsWithSegments("/healthz"))
            return RateLimitPartition.GetNoLimiter("healthz");

        // Arquivos estáticos (CSS, JS, imagens, fontes) também: uma página puxa vários de uma vez.
        if (IsStaticAsset(ctx.Request.Path))
            return RateLimitPartition.GetNoLimiter("static");

        // Atrás do ingress do Azure, o IP real vem do X-Forwarded-For (ASPNETCORE_FORWARDEDHEADERS_ENABLED).
        // Quando a Cloudflare estiver na frente (proxy), trocar para o cabeçalho CF-Connecting-IP.
        var ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        var isContactPost = HttpMethods.IsPost(ctx.Request.Method)
            && ctx.Request.Path.Value?.EndsWith("/contact", StringComparison.OrdinalIgnoreCase) == true;

        return isContactPost
            ? RateLimitPartition.GetFixedWindowLimiter("contact:" + ip, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limits.ContactPerWindow,
                Window = TimeSpan.FromMinutes(limits.ContactWindowMinutes),
            })
            : RateLimitPartition.GetFixedWindowLimiter("all:" + ip, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limits.RequestsPerMinute,
                Window = TimeSpan.FromMinutes(1),
            });
    });
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAntiforgery();

app.MapStaticAssets();

// "/" redireciona para /en (padrão) ou /pt quando o idioma preferido do navegador é português.
// HEAD também, porque ferramentas de SEO e verificadores de link usam.
app.MapMethods("/", [HttpMethods.Get, HttpMethods.Head], (HttpContext ctx) =>
{
    ctx.Response.Headers.Vary = HeaderNames.AcceptLanguage;
    var lang = ContentService.FromAcceptLanguage(ctx.Request.GetTypedHeaders().AcceptLanguage);
    return Results.Redirect($"/{lang}");
});

// Páginas antigas (site de consultoria): 301 para o equivalente atual. Idioma desconhecido continua 404.
MapMoved("services", "about");
MapMoved("cases", "projects");

void MapMoved(string from, string to) =>
    app.MapMethods($"/{{lang}}/{from}", [HttpMethods.Get, HttpMethods.Head], (string lang) =>
        ContentService.IsSupported(lang)
            ? Results.Redirect($"/{lang}/{to}", permanent: true)
            : Results.NotFound());

// Usado pelo Azure para saber se o contêiner está saudável.
app.MapGet("/healthz", () => Results.Text("ok"));

app.MapGet("/robots.txt", (HttpContext ctx) =>
    Results.Text($"User-agent: *\nAllow: /\nSitemap: {ctx.Request.Scheme}://{ctx.Request.Host}/sitemap.xml\n"));

app.MapGet("/sitemap.xml", (HttpContext ctx, ArticleService articles, IOptions<FeatureOptions> features) =>
{
    var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
    var paths = new List<string>();
    foreach (var lang in ContentService.Languages)
    {
        paths.AddRange([$"/{lang}", $"/{lang}/projects", $"/{lang}/about", $"/{lang}/contact", $"/{lang}/privacy"]);
        if (features.Value.Articles && articles.List(lang).Count > 0)
        {
            paths.Add($"/{lang}/articles");
            paths.AddRange(articles.List(lang).Select(a => $"/{lang}/articles/{a.Slug}"));
        }
    }

    var xml = new StringBuilder("""<?xml version="1.0" encoding="UTF-8"?><urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">""");
    foreach (var path in paths)
        xml.Append($"<url><loc>{baseUrl}{path}</loc></url>");
    xml.Append("</urlset>");
    return Results.Content(xml.ToString(), "application/xml");
});

app.MapRazorComponents<App>();

app.Run();

static bool IsStaticAsset(PathString path)
{
    if (path.StartsWithSegments("/_framework"))
        return true;
    var extension = Path.GetExtension(path.Value ?? "");
    return extension.ToLowerInvariant() is ".css" or ".js" or ".mjs" or ".map" or ".webp" or ".png" or ".jpg"
        or ".jpeg" or ".gif" or ".svg" or ".ico" or ".woff" or ".woff2";
}
