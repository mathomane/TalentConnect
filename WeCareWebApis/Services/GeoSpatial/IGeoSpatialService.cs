using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;

namespace WeCareWebApis.Services;

public interface IGeoSpatialService
{
    Task<LocationRequest?> GetLocationByUserIdAsync(int userId);
    Task<IEnumerable<LocationResult>> GetLocationsWithinRadiusAsync(decimal latitude, decimal longitude, decimal radiusKm);
}
