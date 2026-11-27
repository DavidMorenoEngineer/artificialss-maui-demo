using CommunityToolkit.Mvvm.ComponentModel;

namespace ArtificialssDemo.Models;

/// <summary>A top-level area of the site navigation: Portfolio, Software Solutions, Legal Advisory or Academy.</summary>
public sealed record MenuSection(string Key, string Title, string Subtitle, string SeeAllText, IReadOnlyList<Category> Categories);

/// <summary>A sub-section inside an area (for example "Agentic AI Quick Sessions" under Software Solutions).</summary>
public sealed record Category(string Id, string SectionKey, string Title, string Description, string Glyph, Color Accent);

/// <summary>A product, service, guide or course. All copy comes from artificialss.ai.</summary>
public sealed record Offering(
    string Id,
    string CategoryId,
    string Name,
    string Kind,
    string Summary,
    string Description,
    IReadOnlyList<string> Tags,
    string Status = "",
    IReadOnlyList<string>? Highlights = null,
    string? Price = null,
    string? Url = null)
{
    public IReadOnlyList<string> HighlightList => Highlights ?? [];
    public bool HasStatus => !string.IsNullOrWhiteSpace(Status);
    public bool HasHighlights => HighlightList.Count > 0;
    public bool HasPrice => !string.IsNullOrWhiteSpace(Price);
    public bool HasUrl => !string.IsNullOrWhiteSpace(Url);
    public string TagsText => string.Join(" · ", Tags.Take(4));
    public string KindAndStatus => HasStatus ? $"{Kind} · {Status}" : Kind;
}

/// <summary>Home-screen tile that links into an area or category.</summary>
public sealed record PromoTile(string Title, string Description, string CallToAction, string Glyph, Color Accent, string? CategoryId = null);

/// <summary>A titled statement with an icon: Ethical AI Labs commitments and "Who We Are" principles.</summary>
public sealed record Pillar(string Title, string Description, string Glyph);

/// <summary>A selectable service on the quote request form.</summary>
public sealed partial class SelectableService(string name) : ObservableObject
{
    public string Name { get; } = name;

    [ObservableProperty] private bool _isSelected;
}
