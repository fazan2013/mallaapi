namespace Malla_api.Entities;

public class District
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Province { get; set; } = "";

    public List<City> Cities { get; set; } = [];
}

public class City
{
    public int Id { get; set; }
    public int DistrictId { get; set; }
    public string Name { get; set; } = "";

    public District District { get; set; } = null!;
}
