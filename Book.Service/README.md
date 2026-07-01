# Book Service Layer

This folder contains the service layer for the Book project without interfaces.

## Services Available:

### 1. UserService
- **Methods**: GetAllUsersAsync, GetUserByIdAsync, CreateUserAsync, UpdateUserAsync, DeleteUserAsync
- **Repository**: UserRepository
- **DTOs**: UserDto, CreateUpdateUserDto

### 2. ClientService
- **Methods**: GetAllClientsAsync, GetClientByIdAsync, CreateClientAsync, UpdateClientAsync, DeleteClientAsync
- **Repository**: ClientRepository
- **DTOs**: ClientDto, CreateUpdateClientDto

### 3. ServiceService
- **Methods**: GetAllServicesAsync, GetServiceByIdAsync, CreateServiceAsync, UpdateServiceAsync, DeleteServiceAsync
- **Repository**: ServiceRepository
- **DTOs**: ServiceDto, CreateUpdateServiceDto

### 4. BookService
- **Methods**: GetAllBooksAsync, GetBookByIdAsync, CreateBookAsync, UpdateBookAsync, DeleteBookAsync
- **Repository**: BoookRepository
- **DTOs**: BookDto, CreateUpdateBookDto

### 5. VendorProfileService
- **Methods**: GetAllVendorProfilesAsync, GetVendorProfileByIdAsync, CreateVendorProfileAsync, UpdateVendorProfileAsync, DeleteVendorProfileAsync
- **Repository**: VendorProfileRepository
- **DTOs**: VendorProfileDto, CreateUpdateVendorProfileDto

### 6. RatingService
- **Methods**: GetAllRatingsAsync, GetRatingByIdAsync, CreateRatingAsync, UpdateRatingAsync, DeleteRatingAsync
- **Repository**: RatingRepository
- **DTOs**: RatingDto, CreateUpdateRatingDto

### 7. ServiceAvailabilityService
- **Methods**: GetAllServiceAvailabilitiesAsync, GetServiceAvailabilityByIdAsync, CreateServiceAvailabilityAsync, UpdateServiceAvailabilityAsync, DeleteServiceAvailabilityAsync
- **Repository**: serviceAvailabilityRepository
- **DTOs**: ServiceAvailabilityDto, CreateUpdateServiceAvailabilityDto

### 8. BlockedSlotsService
- **Methods**: GetAllBlockedSlotsAsync, GetBlockedSlotsByIdAsync, CreateBlockedSlotsAsync, UpdateBlockedSlotsAsync, DeleteBlockedSlotsAsync
- **Repository**: BlockedSlotsRepository
- **DTOs**: BlockedSlotsDto, CreateUpdateBlockedSlotsDto

## Features:
- **AutoMapper Integration**: All services use AutoMapper for entity-DTO mapping
- **CRUD Operations**: Complete Create, Read, Update, Delete operations
- **Dependency Injection**: All services are registered in Program.cs
- **No Interfaces**: Direct service classes without interface abstraction
- **Repository Pattern**: Uses repository pattern for data access

## Usage in Controllers:
```csharp
public class UserController : ControllerBase
{
    private readonly UserService _userService;
    
    public UserController(UserService userService)
    {
        _userService = userService;
    }
    
    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetUsers()
    {
        return await _userService.GetAllUsersAsync();
    }
}
```
