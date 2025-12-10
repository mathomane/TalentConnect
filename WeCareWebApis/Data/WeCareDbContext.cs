using Microsoft.EntityFrameworkCore;

using WeCare.CoreLib.Models;


namespace WeCareWebApis.Data;

public class WeCareDbContext : DbContext
{
    public WeCareDbContext(DbContextOptions<WeCareDbContext> options) : base(options)
    {
    }

    // DbSets - Only include models that exist
    public DbSet<User> Users { get; set; }
    public DbSet<Worker> Workers { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Job> Jobs { get; set; }
    public DbSet<JobApplication> JobApplications { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Location> Locations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ==================== USER RELATIONSHIPS (1:1 with role-specific tables) ====================

        // User -> Worker (1:1)
        modelBuilder.Entity<User>()
            .HasOne(u => u.Worker)
            .WithOne(w => w.User)
            .HasForeignKey<Worker>(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // User -> Customer (1:1)
        modelBuilder.Entity<User>()
            .HasOne(u => u.Customer)
            .WithOne(c => c.User)
            .HasForeignKey<Customer>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // User -> Location (1:1)
        modelBuilder.Entity<User>()
            .HasOne(u => u.Location)
            .WithOne(l => l.User)
            .HasForeignKey<Location>(l => l.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // ==================== LOCATION CONFIGURATION ====================

        // Configure Location decimal precision for coordinates (matching SQL script)
        modelBuilder.Entity<Location>()
            .Property(l => l.Latitude)
            .HasColumnType("DECIMAL(10, 8)");

        modelBuilder.Entity<Location>()
            .Property(l => l.Longitude)
            .HasColumnType("DECIMAL(11, 8)");


        // Add unique index for user locations (since it's 1:1)
        modelBuilder.Entity<Location>()
            .HasIndex(l => l.UserId)
            .IsUnique();

        // ==================== JOB RELATIONSHIPS ====================

        // Customer -> Jobs (1:M)
        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Jobs)
            .WithOne(j => j.Customer)
            .HasForeignKey(j => j.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Job -> JobApplications (1:M)
        modelBuilder.Entity<Job>()
            .HasMany(j => j.JobApplications)
            .WithOne(ja => ja.Job)
            .HasForeignKey(ja => ja.JobId)
            .OnDelete(DeleteBehavior.Restrict);

        // Job -> Booking (1:1)
        modelBuilder.Entity<Job>()
            .HasOne(j => j.Booking)
            .WithOne(b => b.Job)
            .HasForeignKey<Booking>(b => b.JobId)
            .OnDelete(DeleteBehavior.Restrict);

        // ==================== JOB APPLICATION RELATIONSHIPS ====================

        // Worker -> JobApplications (1:M)
        modelBuilder.Entity<Worker>()
            .HasMany(w => w.JobApplications)
            .WithOne(ja => ja.Worker)
            .HasForeignKey(ja => ja.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        // ==================== BOOKING RELATIONSHIPS ====================

        // Customer -> Bookings (1:M) - Changed to NoAction to break cascade path
        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Bookings)
            .WithOne(b => b.Customer)
            .HasForeignKey(b => b.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);

        // Worker -> Bookings (1:M) - Already NoAction
        modelBuilder.Entity<Worker>()
            .HasMany(w => w.Bookings)
            .WithOne(b => b.Worker)
            .HasForeignKey(b => b.WorkerId)
            .OnDelete(DeleteBehavior.NoAction);

        // Booking -> Review (1:1)
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Review)
            .WithOne(r => r.Booking)
            .HasForeignKey<Review>(r => r.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        // ==================== REVIEW RELATIONSHIPS ====================

        // Customer -> Reviews (1:M) - Changed to NoAction to break cascade path
        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Reviews)
            .WithOne(r => r.Customer)
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);

        // Worker -> Reviews (1:M) - Changed to NoAction to break cascade path
        modelBuilder.Entity<Worker>()
            .HasMany(w => w.Reviews)
            .WithOne(r => r.Worker)
            .HasForeignKey(r => r.WorkerId)
            .OnDelete(DeleteBehavior.NoAction);

        // Review -> Comments (1:M)
        modelBuilder.Entity<Review>()
            .HasMany(r => r.Comments)
            .WithOne(c => c.Review)
            .HasForeignKey(c => c.ReviewId)
            .OnDelete(DeleteBehavior.Cascade);

        // ==================== DECIMAL PRECISION ====================

        // Set decimal precision for monetary fields
        modelBuilder.Entity<Job>()
            .Property(j => j.ProposedAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<JobApplication>()
            .Property(ja => ja.ProposedRate)
            .HasPrecision(18, 2);

        // ==================== IMAGE PROPERTIES CONFIGURATION ====================

        // Configure Worker image properties
        modelBuilder.Entity<Worker>()
            .Property(w => w.ImageData)
            .HasColumnType("varbinary(max)");

        modelBuilder.Entity<Worker>()
            .Property(w => w.ImageFileName)
            .HasMaxLength(255);

        modelBuilder.Entity<Worker>()
            .Property(w => w.ImageContentType)
            .HasMaxLength(100);

        // Configure Customer image properties
        modelBuilder.Entity<Customer>()
            .Property(c => c.ImageData)
            .HasColumnType("varbinary(max)");

        modelBuilder.Entity<Customer>()
            .Property(c => c.ImageFileName)
            .HasMaxLength(255);

        modelBuilder.Entity<Customer>()
            .Property(c => c.ImageContentType)
            .HasMaxLength(100);

        // ==================== INDEXES ====================

        // User email unique index
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Job status index for filtering
        modelBuilder.Entity<Job>()
            .HasIndex(j => j.Status);

        // Booking status index
        modelBuilder.Entity<Booking>()
            .HasIndex(b => b.Status);

        // JobApplication composite index
        modelBuilder.Entity<JobApplication>()
            .HasIndex(ja => new { ja.JobId, ja.WorkerId });

        base.OnModelCreating(modelBuilder);
    }

    // Helper method for geocoding addresses
    private async Task<(decimal Latitude, decimal Longitude)?> GeocodeAddress(string address)
    {
        try
        {
            // This is a placeholder for geocoding service integration
            // In a real implementation, you would use a geocoding service like:
            // - Google Geocoding API
            // - Bing Maps API
            // - Azure Maps API
            // - or the MAUI geocoding service for offline processing

            // For now, return null to indicate geocoding is not available
            // The SeedData method will use hardcoded coordinates for South African cities
            return null;
        }
        catch
        {
            return null;
        }
    }

    private byte[] LoadImageData(string fileName)
    {
        try
        {
            var imagesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", fileName);

            if (File.Exists(imagesPath))
            {
                return File.ReadAllBytes(imagesPath);
            }
            else
            {
                var projectPath = Path.Combine(Directory.GetCurrentDirectory(), "Images", fileName);
                if (File.Exists(projectPath))
                {
                    return File.ReadAllBytes(projectPath);
                }

                System.Diagnostics.Debug.WriteLine($"Image file {fileName} not found, creating placeholder");
                return CreatePlaceholderImage(fileName);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading image {fileName}: {ex.Message}");
            return CreatePlaceholderImage(fileName);
        }
    }

    private byte[] CreatePlaceholderImage(string fileName)
    {
        // Create a simple 1x1 pixel transparent PNG as placeholder
        byte[] placeholderPng = {
                0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D,
                0x49, 0x48, 0x44, 0x52, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
                0x08, 0x02, 0x00, 0x00, 0x00, 0x90, 0x77, 0x53, 0xDE, 0x00, 0x00, 0x00,
                0x0C, 0x49, 0x44, 0x41, 0x54, 0x08, 0xD7, 0x63, 0xF8, 0x0F, 0x00, 0x00,
                0x01, 0x00, 0x01, 0x9A, 0x25, 0xDB, 0x56, 0x00, 0x00, 0x00, 0x00, 0x49,
                0x45, 0x4E, 0x44, 0xAE, 0x42, 0x60, 0x82
            };
        return placeholderPng;
    }

    public void SeedData()
    {
        // Check if database already has data
        if (Users.Any())
        {
            return; // Database has been seeded
        }

        // ==================== ENSURE GEOGRAPHY COLUMN EXISTS ====================
        try
        {
            // Execute the geography column creation script matching your SQL
            Database.ExecuteSqlRaw(@"
                    -- Add Location geography column if it doesn't exist (matching your SQL script)
                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Locations]') AND name = 'Location')
                    BEGIN
                        ALTER TABLE Locations 
                        ADD Location AS geography::Point(Latitude, Longitude, 4326) PERSISTED;
                    END

                    -- Create spatial index if it doesn't exist
                    IF NOT EXISTS (SELECT name FROM sys.indexes WHERE name = 'SIndx_Locations_Location')
                    BEGIN
                        CREATE SPATIAL INDEX SIndx_Locations_Location 
                        ON Locations(Location)
                        USING GEOGRAPHY_GRID
                        WITH (
                            GRIDS = (
                                LEVEL_1 = MEDIUM,
                                LEVEL_2 = MEDIUM,
                                LEVEL_3 = MEDIUM,
                                LEVEL_4 = MEDIUM
                            ),
                            CELLS_PER_OBJECT = 16
                        );
                    END
                    ");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Geography column and index setup: {ex.Message}");
        }

        // ==================== SEED USERS - Cape Town Localized ====================
        var users = new List<User>
            {
                // Workers (10) - Cape Town focused with South African names
                new User { Email = "thabo.maseko@wecare.co.za", Role = UserRole.Worker, IsVerified = true, address = "15 Kloof Street, Gardens, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "naledi.molefe@wecare.co.za", Role = UserRole.Worker, IsVerified = true, address = "42 Long Street, City Bowl, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "sipho.ngcobo@wecare.co.za", Role = UserRole.Worker, IsVerified = true, address = "78 Main Road, Observatory, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "nomsa.dlamini@wecare.co.za", Role = UserRole.Worker, IsVerified = true, address = "123 Voortrekker Road, Goodwood, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "mandla.mthembu@wecare.co.za", Role = UserRole.Worker, IsVerified = true, address = "56 Durban Road, Bellville, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "zanele.khumalo@wecare.co.za", Role = UserRole.Worker, IsVerified = true, address = "89 Main Road, Wynberg, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "dumisani.sithole@wecare.co.za", Role = UserRole.Worker, IsVerified = true, address = "34 Station Road, Rondebosch, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "precious.nkomo@wecare.co.za", Role = UserRole.Worker, IsVerified = true, address = "67 Imam Abdullah Abdurahman Street, District Six, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "blessing.mahlangu@wecare.co.za", Role = UserRole.Worker, IsVerified = false, address = "90 Vasco Boulevard, Parow, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "lerato.mokoena@wecare.co.za", Role = UserRole.Worker, IsVerified = true, address = "112 Victoria Road, Woodstock, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                
                // Customers (4) - Cape Town affluent areas
                new User { Email = "james.peterson@gmail.com", Role = UserRole.Customer, IsVerified = true, address = "25 Camps Bay Drive, Camps Bay, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "sarah.williams@outlook.com", Role = UserRole.Customer, IsVerified = true, address = "18 Constantia Main Road, Constantia, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "david.vandermerwe@webafrica.co.za", Role = UserRole.Customer, IsVerified = true, address = "7 Victoria Road, Clifton, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new User { Email = "fatima.patel@gmail.com", Role = UserRole.Customer, IsVerified = true, address = "45 Newlands Avenue, Newlands, Cape Town", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };
        Users.AddRange(users);
        SaveChanges();

        // ==================== SEED LOCATIONS WITH CAPE TOWN COORDINATES ====================
        var locations = new List<Location>
            {
                // Worker locations - Various Cape Town suburbs
                new Location { UserId = users[0].UserId, LocationName = "Gardens", Address = "15 Kloof Street, Gardens, Cape Town", Latitude = -33.9284m, Longitude = 18.4105m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[1].UserId, LocationName = "City Bowl", Address = "42 Long Street, City Bowl, Cape Town", Latitude = -33.9249m, Longitude = 18.4241m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[2].UserId, LocationName = "Observatory", Address = "78 Main Road, Observatory, Cape Town", Latitude = -33.9363m, Longitude = 18.4739m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[3].UserId, LocationName = "Goodwood", Address = "123 Voortrekker Road, Goodwood, Cape Town", Latitude = -33.8978m, Longitude = 18.5387m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[4].UserId, LocationName = "Bellville", Address = "56 Durban Road, Bellville, Cape Town", Latitude = -33.8936m, Longitude = 18.6290m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[5].UserId, LocationName = "Wynberg", Address = "89 Main Road, Wynberg, Cape Town", Latitude = -34.0079m, Longitude = 18.4719m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[6].UserId, LocationName = "Rondebosch", Address = "34 Station Road, Rondebosch, Cape Town", Latitude = -33.9574m, Longitude = 18.4756m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[7].UserId, LocationName = "District Six", Address = "67 Imam Abdullah Abdurahman Street, District Six, Cape Town", Latitude = -33.9354m, Longitude = 18.4365m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[8].UserId, LocationName = "Parow", Address = "90 Vasco Boulevard, Parow, Cape Town", Latitude = -33.8914m, Longitude = 18.6137m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[9].UserId, LocationName = "Woodstock", Address = "112 Victoria Road, Woodstock, Cape Town", Latitude = -33.9320m, Longitude = 18.4582m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                
                // Customer locations - Affluent Cape Town areas
                new Location { UserId = users[10].UserId, LocationName = "Camps Bay", Address = "25 Camps Bay Drive, Camps Bay, Cape Town", Latitude = -33.9511m, Longitude = 18.3790m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[11].UserId, LocationName = "Constantia", Address = "18 Constantia Main Road, Constantia, Cape Town", Latitude = -34.0149m, Longitude = 18.4239m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[12].UserId, LocationName = "Clifton", Address = "7 Victoria Road, Clifton, Cape Town", Latitude = -33.9428m, Longitude = 18.3732m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Location { UserId = users[13].UserId, LocationName = "Newlands", Address = "45 Newlands Avenue, Newlands, Cape Town", Latitude = -33.9737m, Longitude = 18.4513m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };
        Locations.AddRange(locations);
        SaveChanges();

        // ==================== SEED ROLE-SPECIFIC DATA WITH IMAGES ====================

        // Workers - Cape Town localized
        var workers = new List<Worker>
    {
     new Worker {
            UserId = users[0].UserId,
        FirstName = "Thabo",
                LastName = "Maseko",
                PhoneNumber = "+27 81 234 5678",
      Bio = "Expert plumber with 12 years experience in Cape Town. Specializes in geyser repairs, bathroom renovations, and emergency plumbing. Available 24/7 for urgent repairs.",
           Address = "Gardens, Cape Town",
                Skills = "Plumbing, Geyser Installation, Bathroom Renovations, Emergency Repairs",
 IsVerified = true,
                CreatedAt = DateTime.UtcNow,
        ImageData = LoadImageData("thabo_maseko.png"),
         ImageFileName = "thabo_maseko.png",
                ImageContentType = "image/png",
     Image = "thabo_maseko.png"
   },
        new Worker {
      UserId = users[1].UserId,
                FirstName = "Naledi",
         LastName = "Molefe",
                PhoneNumber = "+27 82 345 6789",
            Bio = "Licensed electrician with City of Cape Town approval. Expert in residential electrical work, solar installations, and smart home systems.",
       Address = "City Bowl, Cape Town",
    Skills = "Electrical Work, Solar Systems, Smart Home Installation, COC Certificates",
      IsVerified = true,
    CreatedAt = DateTime.UtcNow,
                ImageData = LoadImageData("naledi_molefe.png"),
    ImageFileName = "naledi_molefe.png",
         ImageContentType = "image/png",
           Image = "naledi_molefe.png"
    },
     new Worker {
     UserId = users[2].UserId,
       FirstName = "Sipho",
            LastName = "Ngcobo",
        PhoneNumber = "+27 83 456 7890",
         Bio = "Master carpenter specializing in custom furniture, built-in cupboards, and deck building. Uses only the finest materials and delivers exceptional craftsmanship.",
    Address = "Observatory, Cape Town",
     Skills = "Carpentry, Custom Furniture, Built-ins, Deck Building, Wood Restoration",
           IsVerified = true,
         CreatedAt = DateTime.UtcNow,
      ImageData = LoadImageData("sipho_ngcobo.png"),
      ImageFileName = "sipho_ngcobo.png",
        ImageContentType = "image/png",
        Image = "sipho_ngcobo.png"
            },
  new Worker {
   UserId = users[3].UserId,
   FirstName = "Nomsa",
         LastName = "Dlamini",
        PhoneNumber = "+27 84 567 8901",
      Bio = "Professional painter with artistic flair. Specializes in decorative finishes, faux painting, and color consultation for Cape Town homes.",
    Address = "Goodwood, Cape Town",
           Skills = "Decorative Painting, Interior Design, Faux Finishes, Color Consultation",
      IsVerified = true,
    CreatedAt = DateTime.UtcNow,
           ImageData = LoadImageData("nomsa_dlamini.png"),
    ImageFileName = "nomsa_dlamini.png",
          ImageContentType = "image/png",
      Image = "nomsa_dlamini.png"
 },
            new Worker {
                UserId = users[4].UserId,
          FirstName = "Mandla",
     LastName = "Mthembu",
    PhoneNumber = "+27 85 678 9012",
  Bio = "Landscape designer specializing in indigenous Cape Floral Kingdom plants. Creates water-wise gardens perfect for Cape Town's Mediterranean climate.",
                Address = "Bellville, Cape Town",
     Skills = "Indigenous Landscaping, Water-wise Gardens, Irrigation Systems, Garden Design",
        IsVerified = true,
      CreatedAt = DateTime.UtcNow,
        ImageData = LoadImageData("mandla_mthembu.png"),
         ImageFileName = "mandla_mthembu.png",
       ImageContentType = "image/png",
   Image = "mandla_mthembu.png"
            },
            new Worker {
    UserId = users[5].UserId,
      FirstName = "Zanele",
       LastName = "Khumalo",
          PhoneNumber = "+27 86 789 0123",
    Bio = "Professional cleaning specialist using only eco-friendly products. Certified in deep cleaning techniques and specializes in post-renovation cleanup.",
            Address = "Wynberg, Cape Town",
                Skills = "Deep Cleaning, Eco-friendly Cleaning, Post-renovation Cleanup, Window Cleaning",
     IsVerified = true,
    CreatedAt = DateTime.UtcNow,
    ImageData = LoadImageData("zanele_khumalo.png"),
      ImageFileName = "zanele_khumalo.png",
    ImageContentType = "image/png",
                Image = "zanele_khumalo.png"
 },
      new Worker {
     UserId = users[6].UserId,
        FirstName = "Dumisani",
LastName = "Sithole",
    PhoneNumber = "+27 87 890 1234",
    Bio = "HVAC specialist with expertise in Cape Town's climate conditions. Certified installer of heat pumps, air conditioning, and energy-efficient heating systems.",
      Address = "Rondebosch, Cape Town",
   Skills = "HVAC Installation, Heat Pumps, Air Conditioning, Energy Efficient Systems",
   IsVerified = true,
 CreatedAt = DateTime.UtcNow,
       ImageData = LoadImageData("dumisani_sithole.png"),
         ImageFileName = "dumisani_sithole.png",
         ImageContentType = "image/png",
           Image = "dumisani_sithole.png"
            },
            new Worker {
        UserId = users[7].UserId,
   FirstName = "Precious",
    LastName = "Nkomo",
    PhoneNumber = "+27 88 901 2345",
   Bio = "Skilled handywoman with expertise in tiling, minor repairs, and home maintenance. Known for attention to detail and reliable service.",
          Address = "District Six, Cape Town",
     Skills = "Tiling, General Repairs, Home Maintenance, Kitchen & Bathroom Updates",
    IsVerified = true,
             CreatedAt = DateTime.UtcNow,
        ImageData = LoadImageData("precious_nkomo.png"),
                ImageFileName = "precious_nkomo.png",
      ImageContentType = "image/png",
                Image = "precious_nkomo.png"
   },
   new Worker {
     UserId = users[8].UserId,
 FirstName = "Blessing",
          LastName = "Mahlangu",
              PhoneNumber = "+27 89 012 3456",
 Bio = "Roofer with experience in Cape Town's weather conditions. Sometimes unreliable but does good work when he shows up.",
        Address = "Parow, Cape Town",
           Skills = "Roofing, Gutter Installation, Roof Repairs, Waterproofing",
            IsVerified = false,
    CreatedAt = DateTime.UtcNow,
            ImageData = LoadImageData("blessing_mahlangu.png"),
  ImageFileName = "blessing_mahlangu.png",
  ImageContentType = "image/png",
        Image = "blessing_mahlangu.png"
            },
   new Worker {
    UserId = users[9].UserId,
  FirstName = "Lerato",
  LastName = "Mokoena",
           PhoneNumber = "+27 90 123 4567",
     Bio = "Professional organizer and interior decorator. Helps Cape Town families create beautiful, functional living spaces through decluttering and smart storage solutions.",
       Address = "Woodstock, Cape Town",
          Skills = "Home Organization, Interior Decorating, Decluttering, Storage Solutions",
           IsVerified = true,
  CreatedAt = DateTime.UtcNow,
       ImageData = LoadImageData("lerato_mokoena.png"),
            ImageFileName = "lerato_mokoena.png",
      ImageContentType = "image/png",
            Image = "lerato_mokoena.png"
       }
        };
        Workers.AddRange(workers);

        // Customers - Cape Town affluent areas
        var customers = new List<Customer>
     {
  new Customer {
     UserId = users[10].UserId,
     FirstName = "James",
        LastName = "Peterson",
    PhoneNumber = "+27 21 438 1234",
       Address = "Camps Bay, Cape Town",
        CreatedAt = DateTime.UtcNow,
 ImageData = LoadImageData("james_peterson.png"),
         ImageFileName = "james_peterson.png",
    ImageContentType = "image/png",
   Image = "james_peterson.png"
            },
          new Customer {
       UserId = users[11].UserId,
       FirstName = "Sarah",
      LastName = "Williams",
     PhoneNumber = "+27 21 794 5678",
                Address = "Constantia, Cape Town",
           CreatedAt = DateTime.UtcNow,
             ImageData = LoadImageData("sarah_williams.png"),
      ImageFileName = "sarah_williams.png",
   ImageContentType = "image/png",
      Image = "sarah_williams.png"
            },
        new Customer {
 UserId = users[12].UserId,
                FirstName = "David",
        LastName = "Van Der Merwe",
                PhoneNumber = "+27 21 790 9012",
    Address = "Clifton, Cape Town",
       CreatedAt = DateTime.UtcNow,
      ImageData = LoadImageData("david_vandermerwe.png"),
  ImageFileName = "david_vandermerwe.png",
      ImageContentType = "image/png",
          Image = "david_vandermerwe.png"
          },
            new Customer {
   UserId = users[13].UserId,
     FirstName = "Fatima",
     LastName = "Patel",
             PhoneNumber = "+27 21 671 3456",
         Address = "Newlands, Cape Town",
       CreatedAt = DateTime.UtcNow,
            ImageData = LoadImageData("fatima_patel.png"),
     ImageFileName = "fatima_patel.png",
       ImageContentType = "image/png",
        Image = "fatima_patel.png"
       }
        };
        Customers.AddRange(customers);

        SaveChanges();

        // ==================== SEED JOBS - More Cape Town Specific Jobs ====================
        var jobs = new List<Job>
     {
            // Customer 0 (James Peterson - Camps Bay) - 8 jobs
    new Job { CustomerId = customers[0].CustomerId, Title = "Install Pool Heat Pump", Description = "Need energy-efficient heat pump for infinity pool with ocean view. Must work well in Cape Town's coastal conditions.", StartTime = DateTime.UtcNow.AddDays(-35), EndTime = DateTime.UtcNow.AddDays(-35).AddHours(6), Address = "25 Camps Bay Drive, Camps Bay", ServiceType = "HVAC", ProposedAmount = 45000.00m, Status = "Completed", Requirements = "Experience with pool heat pumps and coastal installations", CreatedAt = DateTime.UtcNow.AddDays(-40), UpdatedAt = DateTime.UtcNow.AddDays(-35) },
   new Job { CustomerId = customers[0].CustomerId, Title = "Custom Wine Cellar", Description = "Build temperature-controlled wine cellar in basement. Need expert craftsmanship for valuable wine collection.", StartTime = DateTime.UtcNow.AddDays(-28), EndTime = DateTime.UtcNow.AddDays(-25), Address = "25 Camps Bay Drive, Camps Bay", ServiceType = "Construction", ProposedAmount = 85000.00m, Status = "Completed", Requirements = "Experience with wine cellars and climate control", CreatedAt = DateTime.UtcNow.AddDays(-35), UpdatedAt = DateTime.UtcNow.AddDays(-25) },
    new Job { CustomerId = customers[0].CustomerId, Title = "Automated Garden Irrigation", Description = "Install smart irrigation system for indigenous garden. Need water-wise solution for drought conditions.", StartTime = DateTime.UtcNow.AddDays(-22), EndTime = DateTime.UtcNow.AddDays(-21), Address = "25 Camps Bay Drive, Camps Bay", ServiceType = "Landscaping", ProposedAmount = 25000.00m, Status = "Completed", Requirements = "Experience with smart irrigation and water conservation", CreatedAt = DateTime.UtcNow.AddDays(-30), UpdatedAt = DateTime.UtcNow.AddDays(-21) },
          new Job { CustomerId = customers[0].CustomerId, Title = "Solar Panel Installation", Description = "Install solar panels to reduce Eskom dependency. Need 15kW system with battery backup for load shedding.", StartTime = DateTime.UtcNow.AddDays(-18), EndTime = DateTime.UtcNow.AddDays(-16), Address = "25 Camps Bay Drive, Camps Bay", ServiceType = "Solar", ProposedAmount = 280000.00m, Status = "Completed", Requirements = "Licensed solar installer with battery backup experience", CreatedAt = DateTime.UtcNow.AddDays(-25), UpdatedAt = DateTime.UtcNow.AddDays(-16) },
  new Job { CustomerId = customers[0].CustomerId, Title = "Exterior House Painting", Description = "Repaint entire house exterior. Need weather-resistant paint for coastal exposure and wind.", StartTime = DateTime.UtcNow.AddDays(-12), EndTime = DateTime.UtcNow.AddDays(-8), Address = "25 Camps Bay Drive, Camps Bay", ServiceType = "Painting", ProposedAmount = 65000.00m, Status = "Completed", Requirements = "Experience with coastal conditions and premium paints", CreatedAt = DateTime.UtcNow.AddDays(-20), UpdatedAt = DateTime.UtcNow.AddDays(-8) },
   new Job { CustomerId = customers[0].CustomerId, Title = "Marble Floor Restoration", Description = "Restore and polish imported Italian marble floors. High-end finishes required.", StartTime = DateTime.UtcNow.AddDays(-5), EndTime = DateTime.UtcNow.AddDays(-3), Address = "25 Camps Bay Drive, Camps Bay", ServiceType = "Flooring", ProposedAmount = 35000.00m, Status = "Completed", Requirements = "Specialized marble restoration experience", CreatedAt = DateTime.UtcNow.AddDays(-15), UpdatedAt = DateTime.UtcNow.AddDays(-3) },
new Job { CustomerId = customers[0].CustomerId, Title = "Smart Home Integration", Description = "Integrate all home systems (lighting, security, HVAC) into smart home platform.", StartTime = DateTime.UtcNow.AddDays(3), EndTime = DateTime.UtcNow.AddDays(5), Address = "25 Camps Bay Drive, Camps Bay", ServiceType = "Technology", ProposedAmount = 95000.00m, Status = "Open", Requirements = "Advanced smart home integration experience", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
          new Job { CustomerId = customers[0].CustomerId, Title = "Deck Waterproofing", Description = "Waterproof ocean-facing deck against Cape Town's winter storms and salt spray.", StartTime = DateTime.UtcNow.AddDays(8), EndTime = DateTime.UtcNow.AddDays(10), Address = "25 Camps Bay Drive, Camps Bay", ServiceType = "Waterproofing", ProposedAmount = 45000.00m, Status = "Open", Requirements = "Marine-grade waterproofing experience", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Customer 1 (Sarah Williams - Constantia) - 8 jobs
            new Job { CustomerId = customers[1].CustomerId, Title = "Kitchen Renovation", Description = "Complete kitchen renovation with top-end finishes. Open plan design with wine tasting area.", StartTime = DateTime.UtcNow.AddDays(-32), EndTime = DateTime.UtcNow.AddDays(-20), Address = "18 Constantia Main Road, Constantia", ServiceType = "Renovation", ProposedAmount = 180000.00m, Status = "Completed", Requirements = "High-end kitchen renovation experience", CreatedAt = DateTime.UtcNow.AddDays(-40), UpdatedAt = DateTime.UtcNow.AddDays(-20) },
          new Job { CustomerId = customers[1].CustomerId, Title = "Garden Design & Landscaping", Description = "Redesign entire garden with indigenous plants and entertainment areas. Need Constantia wine estate aesthetic.", StartTime = DateTime.UtcNow.AddDays(-26), EndTime = DateTime.UtcNow.AddDays(-22), Address = "18 Constantia Main Road, Constantia", ServiceType = "Landscaping", ProposedAmount = 120000.00m, Status = "Completed", Requirements = "Landscape design with indigenous plants", CreatedAt = DateTime.UtcNow.AddDays(-35), UpdatedAt = DateTime.UtcNow.AddDays(-22) },
            new Job { CustomerId = customers[1].CustomerId, Title = "Bathroom Upgrade", Description = "Modernize master bathroom with luxury finishes. Rain shower and freestanding bath.", StartTime = DateTime.UtcNow.AddDays(-20), EndTime = DateTime.UtcNow.AddDays(-17), Address = "18 Constantia Main Road, Constantia", ServiceType = "Renovation", ProposedAmount = 85000.00m, Status = "Completed", Requirements = "Luxury bathroom renovation experience", CreatedAt = DateTime.UtcNow.AddDays(-28), UpdatedAt = DateTime.UtcNow.AddDays(-17) },
            new Job { CustomerId = customers[1].CustomerId, Title = "Security System Upgrade", Description = "Upgrade to latest security system with facial recognition and app control.", StartTime = DateTime.UtcNow.AddDays(-14), EndTime = DateTime.UtcNow.AddDays(-12), Address = "18 Constantia Main Road, Constantia", ServiceType = "Security", ProposedAmount = 75000.00m, Status = "Completed", Requirements = "Advanced security system installation", CreatedAt = DateTime.UtcNow.AddDays(-20), UpdatedAt = DateTime.UtcNow.AddDays(-12) },
         new Job { CustomerId = customers[1].CustomerId, Title = "Roof Maintenance", Description = "Annual roof inspection and maintenance. Some tiles need replacement after recent storms.", StartTime = DateTime.UtcNow.AddDays(-8), EndTime = DateTime.UtcNow.AddDays(-7), Address = "18 Constantia Main Road, Constantia", ServiceType = "Roofing", ProposedAmount = 12000.00m, Status = "Completed", Requirements = "Tile roof maintenance experience", CreatedAt = DateTime.UtcNow.AddDays(-15), UpdatedAt = DateTime.UtcNow.AddDays(-7) },
            new Job { CustomerId = customers[1].CustomerId, Title = "Home Office Setup", Description = "Convert spare room into professional home office with built-in furniture.", StartTime = DateTime.UtcNow.AddDays(-2), EndTime = DateTime.UtcNow.AddDays(1), Address = "18 Constantia Main Road, Constantia", ServiceType = "Carpentry", ProposedAmount = 55000.00m, Status = "In Progress", Requirements = "Custom furniture and office design", CreatedAt = DateTime.UtcNow.AddDays(-10), UpdatedAt = DateTime.UtcNow.AddDays(-2) },
     new Job { CustomerId = customers[1].CustomerId, Title = "Driveway Paving", Description = "Replace gravel driveway with elegant paved surface. Need sophisticated entrance design.", StartTime = DateTime.UtcNow.AddDays(5), EndTime = DateTime.UtcNow.AddDays(8), Address = "18 Constantia Main Road, Constantia", ServiceType = "Paving", ProposedAmount = 65000.00m, Status = "Open", Requirements = "High-end paving and design experience", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Job { CustomerId = customers[1].CustomerId, Title = "Pool Cleaning Service", Description = "Weekly pool cleaning and maintenance service. Premium service for infinity pool.", StartTime = DateTime.UtcNow.AddDays(7), EndTime = DateTime.UtcNow.AddDays(7).AddHours(2), Address = "18 Constantia Main Road, Constantia", ServiceType = "Pool Maintenance", ProposedAmount = 800.00m, Status = "Open", Requirements = "Professional pool cleaning service", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

    // Customer 2 (David Van Der Merwe - Clifton) - 8 jobs
            new Job { CustomerId = customers[2].CustomerId, Title = "Geyser Replacement", Description = "Replace old electric geyser with solar geyser system. Need reliable hot water for large family.", StartTime = DateTime.UtcNow.AddDays(-30), EndTime = DateTime.UtcNow.AddDays(-29), Address = "7 Victoria Road, Clifton", ServiceType = "Plumbing", ProposedAmount = 18000.00m, Status = "Completed", Requirements = "Solar geyser installation experience", CreatedAt = DateTime.UtcNow.AddDays(-35), UpdatedAt = DateTime.UtcNow.AddDays(-29) },
            new Job { CustomerId = customers[2].CustomerId, Title = "Interior Painting", Description = "Paint all interior walls. Modern color scheme to brighten up the space.", StartTime = DateTime.UtcNow.AddDays(-24), EndTime = DateTime.UtcNow.AddDays(-21), Address = "7 Victoria Road, Clifton", ServiceType = "Painting", ProposedAmount = 25000.00m, Status = "Completed", Requirements = "Interior painting and color consultation", CreatedAt = DateTime.UtcNow.AddDays(-30), UpdatedAt = DateTime.UtcNow.AddDays(-21) },
      new Job { CustomerId = customers[2].CustomerId, Title = "Electrical Rewiring", Description = "Partial rewiring of old sections of house. Some circuits are unreliable.", StartTime = DateTime.UtcNow.AddDays(-18), EndTime = DateTime.UtcNow.AddDays(-15), Address = "7 Victoria Road, Clifton", ServiceType = "Electrical", ProposedAmount = 35000.00m, Status = "Completed", Requirements = "Residential rewiring and COC certificates", CreatedAt = DateTime.UtcNow.AddDays(-25), UpdatedAt = DateTime.UtcNow.AddDays(-15) },
      new Job { CustomerId = customers[2].CustomerId, Title = "Tiling Repair", Description = "Replace broken bathroom tiles and regrout. Some tiles came loose and need urgent repair.", StartTime = DateTime.UtcNow.AddDays(-12), EndTime = DateTime.UtcNow.AddDays(-11), Address = "7 Victoria Road, Clifton", ServiceType = "Tiling", ProposedAmount = 8500.00m, Status = "Completed", Requirements = "Bathroom tile repair and grouting", CreatedAt = DateTime.UtcNow.AddDays(-18), UpdatedAt = DateTime.UtcNow.AddDays(-11) },
            new Job { CustomerId = customers[2].CustomerId, Title = "Garden Cleanup", Description = "Seasonal garden cleanup and pruning. Remove dead plants and prepare for spring.", StartTime = DateTime.UtcNow.AddDays(-6), EndTime = DateTime.UtcNow.AddDays(-5), Address = "7 Victoria Road, Clifton", ServiceType = "Gardening", ProposedAmount = 3500.00m, Status = "Completed", Requirements = "Garden maintenance and plant care", CreatedAt = DateTime.UtcNow.AddDays(-12), UpdatedAt = DateTime.UtcNow.AddDays(-5) },
            new Job { CustomerId = customers[2].CustomerId, Title = "Air Conditioning Service", Description = "Service and clean air conditioning units before summer. Two units need attention.", StartTime = DateTime.UtcNow.AddDays(-1), EndTime = DateTime.UtcNow, Address = "7 Victoria Road, Clifton", ServiceType = "HVAC", ProposedAmount = 2800.00m, Status = "Completed", Requirements = "Air conditioning maintenance experience", CreatedAt = DateTime.UtcNow.AddDays(-8), UpdatedAt = DateTime.UtcNow },
            new Job { CustomerId = customers[2].CustomerId, Title = "Deck Repair", Description = "Repair wooden deck damaged by recent storms. Some boards need replacement.", StartTime = DateTime.UtcNow.AddDays(4), EndTime = DateTime.UtcNow.AddDays(5), Address = "7 Victoria Road, Clifton", ServiceType = "Carpentry", ProposedAmount = 12000.00m, Status = "Open", Requirements = "Deck repair and wood treatment", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
       new Job { CustomerId = customers[2].CustomerId, Title = "Window Cleaning", Description = "Clean all windows inside and outside. Monthly service for ocean-facing property.", StartTime = DateTime.UtcNow.AddDays(6), EndTime = DateTime.UtcNow.AddDays(6).AddHours(4), Address = "7 Victoria Road, Clifton", ServiceType = "Cleaning", ProposedAmount = 1800.00m, Status = "Open", Requirements = "Professional window cleaning service", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

 // Customer 3 (Fatima Patel - Newlands) - 8 jobs
         new Job { CustomerId = customers[3].CustomerId, Title = "Home Deep Clean", Description = "Complete deep cleaning of entire house. Spring cleaning with focus on allergen removal.", StartTime = DateTime.UtcNow.AddDays(-28), EndTime = DateTime.UtcNow.AddDays(-27), Address = "45 Newlands Avenue, Newlands", ServiceType = "Cleaning", ProposedAmount = 4500.00m, Status = "Completed", Requirements = "Professional deep cleaning service", CreatedAt = DateTime.UtcNow.AddDays(-32), UpdatedAt = DateTime.UtcNow.AddDays(-27) },
            new Job { CustomerId = customers[3].CustomerId, Title = "Wardrobe Organization", Description = "Organize and declutter wardrobes in all bedrooms. Need storage solutions for family.", StartTime = DateTime.UtcNow.AddDays(-22), EndTime = DateTime.UtcNow.AddDays(-21), Address = "45 Newlands Avenue, Newlands", ServiceType = "Organization", ProposedAmount = 6500.00m, Status = "Completed", Requirements = "Home organization and storage design", CreatedAt = DateTime.UtcNow.AddDays(-28), UpdatedAt = DateTime.UtcNow.AddDays(-21) },
   new Job { CustomerId = customers[3].CustomerId, Title = "Kitchen Cabinet Repair", Description = "Fix loose cabinet doors and drawers. Some hinges need replacement.", StartTime = DateTime.UtcNow.AddDays(-16), EndTime = DateTime.UtcNow.AddDays(-15), Address = "45 Newlands Avenue, Newlands", ServiceType = "Carpentry", ProposedAmount = 3200.00m, Status = "Completed", Requirements = "Kitchen cabinet repair experience", CreatedAt = DateTime.UtcNow.AddDays(-20), UpdatedAt = DateTime.UtcNow.AddDays(-15) },
   new Job { CustomerId = customers[3].CustomerId, Title = "Plumbing Repairs", Description = "Fix dripping taps and running toilet. Multiple small plumbing issues around the house.", StartTime = DateTime.UtcNow.AddDays(-10), EndTime = DateTime.UtcNow.AddDays(-9), Address = "45 Newlands Avenue, Newlands", ServiceType = "Plumbing", ProposedAmount = 2800.00m, Status = "Completed", Requirements = "General plumbing repair experience", CreatedAt = DateTime.UtcNow.AddDays(-15), UpdatedAt = DateTime.UtcNow.AddDays(-9) },
         new Job { CustomerId = customers[3].CustomerId, Title = "Light Fixture Installation", Description = "Install new LED light fixtures in living areas. Replace old fluorescent lights.", StartTime = DateTime.UtcNow.AddDays(-4), EndTime = DateTime.UtcNow.AddDays(-3), Address = "45 Newlands Avenue, Newlands", ServiceType = "Electrical", ProposedAmount = 5500.00m, Status = "Completed", Requirements = "Light fixture installation and COC", CreatedAt = DateTime.UtcNow.AddDays(-10), UpdatedAt = DateTime.UtcNow.AddDays(-3) },
            new Job { CustomerId = customers[3].CustomerId, Title = "Garden Maintenance", Description = "Monthly garden maintenance. Trim hedges, mow lawn, and general upkeep.", StartTime = DateTime.UtcNow.AddDays(1), EndTime = DateTime.UtcNow.AddDays(1).AddHours(4), Address = "45 Newlands Avenue, Newlands", ServiceType = "Gardening", ProposedAmount = 1500.00m, Status = "Open", Requirements = "General garden maintenance", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
     new Job { CustomerId = customers[3].CustomerId, Title = "Gutter Cleaning", Description = "Clean gutters and downpipes before winter rains. Remove leaves and debris.", StartTime = DateTime.UtcNow.AddDays(7), EndTime = DateTime.UtcNow.AddDays(7).AddHours(3), Address = "45 Newlands Avenue, Newlands", ServiceType = "Maintenance", ProposedAmount = 2200.00m, Status = "Open", Requirements = "Gutter cleaning and maintenance", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Job { CustomerId = customers[3].CustomerId, Title = "Exterior Touch-up Paint", Description = "Touch up exterior paint on areas damaged by weather. Small areas around windows and doors.", StartTime = DateTime.UtcNow.AddDays(10), EndTime = DateTime.UtcNow.AddDays(11), Address = "45 Newlands Avenue, Newlands", ServiceType = "Painting", ProposedAmount = 4500.00m, Status = "Open", Requirements = "Exterior painting and color matching", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };
        Jobs.AddRange(jobs);
        SaveChanges();

        // ==================== SEED JOB APPLICATIONS ====================
        var jobApplications = new List<JobApplication>
        {
            // Applications for completed jobs
 new JobApplication { JobId = jobs[0].JobId, WorkerId = workers[6].WorkerId, ProposalMessage = "I specialize in pool heat pump installations and have extensive experience with Cape Town's coastal conditions. Can provide energy-efficient solution with warranty.", ProposedRate = 42000.00m, ResponsedAt = DateTime.UtcNow.AddDays(-40) },
  new JobApplication { JobId = jobs[1].JobId, WorkerId = workers[2].WorkerId, ProposalMessage = "Master carpenter with wine cellar construction experience. Can provide temperature and humidity control with premium finishes.", ProposedRate = 80000.00m, ResponsedAt = DateTime.UtcNow.AddDays(-35) },
    new JobApplication { JobId = jobs[2].JobId, WorkerId = workers[4].WorkerId, ProposalMessage = "Landscape specialist with smart irrigation expertise. I can design water-wise system perfect for Cape Town's drought conditions.", ProposedRate = 22000.00m, ResponsedAt = DateTime.UtcNow.AddDays(-30) },
            new JobApplication { JobId = jobs[3].JobId, WorkerId = workers[1].WorkerId, ProposalMessage = "Licensed solar installer with battery backup specialization. 15kW system with load shedding protection - exactly what you need!", ProposedRate = 270000.00m, ResponsedAt = DateTime.UtcNow.AddDays(-25) },
            new JobApplication { JobId = jobs[4].JobId, WorkerId = workers[3].WorkerId, ProposalMessage = "Professional painter with coastal property experience. Will use marine-grade paints to withstand Cape Town's coastal conditions.", ProposedRate = 62000.00m, ResponsedAt = DateTime.UtcNow.AddDays(-20) },

   // Applications for current/open jobs
            new JobApplication { JobId = jobs[6].JobId, WorkerId = workers[1].WorkerId, ProposalMessage = "Licensed electrician with smart home integration expertise. Can integrate all your systems seamlessly.", ProposedRate = 90000.00m, ResponsedAt = DateTime.UtcNow },
       new JobApplication { JobId = jobs[7].JobId, WorkerId = workers[8].WorkerId, ProposalMessage = "Experienced with marine waterproofing. Will provide long-lasting protection against storms and salt spray.", ProposedRate = 40000.00m, ResponsedAt = DateTime.UtcNow },
  
            // Some bad applications
     new JobApplication { JobId = jobs[6].JobId, WorkerId = workers[8].WorkerId, ProposalMessage = "I can do the smart home thing. Will figure it out as I go.", ProposedRate = 50000.00m, ResponsedAt = DateTime.UtcNow.AddHours(-2) },
        };
        JobApplications.AddRange(jobApplications);
        SaveChanges();

        // ==================== SEED BOOKINGS ====================
        var bookings = new List<Booking>
     {
            // Completed bookings
  new Booking { JobId = jobs[0].JobId, CustomerId = customers[0].CustomerId, WorkerId = workers[6].WorkerId, BookingDate = DateTime.UtcNow.AddDays(-40), StartTime = DateTime.UtcNow.AddDays(-35), EndTime = DateTime.UtcNow.AddDays(-35).AddHours(6), Service = "Pool Heat Pump Installation", SpecialRequirements = "Access through side gate, power off required", Status = "Completed", WorkerConfirmedAt = true, CustomerConfirmedAt = true, CreatedAt = DateTime.UtcNow.AddDays(-40), UpdatedAt = DateTime.UtcNow.AddDays(-35) },
            new Booking { JobId = jobs[1].JobId, CustomerId = customers[0].CustomerId, WorkerId = workers[2].WorkerId, BookingDate = DateTime.UtcNow.AddDays(-35), StartTime = DateTime.UtcNow.AddDays(-28), EndTime = DateTime.UtcNow.AddDays(-25), Service = "Wine Cellar Construction", SpecialRequirements = "Premium materials, climate control required", Status = "Completed", WorkerConfirmedAt = true, CustomerConfirmedAt = true, CreatedAt = DateTime.UtcNow.AddDays(-35), UpdatedAt = DateTime.UtcNow.AddDays(-25) },
        new Booking { JobId = jobs[2].JobId, CustomerId = customers[0].CustomerId, WorkerId = workers[4].WorkerId, BookingDate = DateTime.UtcNow.AddDays(-30), StartTime = DateTime.UtcNow.AddDays(-22), EndTime = DateTime.UtcNow.AddDays(-21), Service = "Smart Irrigation System", SpecialRequirements = "Water-wise indigenous plants focus", Status = "Completed", WorkerConfirmedAt = true, CustomerConfirmedAt = true, CreatedAt = DateTime.UtcNow.AddDays(-30), UpdatedAt = DateTime.UtcNow.AddDays(-21) },
    new Booking { JobId = jobs[3].JobId, CustomerId = customers[0].CustomerId, WorkerId = workers[1].WorkerId, BookingDate = DateTime.UtcNow.AddDays(-25), StartTime = DateTime.UtcNow.AddDays(-18), EndTime = DateTime.UtcNow.AddDays(-16), Service = "Solar Panel Installation", SpecialRequirements = "15kW system with battery backup for load shedding", Status = "Completed", WorkerConfirmedAt = true, CustomerConfirmedAt = true, CreatedAt = DateTime.UtcNow.AddDays(-25), UpdatedAt = DateTime.UtcNow.AddDays(-16) },
    new Booking { JobId = jobs[4].JobId, CustomerId = customers[0].CustomerId, WorkerId = workers[3].WorkerId, BookingDate = DateTime.UtcNow.AddDays(-20), StartTime = DateTime.UtcNow.AddDays(-12), EndTime = DateTime.UtcNow.AddDays(-8), Service = "Exterior House Painting", SpecialRequirements = "Marine-grade paint for coastal conditions", Status = "Completed", WorkerConfirmedAt = true, CustomerConfirmedAt = true, CreatedAt = DateTime.UtcNow.AddDays(-20), UpdatedAt = DateTime.UtcNow.AddDays(-8) },

 // More completed bookings for other customers
            new Booking { JobId = jobs[8].JobId, CustomerId = customers[1].CustomerId, WorkerId = workers[2].WorkerId, BookingDate = DateTime.UtcNow.AddDays(-40), StartTime = DateTime.UtcNow.AddDays(-32), EndTime = DateTime.UtcNow.AddDays(-20), Service = "Kitchen Renovation", SpecialRequirements = "Top-end finishes, wine tasting area", Status = "Completed", WorkerConfirmedAt = true, CustomerConfirmedAt = true, CreatedAt = DateTime.UtcNow.AddDays(-40), UpdatedAt = DateTime.UtcNow.AddDays(-20) },
       new Booking { JobId = jobs[12].JobId, CustomerId = customers[1].CustomerId, WorkerId = workers[8].WorkerId, BookingDate = DateTime.UtcNow.AddDays(-15), StartTime = DateTime.UtcNow.AddDays(-8), EndTime = DateTime.UtcNow.AddDays(-7), Service = "Roof Maintenance", SpecialRequirements = "Storm damage repair", Status = "Completed", WorkerConfirmedAt = true, CustomerConfirmedAt = true, CreatedAt = DateTime.UtcNow.AddDays(-15), UpdatedAt = DateTime.UtcNow.AddDays(-7) },

     // Some problematic bookings with Blessing (unreliable worker)
            new Booking { JobId = jobs[16].JobId, CustomerId = customers[2].CustomerId, WorkerId = workers[0].WorkerId, BookingDate = DateTime.UtcNow.AddDays(-35), StartTime = DateTime.UtcNow.AddDays(-30), EndTime = DateTime.UtcNow.AddDays(-29), Service = "Solar Geyser Installation", SpecialRequirements = "Family of 6, high hot water demand", Status = "Completed", WorkerConfirmedAt = true, CustomerConfirmedAt = true, CreatedAt = DateTime.UtcNow.AddDays(-35), UpdatedAt = DateTime.UtcNow.AddDays(-29) },
            new Booking { JobId = jobs[20].JobId, CustomerId = customers[2].CustomerId, WorkerId = workers[7].WorkerId, BookingDate = DateTime.UtcNow.AddDays(-18), StartTime = DateTime.UtcNow.AddDays(-12), EndTime = DateTime.UtcNow.AddDays(-11), Service = "Bathroom Tile Repair", SpecialRequirements = "Match existing tiles perfectly", Status = "Completed", WorkerConfirmedAt = true, CustomerConfirmedAt = true, CreatedAt = DateTime.UtcNow.AddDays(-18), UpdatedAt = DateTime.UtcNow.AddDays(-11) }
        };
        Bookings.AddRange(bookings);
        SaveChanges();

        // ==================== SEED REVIEWS - Mix of Good and Bad ====================
        var reviews = new List<Review>
        {
            // Excellent reviews
     new Review { BookingId = bookings[0].BookingId, CustomerId = customers[0].CustomerId, WorkerId = workers[6].WorkerId, Rating = 5, CreatedAt = DateTime.UtcNow.AddDays(-34), UpdatedAt = DateTime.UtcNow.AddDays(-34) },
       new Review { BookingId = bookings[1].BookingId, CustomerId = customers[0].CustomerId, WorkerId = workers[2].WorkerId, Rating = 5, CreatedAt = DateTime.UtcNow.AddDays(-24), UpdatedAt = DateTime.UtcNow.AddDays(-24) },
new Review { BookingId = bookings[2].BookingId, CustomerId = customers[0].CustomerId, WorkerId = workers[4].WorkerId, Rating = 5, CreatedAt = DateTime.UtcNow.AddDays(-20), UpdatedAt = DateTime.UtcNow.AddDays(-20) },
         new Review { BookingId = bookings[3].BookingId, CustomerId = customers[0].CustomerId, WorkerId = workers[1].WorkerId, Rating = 5, CreatedAt = DateTime.UtcNow.AddDays(-15), UpdatedAt = DateTime.UtcNow.AddDays(-15) },
   
    // Good but not perfect reviews
   new Review { BookingId = bookings[4].BookingId, CustomerId = customers[0].CustomerId, WorkerId = workers[3].WorkerId, Rating = 4, CreatedAt = DateTime.UtcNow.AddDays(-7), UpdatedAt = DateTime.UtcNow.AddDays(-7) },
      new Review { BookingId = bookings[5].BookingId, CustomerId = customers[1].CustomerId, WorkerId = workers[2].WorkerId, Rating = 4, CreatedAt = DateTime.UtcNow.AddDays(-19), UpdatedAt = DateTime.UtcNow.AddDays(-19) },
            
       // Poor reviews
            new Review { BookingId = bookings[6].BookingId, CustomerId = customers[1].CustomerId, WorkerId = workers[8].WorkerId, Rating = 2, CreatedAt = DateTime.UtcNow.AddDays(-6), UpdatedAt = DateTime.UtcNow.AddDays(-6) },
       
// Average reviews
            new Review { BookingId = bookings[7].BookingId, CustomerId = customers[2].CustomerId, WorkerId = workers[0].WorkerId, Rating = 3, CreatedAt = DateTime.UtcNow.AddDays(-28), UpdatedAt = DateTime.UtcNow.AddDays(-28) },
            new Review { BookingId = bookings[8].BookingId, CustomerId = customers[2].CustomerId, WorkerId = workers[7].WorkerId, Rating = 4, CreatedAt = DateTime.UtcNow.AddDays(-10), UpdatedAt = DateTime.UtcNow.AddDays(-10) }
  };
        Reviews.AddRange(reviews);
        SaveChanges();

        // ==================== SEED COMMENTS - Mix of Good and Bad Reviews ====================
        var comments = new List<Comment>
        {
  // Excellent reviews comments
         new Comment { ReviewId = reviews[0].ReviewId, CommentText = "Dumisani did an absolutely fantastic job installing our pool heat pump! Professional, on time, and the system works perfectly. Our pool is warm even in Cape Town's winter. Highly recommend!", CreatedAt = DateTime.UtcNow.AddDays(-34), UpdatedAt = DateTime.UtcNow.AddDays(-34) },
       new Comment { ReviewId = reviews[0].ReviewId, CommentText = "The heat pump is incredibly energy efficient and handles our coastal conditions perfectly. Great workmanship and excellent after-service support.", CreatedAt = DateTime.UtcNow.AddDays(-33), UpdatedAt = DateTime.UtcNow.AddDays(-33) },

     new Comment { ReviewId = reviews[1].ReviewId, CommentText = "Sipho is a true craftsman! The wine cellar exceeded our expectations. The temperature control is perfect and the woodwork is exquisite. Worth every penny!", CreatedAt = DateTime.UtcNow.AddDays(-24), UpdatedAt = DateTime.UtcNow.AddDays(-24) },
      new Comment { ReviewId = reviews[1].ReviewId, CommentText = "Our wine collection has never been better stored. The climate control maintains perfect conditions and the design is stunning. Sipho delivered exactly what we wanted.", CreatedAt = DateTime.UtcNow.AddDays(-23), UpdatedAt = DateTime.UtcNow.AddDays(-23) },

     new Comment { ReviewId = reviews[2].ReviewId, CommentText = "Mandla designed the perfect irrigation system for our indigenous garden. Water-wise and smart technology that works beautifully. Our plants are thriving!", CreatedAt = DateTime.UtcNow.AddDays(-20), UpdatedAt = DateTime.UtcNow.AddDays(-20) },

            new Comment { ReviewId = reviews[3].ReviewId, CommentText = "Naledi installed our solar system flawlessly. With load shedding getting worse, this system saves us completely. Professional installation with all certificates provided.", CreatedAt = DateTime.UtcNow.AddDays(-15), UpdatedAt = DateTime.UtcNow.AddDays(-15) },
          
  // Good but not perfect reviews
 new Comment { ReviewId = reviews[4].ReviewId, CommentText = "Nomsa did a good paint job but took longer than expected. The finish quality is excellent and looks great with our coastal setting. Just wish it was completed on time.", CreatedAt = DateTime.UtcNow.AddDays(-7), UpdatedAt = DateTime.UtcNow.AddDays(-7) },

      new Comment { ReviewId = reviews[5].ReviewId, CommentText = "Sipho's kitchen renovation work is beautiful but went slightly over budget. The final result is stunning and the wine tasting area is perfect. Communication could be better about costs.", CreatedAt = DateTime.UtcNow.AddDays(-19), UpdatedAt = DateTime.UtcNow.AddDays(-19) },
    
            // Poor review comments
  new Comment { ReviewId = reviews[6].ReviewId, CommentText = "Very disappointed with Blessing's roof work. He arrived 2 hours late both days and left the job site messy. Some tiles weren't properly secured and leaked during the next rain.", CreatedAt = DateTime.UtcNow.AddDays(-6), UpdatedAt = DateTime.UtcNow.AddDays(-6) },
            new Comment { ReviewId = reviews[6].ReviewId, CommentText = "Had to call him multiple times to come back and fix issues. Unprofessional attitude and poor workmanship. Would not recommend for any roofing work.", CreatedAt = DateTime.UtcNow.AddDays(-5), UpdatedAt = DateTime.UtcNow.AddDays(-5) },
            
            // Average review comments
    new Comment { ReviewId = reviews[7].ReviewId, CommentText = "Thabo installed our solar geyser but the installation was messy and took much longer than quoted. The geyser works fine but the overall experience was frustrating. Average service at best.", CreatedAt = DateTime.UtcNow.AddDays(-28), UpdatedAt = DateTime.UtcNow.AddDays(-28) },

        new Comment { ReviewId = reviews[8].ReviewId, CommentText = "Precious did decent tile repair work. The tiles match well and grouting looks good, but she could be more careful with cleanup. Workmanship is solid but presentation could improve.", CreatedAt = DateTime.UtcNow.AddDays(-10), UpdatedAt = DateTime.UtcNow.AddDays(-10) }
        };
        Comments.AddRange(comments);
        SaveChanges();

        // ==================== SEED RATINGS ====================
        var ratings = new List<Rating>
        {
            new Rating { ReviewId = reviews[0].ReviewId, Value = 5, CreatedAt = DateTime.UtcNow.AddDays(-34) },
        new Rating { ReviewId = reviews[1].ReviewId, Value = 5, CreatedAt = DateTime.UtcNow.AddDays(-24) },
   new Rating { ReviewId = reviews[2].ReviewId, Value = 5, CreatedAt = DateTime.UtcNow.AddDays(-20) },
     new Rating { ReviewId = reviews[3].ReviewId, Value = 5, CreatedAt = DateTime.UtcNow.AddDays(-15) },
            new Rating { ReviewId = reviews[4].ReviewId, Value = 4, CreatedAt = DateTime.UtcNow.AddDays(-7) },
       new Rating { ReviewId = reviews[5].ReviewId, Value = 4, CreatedAt = DateTime.UtcNow.AddDays(-19) },
  new Rating { ReviewId = reviews[6].ReviewId, Value = 2, CreatedAt = DateTime.UtcNow.AddDays(-6) },
            new Rating { ReviewId = reviews[7].ReviewId, Value = 3, CreatedAt = DateTime.UtcNow.AddDays(-28) },
          new Rating { ReviewId = reviews[8].ReviewId, Value = 4, CreatedAt = DateTime.UtcNow.AddDays(-10) }
  };
        Ratings.AddRange(ratings);
        SaveChanges();

    }
}
    