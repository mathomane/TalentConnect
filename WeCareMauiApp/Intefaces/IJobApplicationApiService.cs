using System.Collections.Generic;
using System.Threading.Tasks;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;

namespace WeCareMauiApp.Intefaces
{
    public interface IJobApplicationApiService
    {
        Task<JobApplication?> CreateAsync(CreateJobApplicationDTO dto);
        Task<List<JobApplication>> GetByJobIdAsync(int jobId);
        Task<bool> DeleteAsync(int applicationId);
    }
}
