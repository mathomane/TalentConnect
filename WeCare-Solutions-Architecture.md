# WeCare Solutions Architecture Diagram

```mermaid
flowchart TB
    %% Define styling with South African colors and modern design
    classDef clientLayer fill:#e3f2fd,stroke:#1976d2,stroke-width:3px,color:#000
    classDef apiLayer fill:#f3e5f5,stroke:#7b1fa2,stroke-width:3px,color:#000
    classDef serviceLayer fill:#e8f5e8,stroke:#2e7d32,stroke-width:3px,color:#000
    classDef dataLayer fill:#fff3e0,stroke:#f57c00,stroke-width:3px,color:#000
    classDef storageLayer fill:#fce4ec,stroke:#c2185b,stroke-width:3px,color:#000
    classDef infraLayer fill:#f1f8e9,stroke:#689f38,stroke-width:3px,color:#000
    classDef externalLayer fill:#fff8e1,stroke:#ffa000,stroke-width:3px,color:#000

    %% Client Applications Layer - Actual Projects
    subgraph CLIENT_LAYER [" ??? CLIENT APPLICATIONS LAYER"]
        subgraph MOBILE_CLIENT ["Mobile Platform"]
MAUI["?? WeCareMauiApp<br/>.NET 9 MAUI<br/>iOS | Android | Windows | macOS<br/>Worker & Customer Portal<br/>Location Services Integration"]
        end
        
        subgraph WEB_CLIENTS ["Web Platforms"]
   WEB_APP["?? WeCareWebApp<br/>ASP.NET Core Razor Pages<br/>Customer Portal<br/>Service Discovery & Booking<br/>Responsive UI"]
            ADMIN_APP["?? AdminBlazorWebApp<br/>Blazor Server<br/>Administrative Dashboard<br/>User & System Management<br/>Analytics & Reports"]
        end
    end

    %% API Gateway Layer - Actual Implementation
    subgraph API_LAYER [" ?? API GATEWAY LAYER"]
        WEB_API[".NET 9 WeCareWebApis<br/>RESTful Web API<br/>Controllers: Workers, Customers, Jobs<br/>Bookings, Reviews, Locations<br/>JWT Authentication<br/>Swagger Documentation<br/>CORS & Rate Limiting"]
    end

    %% Business Services Layer - Actual Services
    subgraph SERVICES_LAYER [" ?? BUSINESS SERVICES LAYER"]
        subgraph CORE_BUSINESS_SERVICES ["Core Business Services"]
            WORKER_SERVICE["?? WorkerService<br/>Profile Management<br/>Skills & Verification<br/>Availability Tracking<br/>Location-Based Matching"]
CUSTOMER_SERVICE["?? CustomerService<br/>Account Management<br/>Preferences & Booking History<br/>Profile Updates"]
   JOB_SERVICE["?? JobService<br/>Job Posting & Management<br/>Requirements Processing<br/>Status Tracking<br/>Matching Algorithm"]
        end
        
        subgraph BOOKING_REVIEW_SERVICES ["Booking & Review Services"]
            BOOKING_SERVICE["?? BookingService<br/>Appointment Scheduling<br/>Time Slot Management<br/>Conflict Resolution<br/>Status Updates"]
            REVIEW_SERVICE["? ReviewService<br/>Rating & Feedback System<br/>Comment Management<br/>Quality Metrics & Analytics"]
       APP_SERVICE["?? JobApplicationService<br/>Worker-Job Applications<br/>Proposal Management<br/>Selection Process"]
        end
 
        subgraph LOCATION_NOTIFICATION_SERVICES ["Location & Notification Services"]
      GEO_SPATIAL_SERVICE["?? GeoSpatialService<br/>Location-Based Queries<br/>Distance Calculations<br/>Spatial Indexing<br/>Radius Search (1-20km)"]
     NOTIFICATION_SERVICE["?? NotificationManagerService<br/>Push Notifications (Android)<br/>Local Notifications<br/>Real-time Updates<br/>Message Delivery"]
        end
 
      subgraph SUPPORT_SERVICES ["Support Services"]
            USER_SERVICE["?? UserService<br/>User Authentication<br/>Role Management<br/>Account Verification"]
     RATING_SERVICE["?? RatingService<br/>Rating Calculations<br/>Performance Metrics<br/>Quality Scoring"]
    COMMENT_SERVICE["?? CommentService<br/>Comment Management<br/>Moderation<br/>Threading Support"]
        end
    end

    %% Data Access Layer - Actual Implementation
subgraph DATA_ACCESS_LAYER [" ?? DATA ACCESS LAYER"]
        CORE_LIB["?? WeCare.CoreLib<br/>Shared Domain Models<br/>DTOs & Data Transfer Objects<br/>Business Entities<br/>Model Validation<br/>Cross-Platform Compatibility"]
   
        ENTITY_FRAMEWORK["??? Entity Framework Core<br/>WeCareDbContext<br/>Code-First Migrations<br/>LINQ Queries<br/>Spatial Data Support<br/>Change Tracking"]
  end

    %% Storage Layer - Database Implementation
    subgraph STORAGE_LAYER [" ??? STORAGE & PERSISTENCE LAYER"]
        SQL_SERVER["??? SQL Server Database<br/>WeCareDb Primary Store<br/>ACID Transactions<br/>Referential Integrity<br/>Backup & Recovery<br/>Performance Optimization"]
        
    SPATIAL_INDEX["?? Spatial Data Features<br/>Geography Column<br/>Location Indexing<br/>Distance Queries<br/>Radius-based Search<br/>Cape Town Coordinates"]
        
        MEMORY_CACHE["? In-Memory Cache<br/>IMemoryCache Service<br/>Performance Optimization<br/>Data Caching Strategy<br/>Session Management"]
    end

    %% Infrastructure Layer - Cross-Cutting Concerns
    subgraph INFRASTRUCTURE_LAYER [" ?? INFRASTRUCTURE LAYER"]
        CONFIG_MGMT["?? Configuration Management<br/>appsettings.json<br/>Environment Variables<br/>Connection Strings<br/>ApplicationSettings"]
     
        LOGGING_MONITORING["?? Logging & Monitoring<br/>ILogger Interface<br/>Debug Logging<br/>Error Tracking<br/>Performance Metrics<br/>Exception Handling"]
        
        SECURITY_AUTH["?? Security & Authentication<br/>User Roles (Worker/Customer)<br/>Email Verification<br/>Data Validation<br/>Input Sanitization<br/>Secure Connections"]
     
  CACHE_SERVICE["?? Caching Services<br/>IDataCacheService<br/>Memory Optimization<br/>Frequent Data Access<br/>Performance Enhancement"]
    end

  %% External Services Layer - South African Focus
    subgraph EXTERNAL_SERVICES [" ?? EXTERNAL SERVICES (South Africa)"]
      SA_MAPPING["??? South African Mapping<br/>Google Maps API<br/>Geocoding Services<br/>Cape Town Area Focus<br/>Address Validation<br/>Route Optimization"]
  
 SA_COMMUNICATIONS["?? SA Communication Services<br/>SMS Providers (Clickatell)<br/>Push Notifications<br/>WhatsApp Business API<br/>Email Services"]
        
        SA_PAYMENTS["?? South African Payments<br/>PayFast Integration<br/>EFT Payments<br/>Mobile Payments<br/>Banking Integration<br/>Rand (ZAR) Currency"]
    end

    %% Data Flow Connections - Client to API
    MAUI -.->|"HTTPS/REST<br/>Location Services"| WEB_API
    WEB_APP -.->|"HTTPS/REST<br/>Customer Portal"| WEB_API
    ADMIN_APP -.->|"HTTPS/REST<br/>Admin Operations"| WEB_API

    %% API to Services Connections - Service Layer
    WEB_API --> WORKER_SERVICE
    WEB_API --> CUSTOMER_SERVICE
    WEB_API --> JOB_SERVICE
    WEB_API --> BOOKING_SERVICE
    WEB_API --> REVIEW_SERVICE
    WEB_API --> APP_SERVICE
    WEB_API --> GEO_SPATIAL_SERVICE
    WEB_API --> NOTIFICATION_SERVICE
    WEB_API --> USER_SERVICE
    WEB_API --> RATING_SERVICE
    WEB_API --> COMMENT_SERVICE

    %% Services to Data Access - Repository Pattern
    WORKER_SERVICE --> ENTITY_FRAMEWORK
    CUSTOMER_SERVICE --> ENTITY_FRAMEWORK
  JOB_SERVICE --> ENTITY_FRAMEWORK
    BOOKING_SERVICE --> ENTITY_FRAMEWORK
    REVIEW_SERVICE --> ENTITY_FRAMEWORK
    APP_SERVICE --> ENTITY_FRAMEWORK
    GEO_SPATIAL_SERVICE --> ENTITY_FRAMEWORK
  USER_SERVICE --> ENTITY_FRAMEWORK
    RATING_SERVICE --> ENTITY_FRAMEWORK
    COMMENT_SERVICE --> ENTITY_FRAMEWORK

    %% All Services use Core Library
    WORKER_SERVICE --> CORE_LIB
    CUSTOMER_SERVICE --> CORE_LIB
    JOB_SERVICE --> CORE_LIB
    BOOKING_SERVICE --> CORE_LIB
    REVIEW_SERVICE --> CORE_LIB
    APP_SERVICE --> CORE_LIB
    GEO_SPATIAL_SERVICE --> CORE_LIB
    NOTIFICATION_SERVICE --> CORE_LIB
    USER_SERVICE --> CORE_LIB
    RATING_SERVICE --> CORE_LIB
    COMMENT_SERVICE --> CORE_LIB

    %% Data Access to Storage
    ENTITY_FRAMEWORK --> SQL_SERVER
    ENTITY_FRAMEWORK --> MEMORY_CACHE
    SQL_SERVER --> SPATIAL_INDEX

 %% Infrastructure Connections
  WEB_API --> CONFIG_MGMT
    WEB_API --> LOGGING_MONITORING
    WEB_API --> SECURITY_AUTH
    WEB_API --> CACHE_SERVICE
    
    MAUI --> SECURITY_AUTH
    MAUI --> CACHE_SERVICE
    WEB_APP --> SECURITY_AUTH
    ADMIN_APP --> SECURITY_AUTH

    %% External Service Integrations
    GEO_SPATIAL_SERVICE -.->|"API Calls<br/>Location Data"| SA_MAPPING
    NOTIFICATION_SERVICE -.->|"Message Delivery<br/>Push Notifications"| SA_COMMUNICATIONS
    BOOKING_SERVICE -.->|"Payment Processing<br/>Transaction Handling"| SA_PAYMENTS

    %% Apply Styling Classes
    class MAUI,WEB_APP,ADMIN_APP clientLayer
    class WEB_API apiLayer
    class WORKER_SERVICE,CUSTOMER_SERVICE,JOB_SERVICE,BOOKING_SERVICE,REVIEW_SERVICE,APP_SERVICE,GEO_SPATIAL_SERVICE,NOTIFICATION_SERVICE,USER_SERVICE,RATING_SERVICE,COMMENT_SERVICE serviceLayer
    class CORE_LIB,ENTITY_FRAMEWORK dataLayer
    class SQL_SERVER,SPATIAL_INDEX,MEMORY_CACHE storageLayer
    class CONFIG_MGMT,LOGGING_MONITORING,SECURITY_AUTH,CACHE_SERVICE infraLayer
    class SA_MAPPING,SA_COMMUNICATIONS,SA_PAYMENTS externalLayer

    %% Subgraph Styling
    style CLIENT_LAYER fill:#e3f2fd,stroke:#1976d2,stroke-width:4px
    style API_LAYER fill:#f3e5f5,stroke:#7b1fa2,stroke-width:4px
    style SERVICES_LAYER fill:#e8f5e8,stroke:#2e7d32,stroke-width:4px
    style CORE_BUSINESS_SERVICES fill:#e8f5e8,stroke:#388e3c,stroke-width:2px
    style BOOKING_REVIEW_SERVICES fill:#e8f5e8,stroke:#388e3c,stroke-width:2px
    style LOCATION_NOTIFICATION_SERVICES fill:#e8f5e8,stroke:#388e3c,stroke-width:2px
    style SUPPORT_SERVICES fill:#e8f5e8,stroke:#388e3c,stroke-width:2px
    style DATA_ACCESS_LAYER fill:#fff3e0,stroke:#f57c00,stroke-width:4px
    style STORAGE_LAYER fill:#fce4ec,stroke:#c2185b,stroke-width:4px
    style INFRASTRUCTURE_LAYER fill:#f1f8e9,stroke:#689f38,stroke-width:4px
    style EXTERNAL_SERVICES fill:#fff8e1,stroke:#ffa000,stroke-width:4px
    style MOBILE_CLIENT fill:#bbdefb,stroke:#1976d2,stroke-width:2px
    style WEB_CLIENTS fill:#bbdefb,stroke:#1976d2,stroke-width:2px
```

## ??? WeCare Solutions Architecture Overview

### **??? Client Applications Layer**
#### **Mobile Platform**
- **?? WeCareMauiApp**: .NET 9 MAUI cross-platform mobile application
  - **Platforms**: iOS, Android, Windows, macOS
  - **Features**: Worker and Customer portals, Location services, Real-time notifications
  - **UI**: Native performance with shared business logic

#### **Web Platforms**
- **?? WeCareWebApp**: ASP.NET Core Razor Pages customer portal
  - **Purpose**: Web-based service discovery and booking
  - **Features**: Responsive design, SEO-friendly, server-side rendering
  
