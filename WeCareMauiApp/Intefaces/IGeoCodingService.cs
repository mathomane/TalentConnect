using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCareMauiApp.Intefaces
{
    public interface IGeoCodingService
    {
        Task<Location>? GetCoordinatesAsync();
        Task<string> GetGeocodeReverseData(double latitude, double longitude);
    }
}
