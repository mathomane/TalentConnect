using Microsoft.AspNetCore.Mvc;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        // GET: api/Jobs
        [HttpGet]
        public IActionResult GetAllJobs()
        {
            try
            {
                List<Job> jobs = _jobService.GetAllJobs();

                if (jobs == null)
                    return NotFound();

                return Ok(jobs);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/Jobs/5
        [HttpGet("{id}")]
        public IActionResult GetJobById(int id)
        {
            try
            {
                Job? job = _jobService.GetJobById(id);

                if (job == null)
                {
                    return NotFound();
                }

                return Ok(job);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: api/Jobs/Customer/5
        [HttpGet("Customer/{customerId}")]
        public IActionResult GetJobsByCustomerId(int customerId)
        {
            try
            {
                List<Job> jobs = _jobService.GetJobsByCustomerId(customerId);

                if (jobs == null || jobs.Count == 0)
                {
                    return NotFound();
                }

                return Ok(jobs);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // PUT: api/Jobs/5
        [HttpPut("{id}")]
        public IActionResult PutJob(int id, [FromBody] UpdateJobDTO updateJobDto)
        {
            if (updateJobDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Job Information Provided");
            }

            try
            {
                Job? existingJob = _jobService.GetJobById(id);

                if (existingJob == null)
                {
                    return NotFound();
                }

                // Update only the fields that are provided
                if (!string.IsNullOrEmpty(updateJobDto.Title))
                    existingJob.Title = updateJobDto.Title;

                if (!string.IsNullOrEmpty(updateJobDto.Description))
                    existingJob.Description = updateJobDto.Description;

                if (updateJobDto.StartTime.HasValue)
                    existingJob.StartTime = updateJobDto.StartTime.Value;

                if (updateJobDto.EndTime.HasValue)
                    existingJob.EndTime = updateJobDto.EndTime.Value;

                if (!string.IsNullOrEmpty(updateJobDto.Address))
                    existingJob.Address = updateJobDto.Address;

                if (!string.IsNullOrEmpty(updateJobDto.ServiceType))
                    existingJob.ServiceType = updateJobDto.ServiceType;

                if (updateJobDto.ProposedAmount.HasValue)
                    existingJob.ProposedAmount = updateJobDto.ProposedAmount.Value;

                if (!string.IsNullOrEmpty(updateJobDto.Status))
                    existingJob.Status = updateJobDto.Status;

                if (!string.IsNullOrEmpty(updateJobDto.Requirements))
                    existingJob.Requirements = updateJobDto.Requirements;

                existingJob.UpdatedAt = DateTime.UtcNow;

                return Ok(_jobService.EditJob(existingJob));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating job: {ex.Message}");
            }
        }

        // POST: api/Jobs
        [HttpPost]
        public IActionResult PostJob([FromBody] CreateJobDTO createJobDto)
        {
            if (createJobDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Job Information Provided");
            }

            try
            {
                // Create new Job entity from DTO
                var newJob = new Job
                {
                    CustomerId = createJobDto.CustomerId,
                    Title = createJobDto.Title,
                    Description = createJobDto.Description,
                    StartTime = createJobDto.StartTime,
                    EndTime = createJobDto.EndTime,
                    Address = createJobDto.Address,
                    ServiceType = createJobDto.ServiceType,
                    ProposedAmount = createJobDto.ProposedAmount,
                    Requirements = createJobDto.Requirements,
                    Status = "Open", // Default status
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                return Ok(_jobService.CreateJob(newJob));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating job: {ex.Message}");
            }
        }

        // DELETE: api/Jobs/5
        [HttpDelete("{id}")]
        public IActionResult DeleteJob(int id)
        {
            try
            {
                Job? job = _jobService.GetJobById(id);

                if (job == null)
                {
                    return NotFound();
                }
                else
                {
                    _jobService.DeleteJobById(id);
                    return Ok();
                }
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }
    }
}