// Where "Sponsor" can lead: the sidebar button and the About page open a window with these, the way that suits the
// language first (Korean cards and easy-pay through Fairy in Korean, GitHub Sponsors otherwise).

namespace Filee.App.Services;

/// <summary>One way to support Filee.</summary>
/// <param name="Id">Also the suffix of its description string, <c>sponsor.note.{Id}</c>.</param>
/// <param name="Icon">Key of the logo geometry (Styles/Brands.axaml, or Icon.Heart).</param>
/// <param name="Color">Brand colour behind the white logo.</param>
public sealed record SponsorLink(string Id, string Name, string Url, string Icon, string Color);

public static class SponsorLinks
{
    /// <summary>Shivam Dynamic, the company behind DS Filee.</summary>
    public const string CompanyUrl = "https://shivam-dynamic.vercel.app/";

    private static readonly SponsorLink Company = new("website", "Shivam Dynamic", CompanyUrl, "Icon.Heart", "#2E9E6B");

    /// <summary>Every way to support DS Filee (the same for every language).</summary>
    public static IReadOnlyList<SponsorLink> For(string language) => [Company];
}
