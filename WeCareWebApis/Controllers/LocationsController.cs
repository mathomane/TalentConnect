using Microsoft.AspNetCore.Mvc;
using WeCare.CoreLib.Models.DTOs;
using WeCareWebApis.Services;

namespace WeCareWebApis.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly IGeoSpatialService _geoSpatialService;
    private readonly ILogger<LocationsController> _logger;

    public LocationsController(IGeoSpatialService geoSpatialService, ILogger<LocationsController> logger)
    {
        _geoSpatialService = geoSpatialService;
        _logger = logger;
    }

    [HttpGet("nearby")]
    public async Task<ActionResult<IEnumerable<LocationResult>>> GetLocationsWithinRadius(
        [FromQuery] decimal latitude,
        [FromQuery] decimal longitude,
        [FromQuery] decimal radiusKm)
    {
        try
        {
            // Validate input parameters
            if (latitude < -90 || latitude > 90)
            {
                return BadRequest("Latitude must be between -90 and 90 degrees.");
            }

            if (longitude < -180 || longitude > 180)
            {
                return BadRequest("Longitude must be between -180 and 180 degrees.");
            }

            if (radiusKm <= 0)
            {
                return BadRequest("Radius must be greater than zero.");
            }

            var locations = await _geoSpatialService.GetLocationsWithinRadiusAsync(latitude, longitude, radiusKm);

            return Ok(locations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving locations within radius");
            return StatusCode(500, "An error occurred while processing your request.");
        }
    }

    [HttpGet("user/{userId}/location")]
    public async Task<ActionResult<LocationRequest>> GetLocationByUserId(int userId)
    {
        try
        {
            if (userId <= 0)
            {
                return BadRequest("Valid user ID is required.");
            }

            var locationRequest = await _geoSpatialService.GetLocationByUserIdAsync(userId);

            if (locationRequest == null)
            {
                return NotFound($"No location found for user ID: {userId}");
            }

            return Ok(locationRequest);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving location for user ID: {UserId}", userId);
            return StatusCode(500, "An error occurred while processing your request.");
        }
    }

    [HttpGet("locRequest")]
    public async Task<ActionResult<LocationRequest>> GetLocationRequest(int userId)
    {
        try
        {
            var locationRequest = await _geoSpatialService.GetLocationByUserIdAsync(userId);

            if (locationRequest == null)
            {
                return NotFound($"No location found for user ID: {userId}");
            }

            return Ok(locationRequest);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating location request");
            return StatusCode(500, "An error occurred while processing your request.");
        }
    }
}
