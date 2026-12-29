using Malla_api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Malla_api.Data.Seed;

/// <summary>
/// Development-only sample ads (the 24 mock ads from the frontend's src/data/ads.ts).
/// Runs from UseSeeding/UseAsyncSeeding after migrations are applied, and only when the Ads table is empty.
/// </summary>
public static class DemoData
{
    private record Seller(string Name, int MemberSince, bool Verified, string Phone, bool Shop = false);

    private record DemoAd(
        string Title, decimal Price, PriceUnit? Unit, bool Negotiable, string Category, string Sub,
        string District, string City, int MinutesAgo, AdCondition? Condition, bool Featured, bool Urgent,
        string Description, Dictionary<string, string> Specs, Seller Seller);

    private static readonly DemoAd[] Ads =
    [
        new("Toyota Aqua G 2014 – Excellent Condition", 7450000, null, true, "vehicles", "Cars", "Colombo", "Nugegoda", 12, AdCondition.Used, true, false,
            "First owner, full service records from Toyota Lanka. Hybrid battery in perfect health, 78,000 km. Leased car – lease can be transferred. Genuine buyers only.",
            new() { ["Brand"] = "Toyota", ["Model"] = "Aqua G", ["Year"] = "2014", ["Mileage"] = "78,000 km", ["Fuel"] = "Hybrid", ["Transmission"] = "Automatic" },
            new("Kasun Perera", 2021, true, "077 123 4567")),
        new("iPhone 15 Pro 256GB Natural Titanium", 318000, null, false, "mobiles", "Phones", "Colombo", "Colombo 1-15", 34, AdCondition.BrandNew, true, false,
            "Brand new sealed pack with 1 year company warranty. Islandwide delivery available, cash on delivery in Colombo.",
            new() { ["Brand"] = "Apple", ["Model"] = "iPhone 15 Pro", ["Storage"] = "256GB", ["Colour"] = "Natural Titanium", ["Warranty"] = "1 Year" },
            new("Celltronics Lanka", 2018, true, "071 555 0101", true)),
        new("12 Perch Bare Land – Maharagama, close to High Level Rd", 1350000, PriceUnit.Perch, true, "property", "Land", "Colombo", "Maharagama", 75, null, true, false,
            "Clear deeds, residential area, 400m to High Level Road. 20ft road access, all utilities available. Ideal for a house.",
            new() { ["Land size"] = "12 perches", ["Road access"] = "20 ft", ["Deeds"] = "Clear", ["Distance to town"] = "400 m" },
            new("Nimal Fernando", 2019, true, "076 222 9087")),
        new("Bajaj RE 4 Stroke Three Wheeler 2019", 1985000, null, true, "vehicles", "Three Wheelers", "Gampaha", "Kadawatha", 140, AdCondition.Used, false, true,
            "Well maintained, new tyres, all papers clear. Selling due to going abroad.",
            new() { ["Brand"] = "Bajaj", ["Model"] = "RE 4S", ["Year"] = "2019", ["Mileage"] = "54,000 km", ["Fuel"] = "Petrol" },
            new("Ruwan Jayasinghe", 2023, false, "070 333 1212")),
        new("Luxury 3BR Apartment for Rent – Rajagiriya", 285000, PriceUnit.Month, true, "property", "Apartments", "Colombo", "Rajagiriya", 200, null, true, false,
            "Fully furnished 3 bedroom apartment on the 14th floor with lake view. Pool, gym, 24h security and 1 parking slot. 6 months advance.",
            new() { ["Bedrooms"] = "3", ["Bathrooms"] = "2", ["Size"] = "1,450 sq ft", ["Furnished"] = "Yes", ["Floor"] = "14" },
            new("Prime Living Realty", 2017, true, "011 245 6789", true)),
        new("MacBook Air M3 13\" 16GB / 512GB", 389000, null, false, "electronics", "Laptops", "Kandy", "Kandy", 260, AdCondition.BrandNew, false, false,
            "Midnight colour, brand new sealed. 1 year warranty. Can meet in Kandy town.",
            new() { ["Brand"] = "Apple", ["Processor"] = "M3", ["RAM"] = "16GB", ["Storage"] = "512GB SSD", ["Screen"] = "13.6\"" },
            new("Kandy Tech Hub", 2020, true, "081 222 3344", true)),
        new("Teak Sofa Set 3+1+1 with Cushions", 145000, null, true, "home-garden", "Furniture", "Kurunegala", "Kurunegala", 320, AdCondition.Used, false, false,
            "Solid teak, 2 years old, cushions recently re-covered. Buyer must arrange transport.",
            new() { ["Material"] = "Teak", ["Seats"] = "5", ["Age"] = "2 years" },
            new("Dilani Wickramasinghe", 2022, false, "072 818 4545")),
        new("Honda Dio 2020 – Low Mileage", 545000, null, true, "vehicles", "Motorbikes", "Galle", "Hikkaduwa", 390, AdCondition.Used, false, false,
            "Only 9,800 km. Single owner, lady used. Revenue licence valid till 2027.",
            new() { ["Brand"] = "Honda", ["Model"] = "Dio", ["Year"] = "2020", ["Mileage"] = "9,800 km", ["Engine"] = "110 cc" },
            new("Sachini Silva", 2020, true, "077 909 1122")),
        new("Software Engineer (React) – Hybrid, Colombo 03", 350000, PriceUnit.Month, true, "jobs", "IT", "Colombo", "Colombo 1-15", 480, null, true, false,
            "3+ years experience in React and TypeScript. Hybrid work, medical insurance, annual bonus. Send your CV through Malla chat.",
            new() { ["Type"] = "Full time", ["Experience"] = "3+ years", ["Work"] = "Hybrid", ["Salary range"] = "Rs 250,000 – 350,000" },
            new("Lanka Digital Labs", 2016, true, "011 711 9000", true)),
        new("Samsung Galaxy S24 Ultra 512GB (Used, 6 months)", 265000, null, true, "mobiles", "Phones", "Gampaha", "Negombo", 530, AdCondition.Used, false, false,
            "Perfect condition, no scratches, with box and original charger. Battery health 97%.",
            new() { ["Brand"] = "Samsung", ["Model"] = "S24 Ultra", ["Storage"] = "512GB", ["Colour"] = "Titanium Grey" },
            new("Tharindu Gunasekara", 2021, false, "075 432 1098")),
        new("Golden Retriever Puppies – Vaccinated", 55000, null, false, "animals", "Dogs", "Kalutara", "Panadura", 610, null, false, false,
            "8 weeks old, first vaccination and deworming done. Parents can be seen.",
            new() { ["Breed"] = "Golden Retriever", ["Age"] = "8 weeks", ["Vaccinated"] = "Yes" },
            new("Happy Paws Kennel", 2019, true, "078 616 2020", true)),
        new("Solar Panel System 5kW – Installed with Inverter", 1150000, null, true, "business", "Solar", "Kurunegala", "Kuliyapitiya", 700, AdCondition.BrandNew, false, false,
            "Tier-1 panels with on-grid inverter, CEB net-plus support. 10 year panel warranty, installation included islandwide.",
            new() { ["Capacity"] = "5 kW", ["Panels"] = "10 x 550W", ["Inverter"] = "On-grid", ["Warranty"] = "10 years" },
            new("SunPower Lanka", 2018, true, "037 222 8899", true)),
        new("Toyota Hiace KDH Super GL 2015", 14200000, null, true, "vehicles", "Vans", "Kandy", "Peradeniya", 820, AdCondition.Used, true, false,
            "Dual A/C, 4WD, excellent body. Used for family purposes only. Full option.",
            new() { ["Brand"] = "Toyota", ["Model"] = "KDH Super GL", ["Year"] = "2015", ["Mileage"] = "142,000 km", ["Fuel"] = "Diesel" },
            new("Chaminda Rajapaksha", 2018, true, "071 787 6543")),
        new("Two Storey House – Kiribathgoda, 10 Perches", 32500000, null, true, "property", "Houses", "Gampaha", "Kiribathgoda", 960, null, false, false,
            "4 bedrooms, 3 bathrooms, servant room, 2 vehicle parking. Close to Kandy Road and schools.",
            new() { ["Bedrooms"] = "4", ["Bathrooms"] = "3", ["Land size"] = "10 perches", ["House size"] = "2,600 sq ft" },
            new("Ishara Senanayake", 2021, true, "077 400 5050")),
        new("Sony PlayStation 5 Slim + 2 Controllers", 172000, null, true, "electronics", "Gaming", "Matara", "Matara", 1100, AdCondition.Used, false, false,
            "Disc edition, 4 months used, with FIFA and Spider-Man 2. Warranty remaining.",
            new() { ["Brand"] = "Sony", ["Model"] = "PS5 Slim", ["Storage"] = "1TB", ["Extras"] = "2 controllers, 2 games" },
            new("Ravindu Abeysekara", 2024, false, "076 120 3434")),
        new("Handloom Saree Collection – Wholesale & Retail", 8500, null, false, "fashion", "Clothing", "Kandy", "Kundasale", 1300, AdCondition.BrandNew, false, false,
            "Authentic Sri Lankan handloom sarees in 30+ colours. Islandwide courier, Rs 450.",
            new() { ["Material"] = "Cotton handloom", ["Length"] = "6 yards", ["Delivery"] = "Islandwide" },
            new("Dumbara Weaves", 2017, true, "081 242 7777", true)),
        new("AC Repair & Full Service – Same Day", 4500, null, false, "services", "Repairs", "Colombo", "Dehiwala", 1500, null, false, false,
            "Gas refilling, servicing and installation for all brands. Colombo and suburbs, same day visit.",
            new() { ["Area"] = "Colombo & suburbs", ["Availability"] = "7 days", ["Starting from"] = "Rs 4,500" },
            new("CoolFix Engineering", 2019, true, "070 700 8080", true)),
        new("Ceylon Cinnamon Alba Grade – 1kg", 6800, null, false, "agriculture", "Tea & Spices", "Galle", "Ambalangoda", 1800, null, false, false,
            "Direct from our estate. Alba grade, hand-peeled. Bulk orders welcome.",
            new() { ["Grade"] = "Alba", ["Weight"] = "1 kg", ["Origin"] = "Galle District" },
            new("Ruhunu Spice Estate", 2020, true, "091 225 3311", true)),
        new("Mountain Bike 27.5\" – Shimano 21 Speed", 48000, null, true, "hobby-sport", "Bicycles", "Badulla", "Bandarawela", 2100, AdCondition.Used, false, false,
            "Aluminium frame, disc brakes, front suspension. Used for 1 year.",
            new() { ["Wheel size"] = "27.5\"", ["Gears"] = "21 speed", ["Brakes"] = "Disc" },
            new("Nuwan Herath", 2022, false, "072 345 6789")),
        new("A/L Combined Maths Group Classes – Online & Physical", 3500, PriceUnit.Month, false, "education", "Classes", "Jaffna", "Jaffna", 2400, null, false, false,
            "Sinhala, Tamil and English medium. Theory and revision, weekend classes.",
            new() { ["Subject"] = "Combined Maths", ["Medium"] = "Sinhala / Tamil / English", ["Mode"] = "Online & Physical" },
            new("Excel Academy", 2018, true, "021 222 4545", true)),
        new("LG 55\" 4K OLED Smart TV", 395000, null, true, "electronics", "TVs", "Colombo", "Battaramulla", 2700, AdCondition.Reconditioned, false, false,
            "Imported, perfect panel, with wall bracket and remote. 6 month shop warranty.",
            new() { ["Brand"] = "LG", ["Size"] = "55\"", ["Type"] = "OLED 4K", ["Warranty"] = "6 months" },
            new("Vision Electronics", 2019, true, "011 285 4400", true)),
        new("Home Made Lamprais – Orders for Events", 1200, null, false, "food", "Home Made", "Colombo", "Mount Lavinia", 3000, null, false, false,
            "Traditional Dutch Burgher lamprais, min order 20 packets. Delivery within 10km.",
            new() { ["Minimum order"] = "20 packets", ["Delivery"] = "Within 10 km" },
            new("Aunty Rita's Kitchen", 2023, false, "077 662 1188")),
        new("Suzuki Wagon R Stingray 2017", 6950000, null, true, "vehicles", "Cars", "Anuradhapura", "Anuradhapura", 3400, AdCondition.Used, false, false,
            "Push start, multi-function steering, reverse camera. Registered 2018.",
            new() { ["Brand"] = "Suzuki", ["Model"] = "Wagon R Stingray", ["Year"] = "2017", ["Mileage"] = "61,000 km", ["Fuel"] = "Petrol" },
            new("Lahiru Bandara", 2020, true, "071 010 2323")),
        new("Annex for Rent – Kottawa (Girls only)", 35000, PriceUnit.Month, false, "property", "Rooms & Annexes", "Colombo", "Kottawa", 3900, null, false, true,
            "Single room with attached bathroom and kitchen pantry. Separate entrance. 3 months advance.",
            new() { ["Rooms"] = "1", ["Bathroom"] = "Attached", ["Furnished"] = "Partly" },
            new("Mrs. Kumari", 2024, false, "070 456 7890")),
    ];

