using Microsoft.EntityFrameworkCore;
using WeCare.CoreLib.Models;
using WeCareWebApis.Data;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Services
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly WeCareDbContext _context;

        public JobApplicationService(WeCareDbContext context)
        {
            _context = context;
        }

        public List<JobApplication> GetAllJobApplications()
        {
            return _context.JobApplications
                .Include(ja => ja.Worker)
                .Include(ja => ja.Job)
                .ToList();
        }

        public JobApplication? GetJobApplicationById(int id)
        {
            return _context.JobApplications
                .Include(ja => ja.Worker)
                .Include(ja => ja.Job)
                .FirstOrDefault(ja => ja.ApplicationId == id);
        }

        public bool JobApplicationExists(int id)
        {
            return _context.JobApplications.Any(e => e.ApplicationId == id);
        }

        public JobApplication CreateJobApplication(JobApplication jobApplication)
        {
            // Clear navigation properties to avoid issues
            jobApplication.Job = null;
            jobApplication.Worker = null;

            _context.JobApplications.Add(jobApplication);
            _context.SaveChanges();

            return GetJobApplicationById(jobApplication.ApplicationId) ?? jobApplication;
        }

        public void DeleteJobApplicationById(int id)
        {
            JobApplication? jobApplication = GetJobApplicationById(id);

            if (jobApplication != null)
            {
                _context.JobApplications.Remove(jobApplication);
                _context.SaveChanges();
            }
        }

        public JobApplication EditJobApplication(JobApplication jobApplication)
        {
            JobApplication? existingJobApplication = GetJobApplicationById(jobApplication.ApplicationId);

            if (existingJobApplication != null)
            {
                existingJobApplication.JobId = jobApplication.JobId;
                existingJobApplication.WorkerId = jobApplication.WorkerId;
                existingJobApplication.ProposalMessage = jobApplication.ProposalMessage;
                existingJobApplication.ProposedRate = jobApplication.ProposedRate;
                existingJobApplication.ResponsedAt = jobApplication.ResponsedAt;

                _context.SaveChanges();
                return existingJobApplication;
            }
            return jobApplication;
        }

        public List<JobApplication> GetJobApplicationsByJobId(int jobId)
        {
            return _context.JobApplications
                .Include(ja => ja.Worker)
                .Include(ja => ja.Job)
                .Where(ja => ja.JobId == jobId)
                .ToList();
        }

        public List<JobApplication> GetJobApplicationsByWorkerId(int workerId)
        {
            return _context.JobApplications
                .Include(ja => ja.Worker)
                .Include(ja => ja.Job)
                .Where(ja => ja.WorkerId == workerId)
                .ToList();
        }
    }
}