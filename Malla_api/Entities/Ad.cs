namespace Malla_api.Entities;

public class Ad
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
    public int SubCategoryId { get; set; }
    public int CityId { get; set; }

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public PriceUnit? PriceUnit { get; set; }
    public bool Negotiable { get; set; }
    public AdCondition? Condition { get; set; }
    public AdStatus Status { get; set; } = AdStatus.Pending;
    public bool IsFeatured { get; set; }
    public bool IsUrgent { get; set; }
    /// <summary>Free-form key/value details (Brand, Mileage, …), stored as a JSON column.</summary>
    public Dictionary<string, string> Specs { get; set; } = [];

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddDays(60);

    public User User { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public SubCategory SubCategory { get; set; } = null!;
    public City City { get; set; } = null!;
    public List<AdImage> Images { get; set; } = [];
}

public class AdImage
{
    public int Id { get; set; }
    public int AdId { get; set; }
    public string Url { get; set; } = "";
    public int SortOrder { get; set; }

    public Ad Ad { get; set; } = null!;
}