    public static void Seed(DbContext db) => SeedAsync(db, CancellationToken.None).GetAwaiter().GetResult();

    public static async Task SeedAsync(DbContext db, CancellationToken ct)
    {
        if (await db.Set<Ad>().AnyAsync(ct)) return;

        var categories = await db.Set<Category>().Include(c => c.SubCategories).ToDictionaryAsync(c => c.Slug, ct);
        var cities = await db.Set<City>().Include(c => c.District).ToListAsync(ct);
        var users = new Dictionary<string, User>();
        var now = DateTime.UtcNow;

        foreach (var d in Ads)
        {
            var phone = d.Seller.Phone.Replace(" ", "");
            if (!users.TryGetValue(phone, out var user))
            {
                user = new User
                {
                    Phone = phone, Name = d.Seller.Name, IsVerified = d.Seller.Verified, IsShop = d.Seller.Shop,
                    CreatedAt = new DateTime(d.Seller.MemberSince, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                };
                users[phone] = user;
            }

            var category = categories[d.Category];
            var createdAt = now.AddMinutes(-d.MinutesAgo);
            db.Add(new Ad
            {
                User = user,
                CategoryId = category.Id,
                SubCategoryId = category.SubCategories.Single(s => s.Name == d.Sub).Id,
                CityId = cities.Single(c => c.Name == d.City && c.District.Name == d.District).Id,
                Title = d.Title, Description = d.Description, Price = d.Price, PriceUnit = d.Unit,
                Negotiable = d.Negotiable, Condition = d.Condition, Status = AdStatus.Live,
                IsFeatured = d.Featured, IsUrgent = d.Urgent, Specs = d.Specs,
                CreatedAt = createdAt, ExpiresAt = createdAt.AddDays(60),
            });
        }

        await db.SaveChangesAsync(ct);
    }
}
