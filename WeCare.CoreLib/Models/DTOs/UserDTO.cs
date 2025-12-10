using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models.DTOs
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public int? CustomerId { get; set; }
        public int? SponsorId { get; set; }
        public int? DonorId { get; set; }
        public int? WorkerId { get; set; }
        public int? AdminId { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public UserRole Role { get; set; }
        public bool IsVerified { get; set; }
    }

    public class CreateUserDTO
    {
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }

    public class UpdateUserDTO
    {
        public string? Email { get; set; }
        public UserRole? Role { get; set; }
        public bool? IsVerified { get; set; }
    }
}