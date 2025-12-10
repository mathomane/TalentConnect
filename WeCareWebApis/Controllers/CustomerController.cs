using Microsoft.AspNetCore.Mvc;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: api/Customers
        [HttpGet]
        public IActionResult GetAllCustomers()
        {
            try
            {
                List<Customer> customers = _customerService.GetAllCustomers();

                if (customers == null)
                    return NotFound();

                return Ok(customers);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving customers: {ex.Message}");
            }
        }

        // GET: api/Customers/5
        [HttpGet("{id}")]
        public IActionResult GetCustomerById(int id)
        {
            try
            {
                Customer? customer = _customerService.GetCustomerById(id);

                if (customer == null)
                {
                    return NotFound();
                }

                return Ok(customer);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error retrieving customer: {ex.Message}");
            }
        }

        // PUT: api/Customers/5
        [HttpPut("{id}")]
        public IActionResult PutCustomer(int id, [FromBody] UpdateCustomerDTO updateCustomerDto)
        {
            if (updateCustomerDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Customer Information Provided");
            }

            try
            {
                Customer? existingCustomer = _customerService.GetCustomerById(id);

                if (existingCustomer == null)
                {
                    return NotFound();
                }

                // Update only the fields that are provided
                if (!string.IsNullOrEmpty(updateCustomerDto.FirstName))
                    existingCustomer.FirstName = updateCustomerDto.FirstName;

                if (!string.IsNullOrEmpty(updateCustomerDto.LastName))
                    existingCustomer.LastName = updateCustomerDto.LastName;

                if (!string.IsNullOrEmpty(updateCustomerDto.PhoneNumber))
                    existingCustomer.PhoneNumber = updateCustomerDto.PhoneNumber;

                if (!string.IsNullOrEmpty(updateCustomerDto.Address))
                    existingCustomer.Address = updateCustomerDto.Address;

                return Ok(_customerService.EditCustomer(existingCustomer));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating customer: {ex.Message}");
            }
        }

        // POST: api/Customers
        [HttpPost]
        public IActionResult PostCustomer([FromBody] CreateCustomerDTO createCustomerDto)
        {
            if (createCustomerDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect Customer Information Provided");
            }

            try
            {
                // Create new Customer entity from DTO
                var newCustomer = new Customer
                {
                    UserId = createCustomerDto.UserId,
                    FirstName = createCustomerDto.FirstName,
                    LastName = createCustomerDto.LastName,
                    PhoneNumber = createCustomerDto.PhoneNumber,
                    Address = createCustomerDto.Address,
                    CreatedAt = DateTime.UtcNow
                };

                return Ok(_customerService.CreateCustomer(newCustomer));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating customer: {ex.Message}");
            }
        }

        // DELETE: api/Customers/5
        [HttpDelete("{id}")]
        public IActionResult DeleteCustomer(int id)
        {
            try
            {
                Customer? customer = _customerService.GetCustomerById(id);

                if (customer == null)
                {
                    return NotFound();
                }

                _customerService.DeleteCustomerById(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error deleting customer: {ex.Message}");
            }
        }
    }
}