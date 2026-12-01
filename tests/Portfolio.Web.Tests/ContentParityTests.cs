using System.Text.Json;
using Portfolio.Web.Content;

namespace Portfolio.Web.Tests;

// Garante que todos os idiomas têm os mesmos textos: se você adicionar algo em pt
// e esquecer do en (ou deixar um texto vazio), este teste falha.
public class ContentParityTests
{
    private static readonly JsonDocumentOptions Options = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    [Fact]
    public void All_languages_have_the_same_structure_and_no_empty_texts()
    {
        var reference = Load(ContentService.DefaultLanguage);
        var problems = new List<string>();

        foreach (var lang in ContentService.Languages)
        {
            var doc = Load(lang);
            CheckNoEmpty(doc.RootElement, lang, "", problems);
            if (lang != ContentService.DefaultLanguage)
                Compare(reference.RootElement, doc.RootElement, lang, "", problems);
        }

        Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
    }

    [Fact]
    public void Articles_have_a_translation_in_every_language()
    {
        var root = Paths.ContentRoot();
        var slugsByLang = ContentService.Languages.ToDictionary(
            lang => lang,
            lang => Directory.Exists(Path.Combine(root, lang, "articles"))
                ? Directory.GetFiles(Path.Combine(root, lang, "articles"), "*.md").Select(Path.GetFileNameWithoutExtension).ToHashSet()
                : []);

        var all = slugsByLang.Values.SelectMany(s => s).ToHashSet();
        var missing = slugsByLang
            .SelectMany(kv => all.Except(kv.Value).Select(slug => $"{kv.Key}/articles/{slug}.md"))
            .ToList();

        Assert.True(missing.Count == 0, "Artigos sem tradução: " + string.Join(", ", missing));
    }

    // Slug, status, destaque e links externos dos projetos são os mesmos em todos os idiomas;
    // links internos usam o próprio idioma.
    [Fact]
    public void Projects_share_ids_status_and_external_links_across_languages()
    {
        var reference = Load(ContentService.DefaultLanguage).RootElement.GetProperty("projects").GetProperty("items");
        var problems = new List<string>();

        foreach (var lang in ContentService.Languages)
        {
            var items = Load(lang).RootElement.GetProperty("projects").GetProperty("items");
            for (var i = 0; i < Math.Min(reference.GetArrayLength(), items.GetArrayLength()); i++)
            {
                var expected = reference[i];
                var actual = items[i];
                foreach (var key in new[] { "slug", "status" })
                    if (expected.GetProperty(key).GetString() != actual.GetProperty(key).GetString())
                        problems.Add($"[{lang}] projects.items[{i}].{key} diferente");
                if (expected.GetProperty("featured").GetBoolean() != actual.GetProperty("featured").GetBoolean())
                    problems.Add($"[{lang}] projects.items[{i}].featured diferente");
                if (actual.GetProperty("highlights").GetArrayLength() > 4)
                    problems.Add($"[{lang}] projects.items[{i}].highlights: no máximo 4");

                var expectedLinks = expected.GetProperty("links").EnumerateArray().ToList();
                var actualLinks = actual.GetProperty("links").EnumerateArray().ToList();
                for (var j = 0; j < Math.Min(expectedLinks.Count, actualLinks.Count); j++)
                {
                    var url = actualLinks[j].GetProperty("url").GetString() ?? "";
                    var expectedUrl = expectedLinks[j].GetProperty("url").GetString() ?? "";
                    var ok = url.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                        ? url == expectedUrl
                        : url.StartsWith($"/{lang}/", StringComparison.Ordinal);
                    if (!ok) problems.Add($"[{lang}] projects.items[{i}].links[{j}].url: {url}");
                }
            }
        }

        Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
    }

