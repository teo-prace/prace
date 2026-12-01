using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Portfolio.Web.Tests;

// O teste de fumaça do CI (.github/scripts/smoke.sh) roda contra o contêiner e contra produção.
// Este teste confere as mesmas rotas e códigos no site em memória, para o script não ficar desatualizado.
public partial class SmokeScriptTests
{
    [Fact]
    public async Task Smoke_script_expectations_match_the_site()
    {
        var script = File.ReadAllText(Path.Combine(Paths.RepoRoot(), ".github", "scripts", "smoke.sh"));
        var checks = CheckLine().Matches(script).Select(m => (Path: m.Groups[1].Value, Code: int.Parse(m.Groups[2].Value))).ToList();
        Assert.NotEmpty(checks);

        var client = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b => b.UseEnvironment("Production"))
            .CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var problems = new List<string>();
        foreach (var (path, code) in checks)
        {
            var actual = (int)(await client.GetAsync(path)).StatusCode;
            if (actual != code) problems.Add($"{path}: {actual}, o script espera {code}");
        }

        Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
    }

    [GeneratedRegex(@"^  ""(/\S*) (\d{3})""$", RegexOptions.Multiline)]
    private static partial Regex CheckLine();
}
