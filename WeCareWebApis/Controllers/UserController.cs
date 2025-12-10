using Microsoft.AspNetCore.Mvc;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/Users
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            try
            {
                List<User> users = _userService.GetAllUsers();

                if (users == null)
                    return NotFound();

                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            try
            {
                User? user = _userService.GetUserById(id);

                if (user == null)
                {
                    return NotFound();
                }

                return Ok(user);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // PUT: api/Users/5
        [HttpPut("{id}")]
        public IActionResult PutUser(int id, [FromBody] UpdateUserDTO updateUserDto)
        {
            if (updateUserDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect User Information Provided");
            }

            try
            {
                User? existingUser = _userService.GetUserById(id);

                if (existingUser == null)
                {
                    return NotFound();
                }

                // Update only the fields that are provided
                if (!string.IsNullOrEmpty(updateUserDto.Email))
                    existingUser.Email = updateUserDto.Email;

                if (updateUserDto.Role.HasValue)
                    existingUser.Role = updateUserDto.Role.Value;

                if (updateUserDto.IsVerified.HasValue)
                    existingUser.IsVerified = updateUserDto.IsVerified.Value;

                existingUser.UpdatedAt = DateTime.UtcNow;

                return Ok(_userService.EditUser(existingUser));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating user: {ex.Message}");
            }
        }

        // POST: api/Users
        [HttpPost]
        public IActionResult PostUser([FromBody] CreateUserDTO createUserDto)
        {
            if (createUserDto == null || !ModelState.IsValid)
            {
                return BadRequest("Incorrect User Information Provided");
            }

            try
            {
                // Create new User entity from DTO
                var newUser = new User
                {
                    Email = createUserDto.Email,
                    Role = createUserDto.Role,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsVerified = false // Default value
                };

                return Ok(_userService.CreateUser(newUser));
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating user: {ex.Message}");
            }
        }

        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                User? user = _userService.GetUserById(id);

                if (user == null)
                {
                    return NotFound();
                }
                else
                {
                    _userService.DeleteUserById(id);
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