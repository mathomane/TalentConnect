using WeCare.CoreLib.Models;

namespace WeCareMauiApp.Intefaces
{
    public interface IJobApiService
    {
        Task<List<Job>> GetAllJobsAsync();
        Task<Job?> GetJobByIdAsync(int jobId);
        Task<List<Job>> GetJobsByCustomerIdAsync(int customerId);
        Task<Job?> CreateJobAsync(Job job);
        Task<bool> UpdateJobStatusAsync(int jobId, string status);
    }
}
