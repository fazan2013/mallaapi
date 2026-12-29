using Malla_api.Data;
using Malla_api.Dtos;
using Malla_api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Malla_api.Controllers;

[ApiController]
[Route("api")]
public class CatalogController(AppDbContext db) : ControllerBase
{
    /// <summary>All categories with their sub-categories and the number of live ads in each.</summary>
    [HttpGet("categories")]
    public Task<List<CategoryDto>> Categories(CancellationToken ct) =>
        db.Categories.AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .Select(c => new CategoryDto(
                c.Id, c.Slug, c.Name, c.NameSi, c.NameTa,
                c.Ads.Count(a => a.Status == AdStatus.Live),
                c.SubCategories.OrderBy(s => s.SortOrder).Select(s => new SubCategoryDto(s.Id, s.Slug, s.Name)).ToList()))
            .ToListAsync(ct);

    /// <summary>All districts with their cities.</summary>
    [HttpGet("locations")]
    public Task<List<DistrictDto>> Locations(CancellationToken ct) =>
        db.Districts.AsNoTracking()
            .OrderBy(d => d.Id)
            .Select(d => new DistrictDto(
                d.Id, d.Name, d.Province,
                d.Cities.OrderBy(c => c.Id).Select(c => new CityDto(c.Id, c.Name)).ToList()))
            .ToListAsync(ct);
}
