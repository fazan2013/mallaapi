using System.Text.RegularExpressions;
using Malla_api.Entities;

namespace Malla_api.Data.Seed;

/// <summary>
/// Categories and locations, copied from the frontend (src/data/categories.ts, src/data/locations.ts).
/// Seeded through HasData, so they live in migrations. Ids are fixed: append new rows at the end,
/// never reorder or remove existing ones, or a migration will rewrite ids that ads point to.
/// </summary>
public static partial class ReferenceData
{
    private static readonly (string Slug, string Name, string Si, string[] Sub)[] CategorySource =
    [
        ("vehicles", "Vehicles", "වාහන", ["Cars", "Motorbikes", "Three Wheelers", "Vans", "Lorries", "Auto Parts"]),
        ("property", "Property", "දේපළ", ["Land", "Houses", "Apartments", "Commercial", "Rooms & Annexes"]),
        ("mobiles", "Mobile Phones", "ජංගම දුරකථන", ["Phones", "Accessories", "Tablets", "Smart Watches"]),
        ("electronics", "Electronics", "ඉලෙක්ට්‍රොනික", ["Laptops", "TVs", "Cameras", "Audio", "Gaming"]),
        ("home-garden", "Home & Garden", "නිවස සහ වත්ත", ["Furniture", "Appliances", "Kitchen", "Garden"]),
        ("jobs", "Jobs", "රැකියා", ["IT", "Sales", "Driving", "Hospitality", "Overseas"]),
        ("services", "Services", "සේවා", ["Repairs", "Events", "Tuition", "Transport", "Health & Beauty"]),
        ("fashion", "Fashion", "විලාසිතා", ["Clothing", "Shoes", "Bags", "Jewellery", "Watches"]),
        ("animals", "Animals", "සතුන්", ["Dogs", "Cats", "Birds", "Farm Animals", "Pet Food"]),
        ("hobby-sport", "Hobby & Sport", "විනෝදාංශ", ["Bicycles", "Fitness", "Music", "Books", "Collectibles"]),
        ("business", "Business & Industry", "ව්‍යාපාර", ["Machinery", "Office", "Raw Materials", "Solar"]),
        ("education", "Education", "අධ්‍යාපනය", ["Classes", "Textbooks", "Courses"]),
        ("agriculture", "Agriculture", "කෘෂිකර්මය", ["Crops", "Seeds & Plants", "Tools", "Tea & Spices"]),
        ("food", "Food", "ආහාර", ["Home Made", "Catering", "Bakery"]),
    ];

    private static readonly (string Name, string Province, string[] Cities)[] DistrictSource =
    [
        ("Colombo", "Western", ["Colombo 1-15", "Dehiwala", "Mount Lavinia", "Nugegoda", "Maharagama", "Kottawa", "Battaramulla", "Rajagiriya", "Homagama", "Kaduwela"]),
        ("Gampaha", "Western", ["Negombo", "Gampaha", "Kadawatha", "Kelaniya", "Ja-Ela", "Wattala", "Kiribathgoda"]),
        ("Kalutara", "Western", ["Panadura", "Kalutara", "Horana", "Beruwala", "Matugama"]),
        ("Kandy", "Central", ["Kandy", "Peradeniya", "Katugastota", "Gampola", "Kundasale"]),
        ("Matale", "Central", ["Matale", "Dambulla", "Galewela"]),
        ("Nuwara Eliya", "Central", ["Nuwara Eliya", "Hatton", "Talawakele"]),
        ("Galle", "Southern", ["Galle", "Hikkaduwa", "Ambalangoda", "Karapitiya"]),
        ("Matara", "Southern", ["Matara", "Weligama", "Akuressa"]),
        ("Hambantota", "Southern", ["Hambantota", "Tangalle", "Tissamaharama"]),
        ("Jaffna", "Northern", ["Jaffna", "Chavakachcheri", "Point Pedro"]),
        ("Kilinochchi", "Northern", ["Kilinochchi"]),
        ("Mannar", "Northern", ["Mannar"]),
        ("Vavuniya", "Northern", ["Vavuniya"]),
        ("Mullaitivu", "Northern", ["Mullaitivu"]),
        ("Batticaloa", "Eastern", ["Batticaloa", "Kattankudy"]),
        ("Ampara", "Eastern", ["Ampara", "Kalmunai"]),
        ("Trincomalee", "Eastern", ["Trincomalee", "Kinniya"]),
        ("Kurunegala", "North Western", ["Kurunegala", "Kuliyapitiya", "Narammala"]),
        ("Puttalam", "North Western", ["Puttalam", "Chilaw", "Wennappuwa"]),
        ("Anuradhapura", "North Central", ["Anuradhapura", "Kekirawa"]),
        ("Polonnaruwa", "North Central", ["Polonnaruwa", "Kaduruwela"]),
        ("Badulla", "Uva", ["Badulla", "Bandarawela", "Ella"]),
        ("Monaragala", "Uva", ["Monaragala", "Wellawaya"]),
        ("Ratnapura", "Sabaragamuwa", ["Ratnapura", "Embilipitiya", "Balangoda"]),
        ("Kegalle", "Sabaragamuwa", ["Kegalle", "Mawanella", "Warakapola"]),
    ];

    public static readonly Category[] Categories;
    public static readonly SubCategory[] SubCategories;
    public static readonly District[] Districts;
    public static readonly City[] Cities;

    static ReferenceData()
    {
        Categories = CategorySource
            .Select((c, i) => new Category { Id = i + 1, Slug = c.Slug, Name = c.Name, NameSi = c.Si, SortOrder = i })
            .ToArray();

        var subId = 0;
        SubCategories = CategorySource
            .SelectMany((c, ci) => c.Sub.Select((name, si) => new SubCategory
            {
                Id = ++subId, CategoryId = ci + 1, Slug = Slugify(name), Name = name, SortOrder = si,
            }))
            .ToArray();

        Districts = DistrictSource
            .Select((d, i) => new District { Id = i + 1, Name = d.Name, Province = d.Province })
            .ToArray();

        var cityId = 0;
        Cities = DistrictSource
            .SelectMany((d, di) => d.Cities.Select(name => new City { Id = ++cityId, DistrictId = di + 1, Name = name }))
            .ToArray();
    }

    public static string Slugify(string s) => NonAlphanumeric().Replace(s.ToLowerInvariant(), "-").Trim('-');

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphanumeric();
}
