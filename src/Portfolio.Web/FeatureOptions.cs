namespace Portfolio.Web;

// Liga e desliga partes do site sem mexer no código (appsettings.json, seção "Features").
// Ao criar uma funcionalidade nova, adicione a chave aqui e use-a no menu (MainLayout),
// na Home e no sitemap. Veja docs/roadmap.md.
public sealed class FeatureOptions
{
    public bool Articles { get; set; } = true;
    // Selo "aberto a vagas" no topo da Home e no Contato.
    public bool OpenToRoles { get; set; } = true;
    // Últimos artigos na Home. Desligado enquanto o único artigo publicado não deve ficar em destaque.
    public bool HomeArticles { get; set; }
    // Página /brand para comparar logos, paletas e navbars. Ligada só em Development.
    public bool BrandLab { get; set; }
}
