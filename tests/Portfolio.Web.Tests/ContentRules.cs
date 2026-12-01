using System.Text.RegularExpressions;

namespace Portfolio.Web.Tests;

// Regras de conteúdo do posicionamento atual (AI Engineer, sem linguagem de consultoria).
internal static partial class ContentRules
{
    public static readonly string[] ForbiddenPhrases =
    [
        // EN
        "fixed-scope", "fixed scope", "initial analysis", "services", "how it works", "your system",
        "your operation", "without stopping", "clients", "case studies", "engagement",
        "nobody wants to touch", "your project",
        // PT
        "escopo fechado", "análise inicial", "serviços", "como funciona", "seu sistema", "sua operação",
        "sem parar a operação", "clientes", "ninguém quer mexer", "seu projeto",
    ];

    // O site nunca usa o apelido; o nome público é "Mateus". Diferencia maiúsculas: o e-mail "teo@" não conta.
    public static Regex Nickname => NicknameRegex();

    [GeneratedRegex(@"\bTeo\b")]
    private static partial Regex NicknameRegex();
}
