namespace Portfolio.Web.Tests;

// Regras de conteúdo do posicionamento atual (AI Engineer, sem linguagem de consultoria).
internal static class ContentRules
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
}
