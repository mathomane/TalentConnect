using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeCare.CoreLib.Models.DTOs
{
    /// <summary>
    /// Collection of all DTO classes for the WeCare application.
    /// 
    /// This file serves as a reference for all available DTOs:
    /// 
    /// Core Entity DTOs:
    /// - UserDTO, CreateUserDTO, UpdateUserDTO
    /// - CustomerDTO, CreateCustomerDTO, UpdateCustomerDTO  
    /// - WorkerDTO, CreateWorkerDTO, UpdateWorkerDTO
    /// - AdminDTO, CreateAdminDTO, UpdateAdminDTO
    /// - SponsorDTO, CreateSponsorDTO, UpdateSponsorDTO
    /// - DonorDTO, CreateDonorDTO, UpdateDonorDTO
    /// 
    /// Job & Booking DTOs:
    /// - JobDTO, CreateJobDTO, UpdateJobDTO
    /// - BookingDTO, CreateBookingDTO, UpdateBookingDTO
    /// - JobApplicationDTO, CreateJobApplicationDTO, UpdateJobApplicationDTO
    /// 
    /// Review & Rating DTOs:
    /// - ReviewDTO, CreateReviewDTO, UpdateReviewDTO
    /// - RatingDTO, CreateRatingDTO, UpdateRatingDTO
    /// - CommentDTO, CreateCommentDTO, UpdateCommentDTO
    /// 
    /// Each entity has three variations:
    /// 1. Main DTO - For read operations and API responses
    /// 2. Create DTO - For creating new entities (excludes auto-generated fields)
    /// 3. Update DTO - For updating existing entities (all fields optional)
    /// </summary>
    public static class DTOReference
    {
        // This class is intentionally empty and serves as documentation only
    }
}