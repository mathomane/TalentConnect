using WeCare.CoreLib.Models;

namespace WeCareWebApis.Interfaces
{
    public interface IJobApplicationService
    {
        JobApplication CreateJobApplication(JobApplication jobApplication);
        void DeleteJobApplicationById(int id);
        JobApplication EditJobApplication(JobApplication jobApplication);
        List<JobApplication> GetAllJobApplications();
        JobApplication? GetJobApplicationById(int id);
        bool JobApplicationExists(int id);
        List<JobApplication> GetJobApplicationsByJobId(int jobId);
        List<JobApplication> GetJobApplicationsByWorkerId(int workerId);
    }
}