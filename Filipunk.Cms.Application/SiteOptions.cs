using System.Globalization;

namespace Filipunk.Cms.Application;

/// <summary>Identita webu. Nastavuje se v konfiguraci, sekce "Site" (appsettings.json / proměnné Site__*).</summary>
public class SiteOptions
{
    public const string SectionName = "Site";

    public string Name { get; set; } = "Můj web";
    public string DescriptionCs { get; set; } = string.Empty;
    public string DescriptionEn { get; set; } = string.Empty;

    /// <summary>Veřejná adresa, např. "https://example.com". Když chybí, použije se adresa z požadavku.</summary>
    public string? BaseUrl { get; set; }

    /// <summary>Provozovatel webu – patička a stránka o ochraně osobních údajů. Když chybí, použije se <see cref="Name"/>.</summary>
    public string? Owner { get; set; }

    public string? ContactEmail { get; set; }

    /// <summary>Odkazy v sekci Kontakt (sociální sítě apod.).</summary>
    public List<SiteLink> Links { get; set; } = [];

    public string OwnerName => string.IsNullOrWhiteSpace(Owner) ? Name : Owner;

    public string Description =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" && !string.IsNullOrWhiteSpace(DescriptionEn)
            ? DescriptionEn
            : DescriptionCs;

    /// <summary>Adresa webu bez lomítka na konci.</summary>
    /// <param name="requestUrl">Libovolná absolutní URL aktuálního požadavku.</param>
    public string RootUrl(string requestUrl) =>
        string.IsNullOrWhiteSpace(BaseUrl)
            ? new Uri(requestUrl).GetLeftPart(UriPartial.Authority)
            : BaseUrl.TrimEnd('/');
}

public class SiteLink
{
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;

    /// <summary>Třída ikony Font Awesome Free, např. "fa-brands fa-github".</summary>
    public string Icon { get; set; } = "fa-solid fa-link";
}
