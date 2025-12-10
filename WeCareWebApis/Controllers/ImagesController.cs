using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeCareWebApis.Data;

namespace WeCareWebApis.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImagesController : ControllerBase
{
    private readonly WeCareDbContext _context;

    public ImagesController(WeCareDbContext context)
    {
        _context = context;
    }

    [HttpGet("worker/{workerId}")]
    public async Task<IActionResult> GetWorkerImage(int workerId)
    {
        try
        {
            var worker = await _context.Workers.FindAsync(workerId);
            if (worker == null)
            {
                return NotFound("Worker not found");
            }

            if (worker.ImageData == null || worker.ImageData.Length == 0)
            {
                return NotFound("No image found for this worker");
            }

            var contentType = worker.ImageContentType ?? "image/png";
            return File(worker.ImageData, contentType);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error retrieving worker image: {ex.Message}");
        }
    }

    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetCustomerImage(int customerId)
    {
        try
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null)
            {
                return NotFound("Customer not found");
            }

            if (customer.ImageData == null || customer.ImageData.Length == 0)
            {
                return NotFound("No image found for this customer");
            }

            var contentType = customer.ImageContentType ?? "image/png";
            return File(customer.ImageData, contentType);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error retrieving customer image: {ex.Message}");
        }
    }

    [HttpGet("test-seeding")]
    public async Task<IActionResult> TestImageSeeding()
    {
        try
        {
            var workers = await _context.Workers.ToListAsync();
            var customers = await _context.Customers.ToListAsync();

            var workersWithImages = workers.Where(w => w.ImageData != null && w.ImageData.Length > 0).Count();
            var customersWithImages = customers.Where(c => c.ImageData != null && c.ImageData.Length > 0).Count();

            return Ok(new
            {
                TotalWorkers = workers.Count,
                WorkersWithImages = workersWithImages,
                TotalCustomers = customers.Count,
                CustomersWithImages = customersWithImages,
                Message = "Image seeding test completed",
                Workers = workers.Take(3).Select(w => new {
                    w.WorkerId,
                    w.FirstName,
                    w.LastName,
                    ImageSize = w.ImageData?.Length ?? 0,
                    w.ImageFileName,
                    w.ImageContentType
                }),
                Customers = customers.Take(3).Select(c => new {
                    c.CustomerId,
                    c.FirstName,
                    c.LastName,
                    ImageSize = c.ImageData?.Length ?? 0,
                    c.ImageFileName,
                    c.ImageContentType
                })
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error testing image seeding: {ex.Message}");
        }
    }
}