    // Dados que não são texto (ícones dos diferenciais e da experiência) ficam iguais em todos os idiomas.
    [Theory]
    [InlineData("experience")]
    [InlineData("home.edge")]
    public void Icons_match_across_languages(string section)
    {
        string?[] Icons(string lang) => section.Split('.')
            .Aggregate(Load(lang).RootElement, (e, key) => e.GetProperty(key))
            .GetProperty("items")
            .EnumerateArray()
            .Select(i => i.TryGetProperty("icon", out var icon) ? icon.GetString() : null)
            .ToArray();

        var reference = Icons(ContentService.DefaultLanguage);
        foreach (var lang in ContentService.Languages)
            Assert.Equal(reference, Icons(lang));
    }

    // Regras de texto: sem travessão, sem linguagem de consultoria e sem o kit no site.json.
    [Fact]
    public void Site_texts_follow_the_house_rules()
    {
        var problems = new List<string>();
        foreach (var lang in ContentService.Languages)
        {
            var text = File.ReadAllText(Path.Combine(Paths.ContentRoot(), lang, "site.json"));
            if (text.Contains('—')) problems.Add($"[{lang}] travessão (—) no site.json");
            foreach (var phrase in ContentRules.ForbiddenPhrases.Where(p => text.Contains(p, StringComparison.OrdinalIgnoreCase)))
                problems.Add($"[{lang}] \"{phrase}\" no site.json");
            if (ContentRules.Nickname.IsMatch(text)) problems.Add($"[{lang}] \"Teo\" no site.json (use Mateus)");
            foreach (var name in new[] { "legacy-to-dotnet10-consorcio", "CeCons" })
                if (text.Contains(name, StringComparison.OrdinalIgnoreCase))
                    problems.Add($"[{lang}] \"{name}\" no site.json");
        }

        Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
    }

    private static JsonDocument Load(string lang) =>
        JsonDocument.Parse(File.ReadAllText(Path.Combine(Paths.ContentRoot(), lang, "site.json")), Options);

    private static void Compare(JsonElement expected, JsonElement actual, string lang, string path, List<string> problems)
    {
        if (expected.ValueKind != actual.ValueKind)
        {
            problems.Add($"[{lang}] {path}: tipo diferente ({expected.ValueKind} x {actual.ValueKind})");
            return;
        }

        switch (expected.ValueKind)
        {
            case JsonValueKind.Object:
                var expectedKeys = expected.EnumerateObject().Select(p => p.Name).ToHashSet();
                var actualKeys = actual.EnumerateObject().Select(p => p.Name).ToHashSet();
                foreach (var key in expectedKeys.Except(actualKeys)) problems.Add($"[{lang}] {path}.{key}: faltando");
                foreach (var key in actualKeys.Except(expectedKeys)) problems.Add($"[{lang}] {path}.{key}: sobrando");
                foreach (var key in expectedKeys.Intersect(actualKeys))
                    Compare(expected.GetProperty(key), actual.GetProperty(key), lang, $"{path}.{key}", problems);
                break;

            case JsonValueKind.Array:
                var e = expected.EnumerateArray().ToList();
                var a = actual.EnumerateArray().ToList();
                if (e.Count != a.Count)
                    problems.Add($"[{lang}] {path}: {a.Count} itens, esperado {e.Count}");
                for (var i = 0; i < Math.Min(e.Count, a.Count); i++)
                    Compare(e[i], a[i], lang, $"{path}[{i}]", problems);
                break;
        }
    }

    private static void CheckNoEmpty(JsonElement element, string lang, string path, List<string> problems)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.String when string.IsNullOrWhiteSpace(element.GetString()):
                problems.Add($"[{lang}] {path}: texto vazio");
                break;
            case JsonValueKind.Object:
                foreach (var p in element.EnumerateObject()) CheckNoEmpty(p.Value, lang, $"{path}.{p.Name}", problems);
                break;
            case JsonValueKind.Array:
                var i = 0;
                foreach (var item in element.EnumerateArray()) CheckNoEmpty(item, lang, $"{path}[{i++}]", problems);
                break;
        }
    }
}

internal static class Paths
{
    public static string ContentRoot() => Path.Combine(RepoRoot(), "src", "Portfolio.Web", "Content");

    public static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Portfolio.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Portfolio.slnx não encontrado.");
    }
}
