namespace Malla_api.Entities;

public class Category
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string? NameSi { get; set; }
    public string? NameTa { get; set; }
    public int SortOrder { get; set; }

    public List<SubCategory> SubCategories { get; set; } = [];
    public List<Ad> Ads { get; set; } = [];
}

public class SubCategory
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public int SortOrder { get; set; }

    public Category Category { get; set; } = null!;
}
