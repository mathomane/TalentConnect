using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeCare.CoreLib.Models;

namespace WeCareMauiApp.Intefaces
{
    public interface IReviewApiService
    {
  Task<List<Review>> GetAllReviewsAsync();
  Task<Review?> GetReviewByIdAsync(int reviewId);
        Task<List<Review>> GetReviewsByCustomerIdAsync(int customerId);
        Task<List<Review>> GetReviewsByWorkerIdAsync(int workerId);
        Task<List<Review>> GetReviewsByBookingIdAsync(int bookingId);
    }
}