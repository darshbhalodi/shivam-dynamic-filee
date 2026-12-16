// "Sponsor" opens a window with the way to support DS Filee: the Shivam Dynamic website, in every language.

using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Filee.App.Services;
using Filee.App.Views;
using Filee.Core.Localization;

namespace Filee.App.Tests;

public class SponsorTests
{
    [AvaloniaTheory]
    [InlineData("ko")]
    [InlineData("en")]
    [InlineData("zh-CN")]
    public void Every_language_leads_to_the_company_website(string language)
    {
        var ways = SponsorLinks.For(language);

        Assert.Equal(SponsorLinks.CompanyUrl, Assert.Single(ways).Url);
    }

    [AvaloniaTheory]
    [InlineData("en")]
    [InlineData("ko")]
    [InlineData("zh-CN")]
    public void Every_way_has_its_logo_and_note(string language)
    {
        TestServices.EnsureInitialized(language);
        var window = SponsorWindow.Create(AppHost.Get<ILocalizer>());

        var ways = Assert.IsAssignableFrom<IEnumerable<SponsorWay>>(window.Ways.ItemsSource).ToList();
        Assert.Single(ways);
        Assert.All(ways, w =>
        {
            Assert.IsAssignableFrom<Geometry>(w.Icon);
            Assert.False(string.IsNullOrWhiteSpace(w.Note));
            Assert.DoesNotContain("sponsor.note.", w.Note);
        });
    }
}
