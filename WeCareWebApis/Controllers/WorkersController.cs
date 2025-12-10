using Microsoft.AspNetCore.Mvc;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkersController : ControllerBase
    {
        private readonly IWorkerService _workerService;

        public WorkersController(IWorkerService workerService)
        {
          _workerService = workerService;
        }

   // GET: api/Workers
        [HttpGet]
        public IActionResult GetAllWorkers()
        {
         try
      {
    List<Worker> workers = _workerService.GetAllWorkers();

       if (workers == null)
   return NotFound();

       return Ok(workers);
        }
    catch (Exception ex)
            {
  return BadRequest($"Error retrieving workers: {ex.Message}");
    }
        }

      // GET: api/Workers/5
        [HttpGet("{id}")]
        public IActionResult GetWorkerById(int id)
        {
   try
   {
    Worker? worker = _workerService.GetWorkerById(id);

   if (worker == null)
   {
        return NotFound();
 }

           return Ok(worker);
  }
   catch (Exception ex)
        {
          return BadRequest($"Error retrieving worker: {ex.Message}");
        }
        }

        // PUT: api/Workers/5
        [HttpPut("{id}")]
  public IActionResult PutWorker(int id, [FromBody] UpdateWorkerDTO updateWorkerDto)
        {
            if (updateWorkerDto == null || !ModelState.IsValid)
        {
         return BadRequest("Incorrect Worker Information Provided");
       }

            try
            {
        Worker? existingWorker = _workerService.GetWorkerById(id);

     if (existingWorker == null)
       {
        return NotFound();
     }

         // Update only the fields that are provided
        if (!string.IsNullOrEmpty(updateWorkerDto.FirstName))
        existingWorker.FirstName = updateWorkerDto.FirstName;

          if (!string.IsNullOrEmpty(updateWorkerDto.LastName))
  existingWorker.LastName = updateWorkerDto.LastName;

       if (!string.IsNullOrEmpty(updateWorkerDto.PhoneNumber))
            existingWorker.PhoneNumber = updateWorkerDto.PhoneNumber;

  if (!string.IsNullOrEmpty(updateWorkerDto.Bio))
       existingWorker.Bio = updateWorkerDto.Bio;

    if (!string.IsNullOrEmpty(updateWorkerDto.Address))
         existingWorker.Address = updateWorkerDto.Address;

           if (!string.IsNullOrEmpty(updateWorkerDto.Skills))
    existingWorker.Skills = updateWorkerDto.Skills;

    if (updateWorkerDto.IsVerified.HasValue)
                    existingWorker.IsVerified = updateWorkerDto.IsVerified.Value;

            return Ok(_workerService.EditWorker(existingWorker));
   }
  catch (Exception ex)
 {
          return BadRequest($"Error updating worker: {ex.Message}");
            }
        }

        // POST: api/Workers
        [HttpPost]
        public IActionResult PostWorker([FromBody] CreateWorkerDTO createWorkerDto)
   {
 if (createWorkerDto == null || !ModelState.IsValid)
            {
  return BadRequest("Incorrect Worker Information Provided");
 }

  try
            {
  // Create new Worker entity from DTO
      var newWorker = new Worker
                {
    UserId = createWorkerDto.UserId,
         FirstName = createWorkerDto.FirstName,
    LastName = createWorkerDto.LastName,
         PhoneNumber = createWorkerDto.PhoneNumber,
          Bio = createWorkerDto.Bio,
 Address = createWorkerDto.Address,
       Skills = createWorkerDto.Skills,
     CreatedAt = DateTime.UtcNow,
        IsVerified = false // Default value
    };

           return Ok(_workerService.CreateWorker(newWorker));
  }
      catch (Exception ex)
            {
  return BadRequest($"Error creating worker: {ex.Message}");
    }
        }

        // DELETE: api/Workers/5
        [HttpDelete("{id}")]
        public IActionResult DeleteWorker(int id)
        {
         try
    {
                Worker? worker = _workerService.GetWorkerById(id);

     if (worker == null)
        {
   return NotFound();
            }

                _workerService.DeleteWorkerById(id);
return Ok();
            }
            catch (Exception ex)
            {
      return BadRequest($"Error deleting worker: {ex.Message}");
         }
        }
    }
}
