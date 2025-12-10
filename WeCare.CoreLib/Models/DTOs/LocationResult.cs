using System.Security.Cryptography.X509Certificates;

namespace WeCare.CoreLib.Models.DTOs;

public class LocationResult
{
    public int LocationID { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;

    public bool IsVerified { get; set; }
    public string Skills { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public double DistanceInMeters { get; set; }
    public double DistanceInKm { get; set; }
}

public class LocationRequest
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    
}
