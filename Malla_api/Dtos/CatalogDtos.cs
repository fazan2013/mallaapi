namespace Malla_api.Dtos;

public record SubCategoryDto(int Id, string Slug, string Name);

public record CategoryDto(int Id, string Slug, string Name, string? Si, string? Ta, int AdCount, List<SubCategoryDto> Sub);

public record CityDto(int Id, string Name);

public record DistrictDto(int Id, string Name, string Province, List<CityDto> Cities);
