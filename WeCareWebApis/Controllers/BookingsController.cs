using Microsoft.AspNetCore.Mvc;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        // GET: api/Bookings
        [HttpGet]
        public IActionResult GetAllBookings()
        {
            try
            {
                List<Booking> bookings = _bookingService.GetAllBookings();

                if (bookings == null)
                    return NotFound();

                return Ok(bookings);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/Bookings/5
        [HttpGet("{id}")]
        public IActionResult GetBookingById(int id)
        {
            try
            {
                Booking? booking = _bookingService.GetBookingById(id);

                if (booking == null)
                {
                    return NotFound();
                }

                return Ok(booking);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: api/Bookings/customer/5
        [HttpGet("customer/{customerId}")]
        public IActionResult GetBookingsByCustomerId(int customerId)
        {
            try
            {
                List<Booking> bookings = _bookingService.GetBookingsByCustomerId(customerId);
                return Ok(bookings);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/Bookings/worker/5
        [HttpGet("worker/{workerId}")]
        public IActionResult GetBookingsByWorkerId(int workerId)
        {
            try
            {
                List<Booking> bookings = _bookingService.GetBookingsByWorkerId(workerId);
                return Ok(bookings);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/Bookings/job/5
        [HttpGet("job/{jobId}")]
        public IActionResult GetBookingsByJobId(int jobId)
        {
            try
            {
                List<Booking> bookings = _bookingService.GetBookingsByJobId(jobId);
                return Ok(bookings);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // PUT: api/Bookings/5
        [HttpPut("{id}")]
        public IActionResult PutBooking(int id, [FromBody] UpdateBookingDTO updateBookingDto)
        {
            if (updateBookingDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Booking Information Provided");
            }

            try
            {
                Booking? existingBooking = _bookingService.GetBookingById(id);

                if (existingBooking == null)
                {
                    return NotFound();
                }

                // Update only the fields that are provided
                if (updateBookingDto.BookingDate.HasValue)
                    existingBooking.BookingDate = updateBookingDto.BookingDate.Value;

                if (updateBookingDto.StartTime.HasValue)
                    existingBooking.StartTime = updateBookingDto.StartTime.Value;

                if (updateBookingDto.EndTime.HasValue)
                    existingBooking.EndTime = updateBookingDto.EndTime.Value;

                if (!string.IsNullOrEmpty(updateBookingDto.Service))
                    existingBooking.Service = updateBookingDto.Service;

                if (!string.IsNullOrEmpty(updateBookingDto.SpecialRequirements))
                    existingBooking.SpecialRequirements = updateBookingDto.SpecialRequirements;

                if (!string.IsNullOrEmpty(updateBookingDto.Status))
                    existingBooking.Status = updateBookingDto.Status;

                if (updateBookingDto.WorkerConfirmedAt.HasValue)
                    existingBooking.WorkerConfirmedAt = updateBookingDto.WorkerConfirmedAt.Value;

                if (updateBookingDto.CustomerConfirmedAt.HasValue)
                    existingBooking.CustomerConfirmedAt = updateBookingDto.CustomerConfirmedAt.Value;

                existingBooking.UpdatedAt = DateTime.UtcNow;

                return Ok(_bookingService.EditBooking(existingBooking));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating booking: {ex.Message}");
            }
        }

        // POST: api/Bookings
        [HttpPost]
        public IActionResult PostBooking([FromBody] CreateBookingDTO createBookingDto)
        {
            if (createBookingDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Booking Information Provided");
            }

            try
            {
                // Create new Booking entity from DTO
                var newBooking = new Booking
                {
                    JobId = createBookingDto.JobId,
                    CustomerId = createBookingDto.CustomerId,
                    WorkerId = createBookingDto.WorkerId,
                    BookingDate = createBookingDto.BookingDate,
                    StartTime = createBookingDto.StartTime,
                    EndTime = createBookingDto.EndTime,
                    Service = createBookingDto.Service,
                    SpecialRequirements = createBookingDto.SpecialRequirements,
                    Status = "Pending", // Default status
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                return Ok(_bookingService.CreateBooking(newBooking));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating booking: {ex.Message}");
            }
        }

        // DELETE: api/Bookings/5
        [HttpDelete("{id}")]
        public IActionResult DeleteBooking(int id)
        {
            try
            {
                Booking? booking = _bookingService.GetBookingById(id);

                if (booking == null)
                {
                    return NotFound();
                }
                else
                {
                    _bookingService.DeleteBookingById(id);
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