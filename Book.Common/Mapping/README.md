# AutoMapper Configuration

This folder contains the AutoMapper profile configuration for the Book project.

## BookAutoMapperProfile.cs

This file contains all the mapping configurations between:
- Entity models (from Book.DB.Models)
- DTOs (from Book.Common.Dtos)

### Mappings Included:

1. **User** ↔ **UserDto** / **CreateUpdateUserDto**
2. **Client** ↔ **ClientDto** / **CreateUpdateClientDto**
3. **Service** ↔ **ServiceDto** / **CreateUpdateServiceDto**
4. **Boook** ↔ **BookDto** / **CreateUpdateBookDto**
5. **VendorProfile** ↔ **VendorProfileDto** / **CreateUpdateVendorProfileDto**
6. **Rating** ↔ **RatingDto** / **CreateUpdateRatingDto**
7. **ServiceAvailability** ↔ **ServiceAvailabilityDto** / **CreateUpdateServiceAvailabilityDto**
8. **BlockedSlots** ↔ **BlockedSlotsDto** / **CreateUpdateBlockedSlotsDto**

### Features:
- Bidirectional mapping (ReverseMap)
- Proper handling of navigation properties
- Ignoring complex properties that shouldn't be mapped
- Automatic mapping for simple properties
