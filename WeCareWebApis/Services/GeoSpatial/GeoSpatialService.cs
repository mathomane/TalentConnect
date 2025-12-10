using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using WeCareWebApis.Data;
using WeCare.CoreLib.Models.DTOs;
using System.Reflection;
using System.Data;

namespace WeCareWebApis.Services;

public class GeoSpatialService : IGeoSpatialService
{
  private readonly WeCareDbContext _context;
    private readonly ILogger<GeoSpatialService> _logger;
 private static string? _sqlQuery;

 public GeoSpatialService(WeCareDbContext context, ILogger<GeoSpatialService> logger)
    {
    _context = context;
        _logger = logger;
 }

public async Task<LocationRequest?> GetLocationByUserIdAsync(int userId)
    {
        try
  {
            var location = await _context.Locations
      .Where(l => l.UserId == userId)
    .FirstOrDefaultAsync();

   if (location == null)
            {
       _logger.LogWarning("No location found for user ID: {UserId}", userId);
    return null;
 }

            return new LocationRequest
  {
     Latitude = location.Latitude,
                Longitude = location.Longitude
       };
   }
        catch (Exception ex)
        {
      _logger.LogError(ex, "Error retrieving location for user ID: {UserId}", userId);
            return null;
        }
 }

    public async Task<IEnumerable<LocationResult>> GetLocationsWithinRadiusAsync(
      decimal latitude, 
        decimal longitude, 
    decimal radiusKm)
    {
  try
        {
       if (_sqlQuery == null)
   {
  _sqlQuery = LoadEmbeddedSqlQuery();
      }

      var radiusInMeters = (double)(radiusKm * 1000);

 var currentLocation = Microsoft.SqlServer.Types.SqlGeography.Point(
    (double)latitude,
         (double)longitude,
        4326);

        var locationParam = new SqlParameter("@CurrentLocation", SqlDbType.Udt)
    {
         UdtTypeName = "geography",
     Value = currentLocation
       };

  var radiusParam = new SqlParameter("@RadiusInMeters", SqlDbType.Float)
{
   Value = radiusInMeters
 };

       var locations = await _context.Database
     .SqlQueryRaw<LocationResult>(
        _sqlQuery,
     locationParam,
  radiusParam)
         .ToListAsync();

     _logger.LogInformation(
    "Found {Count} locations within {Radius}km of ({Lat}, {Lon})",
 locations.Count, radiusKm, latitude, longitude);

   return locations;
  }
    catch (Exception ex)
  {
  _logger.LogError(ex, 
 "Error finding locations within {Radius}km of ({Lat}, {Lon})", 
          radiusKm, latitude, longitude);
       
   // Return empty collection on error rather than throwing
         return new List<LocationResult>();
        }
    }

    private static string LoadEmbeddedSqlQuery()
  {
  try
        {
      var assembly = Assembly.GetExecutingAssembly();
    var resourceName = "WeCareWebApis.Queries.LocationsWithinRadius.sql";

       using var stream = assembly.GetManifestResourceStream(resourceName);
  if (stream == null)
 {
  var availableResources = assembly.GetManifestResourceNames();
     var resourceList = string.Join(", ", availableResources);
           throw new InvalidOperationException(
           $"Could not find embedded resource: {resourceName}. Available resources: {resourceList}");
    }

     using var reader = new StreamReader(stream);
       return reader.ReadToEnd();
     }
  catch (Exception ex)
        {
   throw new InvalidOperationException(
       "Failed to load embedded SQL query for geospatial operations.", ex);
 }
    }
}
