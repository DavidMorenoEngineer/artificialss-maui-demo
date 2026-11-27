using ArtificialssDemo.Models;

namespace ArtificialssDemo.Services;

/// <summary>The "project brief": services, products and courses the visitor wants to ask about.</summary>
public interface IProjectBriefService
{
    IReadOnlyList<Offering> Items { get; }
    int Count { get; }
    bool Contains(string offeringId);
    void Add(Offering offering);
    void Remove(string offeringId);
    void Clear();
}

/// <summary>In-memory brief, registered as a singleton.</summary>
public sealed class InMemoryProjectBriefService : IProjectBriefService
{
    readonly List<Offering> _items = [];

    public IReadOnlyList<Offering> Items => _items;
    public int Count => _items.Count;

    public bool Contains(string offeringId) => _items.Any(o => o.Id == offeringId);

    public void Add(Offering offering)
    {
        if (!Contains(offering.Id)) _items.Add(offering);
    }

    public void Remove(string offeringId) => _items.RemoveAll(o => o.Id == offeringId);

    public void Clear() => _items.Clear();
}
