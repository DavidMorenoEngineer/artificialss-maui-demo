using ArtificialssDemo.Models;

namespace ArtificialssDemo.Services;

/// <summary>Abstraction over site content. Swap <see cref="MockCatalogService"/> for a real API client later.</summary>
public interface ICatalogService
{
    Task<MenuSection> GetSectionAsync(string sectionKey);
    Task<Category?> GetCategoryAsync(string categoryId);
    Task<IReadOnlyList<Offering>> GetOfferingsAsync(string categoryId);
    Task<Offering?> GetOfferingAsync(string offeringId);
    Task<IReadOnlyList<Offering>> SearchAsync(string query);
    Task<IReadOnlyList<Pillar>> GetLabPillarsAsync();
    Task<IReadOnlyList<Offering>> GetFeaturedPortfolioAsync();
    Task<IReadOnlyList<PromoTile>> GetExploreTilesAsync();
    Task<IReadOnlyList<Pillar>> GetWhoWeAreAsync();
}
