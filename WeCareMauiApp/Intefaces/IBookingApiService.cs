using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;

namespace WeCareMauiApp.Intefaces
{
    public interface IBookingApiService
    {
        Task<List<Booking>> GetAllBookingsAsync();
        Task<Booking?> GetBookingByIdAsync(int bookingId);
        Task<List<Booking>> GetBookingsByCustomerIdAsync(int customerId);
        Task<List<Booking>> GetBookingsByWorkerIdAsync(int workerId);
        Task<List<Booking>> GetBookingsByJobIdAsync(int jobId);
        Task<Booking?> CreateBookingAsync(CreateBookingDTO createBookingDto);
        Task<bool> UpdateBookingStatusAsync(int bookingId, string status);
    }
}