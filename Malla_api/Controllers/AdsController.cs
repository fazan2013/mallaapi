using Malla_api.Data;
using Malla_api.Dtos;
using Malla_api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Malla_api.Controllers;

[ApiController]
[Route("api/ads")]
public class AdsController(AppDbContext db) : ControllerBase
{
    private IQueryable<Ad> LiveAds => db.Ads.AsNoTracking().Where(a => a.Status == AdStatus.Live);

    [HttpGet]
    public async Task<PagedResult<AdDto>> Search([FromQuery] AdSearchQuery query, CancellationToken ct)
    {
        var ads = LiveAds;

        var q = query.Q?.Trim();
        if (!string.IsNullOrEmpty(q))
            ads = ads.Where(a => a.Title.Contains(q) || a.SubCategory.Name.Contains(q) || a.City.Name.Contains(q));
        if (!string.IsNullOrEmpty(query.Category))
            ads = ads.Where(a => a.Category.Slug == query.Category);
        if (!string.IsNullOrEmpty(query.District))
            ads = ads.Where(a => a.City.District.Name == query.District);
        if (query.Min is { } min)
            ads = ads.Where(a => a.Price >= min);
        if (query.Max is { } max)
            ads = ads.Where(a => a.Price <= max);
        if (Labels.ParseCondition(query.Condition) is { } condition)
            ads = ads.Where(a => a.Condition == condition);
        if (query.Verified)
            ads = ads.Where(a => a.User.IsVerified);

        ads = query.Sort switch
        {
            "price-asc" => ads.OrderBy(a => a.Price).ThenByDescending(a => a.CreatedAt),
            "price-desc" => ads.OrderByDescending(a => a.Price).ThenByDescending(a => a.CreatedAt),
            // newest, but featured ads float to the top like a paid boost
            _ => ads.OrderByDescending(a => a.IsFeatured).ThenByDescending(a => a.CreatedAt),
        };

        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);
        var total = await ads.CountAsync(ct);
        var items = await ads.Skip((page - 1) * pageSize).Take(pageSize).Select(AdDto.FromEntity).ToListAsync(ct);

        return new PagedResult<AdDto>(items, total, page, pageSize);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AdDto>> Get(int id, CancellationToken ct)
    {
        var ad = await LiveAds.Where(a => a.Id == id).Select(AdDto.FromEntity).FirstOrDefaultAsync(ct);
        return ad is null ? NotFound() : ad;
    }

    [HttpGet("{id:int}/similar")]
    public async Task<ActionResult<List<AdDto>>> Similar(int id, [FromQuery] int n = 4, CancellationToken ct = default)
    {
        var categoryId = await LiveAds.Where(a => a.Id == id).Select(a => (int?)a.CategoryId).FirstOrDefaultAsync(ct);
        if (categoryId is null) return NotFound();

        return await LiveAds
            .Where(a => a.CategoryId == categoryId && a.Id != id)
            .OrderByDescending(a => a.CreatedAt)
            .Take(Math.Clamp(n, 1, 20))
            .Select(AdDto.FromEntity)
            .ToListAsync(ct);
    }

    [HttpGet("featured")]
    public Task<List<AdDto>> Featured(CancellationToken ct) =>
        LiveAds.Where(a => a.IsFeatured).OrderByDescending(a => a.CreatedAt).Take(20).Select(AdDto.FromEntity).ToListAsync(ct);

    [HttpGet("latest")]
    public Task<List<AdDto>> Latest([FromQuery] int n = 8, CancellationToken ct = default) =>
        LiveAds.OrderByDescending(a => a.CreatedAt).Take(Math.Clamp(n, 1, 50)).Select(AdDto.FromEntity).ToListAsync(ct);
}
