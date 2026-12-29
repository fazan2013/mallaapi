namespace Malla_api.Entities;

public class User
{
    public int Id { get; set; }
    /// <summary>Normalised local format, e.g. "0771234567". Login identity.</summary>
    public string Phone { get; set; } = "";
    public string Name { get; set; } = "";
    public bool IsVerified { get; set; }
    public bool IsShop { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Ad> Ads { get; set; } = [];
}
