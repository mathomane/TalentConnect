using WeCare.CoreLib.Models;
using WeCareWebApis.Data;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Services
{
    public class BookingService : IBookingService
    {
        private readonly WeCareDbContext _context;

        public BookingService(WeCareDbContext context)
        {
            _context = context;
        }

        public List<Booking> GetAllBookings()
        {
            return _context.Bookings.ToList();
        }

        public Booking? GetBookingById(int id)
        {
            return _context.Bookings.FirstOrDefault(b => b.BookingId == id);
        }

        public bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingId == id);
        }

        public Booking CreateBooking(Booking booking)
        {
            // Clear navigation properties to avoid issues
            booking.Job = null;
            booking.Customer = null;
            booking.Worker = null;
            booking.Review = null;

            _context.Bookings.Add(booking);
            _context.SaveChanges();

            return GetBookingById(booking.BookingId) ?? booking;
        }

        public void DeleteBookingById(int id)
        {
            Booking? booking = GetBookingById(id);

            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                _context.SaveChanges();
            }
        }

        public Booking EditBooking(Booking booking)
        {
            Booking? existingBooking = GetBookingById(booking.BookingId);

            if (existingBooking != null)
            {
                existingBooking.JobId = booking.JobId;
                existingBooking.CustomerId = booking.CustomerId;
                existingBooking.WorkerId = booking.WorkerId;
                existingBooking.ReviewId = booking.ReviewId;
                existingBooking.BookingDate = booking.BookingDate;
                existingBooking.StartTime = booking.StartTime;
                existingBooking.EndTime = booking.EndTime;
                existingBooking.Service = booking.Service;
                existingBooking.SpecialRequirements = booking.SpecialRequirements;
                existingBooking.Status = booking.Status;
                existingBooking.WorkerConfirmedAt = booking.WorkerConfirmedAt;
                existingBooking.CustomerConfirmedAt = booking.CustomerConfirmedAt;
                existingBooking.UpdatedAt = DateTime.UtcNow;

                _context.SaveChanges();
                return existingBooking;
            }
            return booking;
        }

        public List<Booking> GetBookingsByCustomerId(int customerId)
        {
            return _context.Bookings.Where(b => b.CustomerId == customerId).ToList();
        }

        public List<Booking> GetBookingsByWorkerId(int workerId)
        {
            return _context.Bookings.Where(b => b.WorkerId == workerId).ToList();
        }

        public List<Booking> GetBookingsByJobId(int jobId)
        {
            return _context.Bookings.Where(b => b.JobId == jobId).ToList();
        }
    }
}