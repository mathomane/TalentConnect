using WeCare.CoreLib.Models;

namespace WeCareWebApis.Interfaces
{
    public interface IJobService
    {
        List<Job> GetAllJobs();
        Job? GetJobById(int id);
        bool JobExists(int id);
        Job CreateJob(Job job);
        void DeleteJobById(int id);
        Job EditJob(Job job);
        List<Job> GetJobsByCustomerId(int customerId);
    }
}