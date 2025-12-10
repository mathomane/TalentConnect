using WeCare.CoreLib.Models;

namespace WeCareWebApis.Interfaces
{
    public interface IBookingService
    {
        Booking CreateBooking(Booking booking);
        void DeleteBookingById(int id);
        Booking EditBooking(Booking booking);
        List<Booking> GetAllBookings();
        Booking? GetBookingById(int id);
        bool BookingExists(int id);
        List<Booking> GetBookingsByCustomerId(int customerId);
        List<Booking> GetBookingsByWorkerId(int workerId);
        List<Booking> GetBookingsByJobId(int jobId);
    }
}