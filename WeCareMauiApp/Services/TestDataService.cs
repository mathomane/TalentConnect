using WeCare.CoreLib.Models;

namespace WeCareMauiApp.Services
{
    public class TestDataService
    {
  public List<Review> GetTestReviews(int userId, bool isCustomer)
   {
var reviews = new List<Review>();
   
     if (isCustomer)
     {
     // Reviews written BY this customer about workers
   reviews.Add(new Review
 {
            ReviewId = 1,
       CustomerId = userId,
          Rating = 5,
   CreatedAt = DateTime.Now.AddDays(-10),
     BookingId = 101,
        Comments = new List<Comment>
    {
         new Comment 
    { 
         CommentId = 1, 
      ReviewId = 1, 
       CommentText = "Excellent service! Very professional and thorough cleaning.", 
 CreatedAt = DateTime.Now.AddDays(-10) 
       }
   }
    });
       
reviews.Add(new Review
    {
     ReviewId = 2,
    CustomerId = userId,
         Rating = 4,
          CreatedAt = DateTime.Now.AddDays(-25),
    BookingId = 102,
    Comments = new List<Comment>
        {
    new Comment 
      { 
      CommentId = 2, 
 ReviewId = 2, 
       CommentText = "Good service, arrived on time. Could improve communication.", 
   CreatedAt = DateTime.Now.AddDays(-25) 
      }
  }
       });
   }
       else
       {
        // Reviews received BY this worker from customers
     reviews.Add(new Review
       {
    ReviewId = 3,
        WorkerId = userId,
     Rating = 5,
  CreatedAt = DateTime.Now.AddDays(-5),
        BookingId = 201,
      Comments = new List<Comment>
     {
   new Comment 
          { 
 CommentId = 3, 
    ReviewId = 3, 
      CommentText = "Amazing worker! Very caring and professional. Highly recommend!", 
      CreatedAt = DateTime.Now.AddDays(-5) 
     }
           }
     });

     reviews.Add(new Review
      {
ReviewId = 4,
     WorkerId = userId,
          Rating = 4,
  CreatedAt = DateTime.Now.AddDays(-15),
         BookingId = 202,
  Comments = new List<Comment>
         {
      new Comment 
       { 
       CommentId = 4, 
       ReviewId = 4, 
       CommentText = "Great with children, very patient and understanding.", 
       CreatedAt = DateTime.Now.AddDays(-15) 
       }
     }
      });
   
    reviews.Add(new Review
      {
    ReviewId = 5,
       WorkerId = userId,
       Rating = 5,
       CreatedAt = DateTime.Now.AddDays(-30),
       BookingId = 203,
     Comments = new List<Comment>
 {
       new Comment 
       { 
        CommentId = 5, 
        ReviewId = 5, 
    CommentText = "Excellent garden work! Transformed our outdoor space beautifully.", 
  CreatedAt = DateTime.Now.AddDays(-30) 
    }
        }
    });
      }
       
          return reviews;
        }

public List<Booking> GetTestBookings(int userId, bool isCustomer)
  {
 var bookings = new List<Booking>();
  
      if (isCustomer)
       {
        // Bookings made BY this customer
    bookings.Add(new Booking
 {
        BookingId = 101,
    CustomerId = userId,
         Service = "House Cleaning",
          Status = "Completed",
        StartTime = DateTime.Now.AddDays(-10),
          EndTime = DateTime.Now.AddDays(-10).AddHours(3),
            SpecialRequirements = "Please focus on kitchen and bathroom areas",
   CreatedAt = DateTime.Now.AddDays(-12)
    });
      
    bookings.Add(new Booking
             {
BookingId = 102,
         CustomerId = userId,
       Service = "Elderly Care",
  Status = "Completed",
StartTime = DateTime.Now.AddDays(-25),
    EndTime = DateTime.Now.AddDays(-25).AddHours(4),
  SpecialRequirements = "Medication reminders needed",
 CreatedAt = DateTime.Now.AddDays(-27)
  });
   
      bookings.Add(new Booking
        {
         BookingId = 103,
         CustomerId = userId,
 Service = "Pet Care",
   Status = "Pending",
     StartTime = DateTime.Now.AddDays(2),
           EndTime = DateTime.Now.AddDays(2).AddHours(2),
        SpecialRequirements = "Two small dogs, very friendly",
   CreatedAt = DateTime.Now.AddDays(-1)
       });
    }
      else
 {
       // Services provided BY this worker
 bookings.Add(new Booking
{
   BookingId = 201,
       WorkerId = userId,
      Service = "Deep Cleaning",
        Status = "Completed",
  StartTime = DateTime.Now.AddDays(-5),
  EndTime = DateTime.Now.AddDays(-5).AddHours(4),
        SpecialRequirements = "Post-renovation cleanup required",
          CreatedAt = DateTime.Now.AddDays(-7)
 });
   
bookings.Add(new Booking
      {
   BookingId = 202,
      WorkerId = userId,
      Service = "Childcare",
          Status = "Completed",
          StartTime = DateTime.Now.AddDays(-15),
         EndTime = DateTime.Now.AddDays(-15).AddHours(6),
     SpecialRequirements = "Two children, ages 5 and 8",
       CreatedAt = DateTime.Now.AddDays(-17)
        });
     
        bookings.Add(new Booking
    {
      BookingId = 203,
 WorkerId = userId,
    Service = "Garden Maintenance",
   Status = "Completed",
      StartTime = DateTime.Now.AddDays(-30),
   EndTime = DateTime.Now.AddDays(-30).AddHours(5),
     SpecialRequirements = "Pruning and weeding needed",
     CreatedAt = DateTime.Now.AddDays(-32)
 });
           
    bookings.Add(new Booking
     {
    BookingId = 204,
           WorkerId = userId,
        Service = "House Cleaning",
  Status = "Confirmed",
           StartTime = DateTime.Now.AddDays(3),
       EndTime = DateTime.Now.AddDays(3).AddHours(3),
    SpecialRequirements = "Regular weekly cleaning",
   CreatedAt = DateTime.Now.AddDays(-2)
   });
  }
      
   return bookings;
        }
    }
}