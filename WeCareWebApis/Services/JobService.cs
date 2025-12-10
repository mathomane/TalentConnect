using WeCare.CoreLib.Models;
using WeCareWebApis.Data;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Services
{
    public class JobService : IJobService
    {
        private readonly WeCareDbContext _context;

        public JobService(WeCareDbContext context)
        {
            _context = context;
        }

        public List<Job> GetAllJobs()
        {
            return _context.Jobs.ToList();
        }

        public Job? GetJobById(int id)
        {
            return _context.Jobs.FirstOrDefault(j => j.JobId == id);
        }

        public bool JobExists(int id)
        {
            return _context.Jobs.Any(e => e.JobId == id);
        }

        public Job CreateJob(Job job)
        {
            _context.Jobs.Add(job);
            _context.SaveChanges();

            return GetJobById(job.JobId) ?? job;
        }

        public void DeleteJobById(int id)
        {
            Job? job = GetJobById(id);

            if (job != null)
            {
                _context.Jobs.Remove(job);
                _context.SaveChanges();
            }
        }

        public Job EditJob(Job job)
        {
            Job? existingJob = GetJobById(job.JobId);

            if (existingJob != null)
            {
                existingJob.CustomerId = job.CustomerId;
                existingJob.BookingId = job.BookingId;
                existingJob.Title = job.Title;
                existingJob.Description = job.Description;
                existingJob.StartTime = job.StartTime;
                existingJob.EndTime = job.EndTime;
                existingJob.Address = job.Address;
                existingJob.ServiceType = job.ServiceType;
                existingJob.Status = job.Status;
                existingJob.Requirements = job.Requirements;
                existingJob.UpdatedAt = DateTime.UtcNow;

                _context.SaveChanges();
                return existingJob;
            }
            return job;
        }

        public List<Job> GetJobsByCustomerId(int customerId)
        {
            return _context.Jobs.Where(j => j.CustomerId == customerId).ToList();
        }
    }
}