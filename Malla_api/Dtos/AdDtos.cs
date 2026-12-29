using System.Linq.Expressions;
using Malla_api.Entities;

namespace Malla_api.Dtos;

// Shapes mirror the frontend types in src/data/ads.ts so src/lib/api.ts can switch to fetch with few changes.

public record SellerDto(string Name, int MemberSince, bool Verified, bool Shop, string Phone);

public record AdDto(
    int Id,
    string Title,
    decimal Price,
    string? PriceUnit,
    bool Negotiable,
    string Category,
    string Sub,
    string District,
    string City,
    DateTime CreatedAt,
    string? Condition,
    bool Featured,
    bool Urgent,
    int Images,
    List<string> ImageUrls,
    string Description,
    Dictionary<string, string> Specs,
    SellerDto Seller)
{
    public int MinutesAgo => (int)Math.Max(0, (DateTime.UtcNow - CreatedAt).TotalMinutes);

    /// <summary>EF projection: label conversion runs client-side in the final Select.</summary>
    public static readonly Expression<Func<Ad, AdDto>> FromEntity = a => new AdDto(
        a.Id, a.Title, a.Price, Labels.PriceUnit(a.PriceUnit), a.Negotiable,
        a.Category.Slug, a.SubCategory.Name, a.City.District.Name, a.City.Name,
        a.CreatedAt, Labels.Condition(a.Condition), a.IsFeatured, a.IsUrgent,
        a.Images.Count, a.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).ToList(),
        a.Description, a.Specs,
        new SellerDto(a.User.Name, a.User.CreatedAt.Year, a.User.IsVerified, a.User.IsShop, a.User.Phone));
}

public record PagedResult<T>(List<T> Items, int Total, int Page, int PageSize);

public class AdSearchQuery
{
    public string? Q { get; set; }
    /// <summary>Category slug, e.g. "vehicles".</summary>
    public string? Category { get; set; }
    /// <summary>District name, e.g. "Colombo".</summary>
    public string? District { get; set; }
    public decimal? Min { get; set; }
    public decimal? Max { get; set; }
    /// <summary>"Brand New", "Used" or "Reconditioned".</summary>
    public string? Condition { get; set; }
    public bool Verified { get; set; }
    /// <summary>"newest" (default), "price-asc" or "price-desc".</summary>
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

/// <summary>Display strings used by the frontend ("Brand New", "/month").</summary>
public static class Labels
{
    public static string? Condition(AdCondition? c) => c switch
    {
        AdCondition.BrandNew => "Brand New",
        AdCondition.Used => "Used",
        AdCondition.Reconditioned => "Reconditioned",
        _ => null,
    };

    public static string? PriceUnit(PriceUnit? u) => u switch
    {
        Entities.PriceUnit.Month => "/month",
        Entities.PriceUnit.Perch => "/perch",
        Entities.PriceUnit.Day => "/day",
        _ => null,
    };

    /// <summary>Accepts "Brand New", "BrandNew", "brand-new", …</summary>
    public static AdCondition? ParseCondition(string? s) =>
        Enum.TryParse<AdCondition>(s?.Replace(" ", "").Replace("-", ""), ignoreCase: true, out var c) ? c : null;
}
