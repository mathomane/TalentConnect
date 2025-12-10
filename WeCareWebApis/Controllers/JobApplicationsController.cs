using Microsoft.AspNetCore.Mvc;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobApplicationsController : ControllerBase
    {
        private readonly IJobApplicationService _jobApplicationService;

        public JobApplicationsController(IJobApplicationService jobApplicationService)
        {
            _jobApplicationService = jobApplicationService;
        }

        // GET: api/JobApplications
        [HttpGet]
        public IActionResult GetAllJobApplications()
        {
            try
            {
                List<JobApplication> jobApplications = _jobApplicationService.GetAllJobApplications();

                if (jobApplications == null)
                    return NotFound();

                return Ok(jobApplications);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/JobApplications/5
        [HttpGet("{id}")]
        public IActionResult GetJobApplicationById(int id)
        {
            try
            {
                JobApplication? jobApplication = _jobApplicationService.GetJobApplicationById(id);

                if (jobApplication == null)
                {
                    return NotFound();
                }

                return Ok(jobApplication);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: api/JobApplications/job/5
        [HttpGet("job/{jobId}")]
        public IActionResult GetJobApplicationsByJobId(int jobId)
        {
            try
            {
                List<JobApplication> jobApplications = _jobApplicationService.GetJobApplicationsByJobId(jobId);
                return Ok(jobApplications);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/JobApplications/worker/5
        [HttpGet("worker/{workerId}")]
        public IActionResult GetJobApplicationsByWorkerId(int workerId)
        {
            try
            {
                List<JobApplication> jobApplications = _jobApplicationService.GetJobApplicationsByWorkerId(workerId);
                return Ok(jobApplications);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // PUT: api/JobApplications/5
        [HttpPut("{id}")]
        public IActionResult PutJobApplication(int id, [FromBody] UpdateJobApplicationDTO updateJobApplicationDto)
        {
            if (updateJobApplicationDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Job Application Information Provided");
            }

            try
            {
                JobApplication? existingJobApplication = _jobApplicationService.GetJobApplicationById(id);

                if (existingJobApplication == null)
                {
                    return NotFound();
                }

                // Update only the fields that are provided
                if (!string.IsNullOrEmpty(updateJobApplicationDto.ProposalMessage))
                    existingJobApplication.ProposalMessage = updateJobApplicationDto.ProposalMessage;

                if (updateJobApplicationDto.ProposedRate.HasValue)
                    existingJobApplication.ProposedRate = updateJobApplicationDto.ProposedRate.Value;

                if (updateJobApplicationDto.ResponsedAt.HasValue)
                    existingJobApplication.ResponsedAt = updateJobApplicationDto.ResponsedAt.Value;

                return Ok(_jobApplicationService.EditJobApplication(existingJobApplication));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating job application: {ex.Message}");
            }
        }

        // POST: api/JobApplications
        [HttpPost]
        public IActionResult PostJobApplication([FromBody] CreateJobApplicationDTO createJobApplicationDto)
        {
            if (createJobApplicationDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Job Application Information Provided");
            }

            try
            {
                // Create new JobApplication entity from DTO
                var newJobApplication = new JobApplication
                {
                    JobId = createJobApplicationDto.JobId,
                    WorkerId = createJobApplicationDto.WorkerId,
                    ProposalMessage = createJobApplicationDto.ProposalMessage,
                    ProposedRate = createJobApplicationDto.ProposedRate
                };

                return Ok(_jobApplicationService.CreateJobApplication(newJobApplication));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating job application: {ex.Message}");
            }
        }

        // DELETE: api/JobApplications/5
        [HttpDelete("{id}")]
        public IActionResult DeleteJobApplication(int id)
        {
            try
            {
                JobApplication? jobApplication = _jobApplicationService.GetJobApplicationById(id);

                if (jobApplication == null)
                {
                    return NotFound();
                }
                else
                {
                    _jobApplicationService.DeleteJobApplicationById(id);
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