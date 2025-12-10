using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Devices.Sensors;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.Services
{
    public class GeoCodingLocationService : IGeoCodingService

    {
        private  readonly string _address;
        private Location _location;
        public GeoCodingLocationService(string address) 
        {
            _address = address;
        }

        public async Task<Location>? GetCoordinatesAsync()
        {
            IEnumerable<Location> locations = await Geocoding.Default.GetLocationsAsync(_address);

            _location = locations.FirstOrDefault();
            if (_location == null)
            {
                Debug.WriteLine("Location Could not be mapped");
            }
            return _location;
        }

        public async Task<string> GetGeocodeReverseData(double latitude,double longitude)
        { IEnumerable<Placemark> placemarks = await Geocoding.Default.GetPlacemarksAsync(latitude, longitude);
            Placemark placemark = placemarks?.FirstOrDefault();
            if (placemark == null)
            {
                Debug.WriteLine("Placemark not found");
                return string.Empty;
            }
            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrEmpty(placemark.SubLocality))
                sb.Append(placemark.SubLocality + ", ");
            if (!string.IsNullOrEmpty(placemark.Locality))
                sb.Append(placemark.Locality + ", ");
            if (!string.IsNullOrEmpty(placemark.AdminArea))
                sb.Append(placemark.AdminArea + ", ");
            return sb.ToString().TrimEnd(' ', ',');
        }

    }
}
