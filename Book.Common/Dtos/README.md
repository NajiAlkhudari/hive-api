# DTOs for Book Project

This folder contains Data Transfer Objects (DTOs) for all entities in the Book project.

## Basic DTOs (for reading/displaying data)

- **UserDto** - User information
- **ClientDto** - Client information  
- **ServiceDto** - Service information
- **BookDto** - Booking information
- **VendorProfileDto** - Vendor profile information
- **RatingDto** - Rating information
- **ServiceAvailabilityDto** - Service availability information
- **BlockedSlotsDto** - Blocked slots information

## Create/Update DTOs (for creating and updating data)

- **CreateUpdateUserDto** - Create/update user with validation
- **CreateUpdateClientDto** - Create/update client with validation
- **CreateUpdateServiceDto** - Create/update service with validation
- **CreateUpdateBookDto** - Create/update booking with validation
- **CreateUpdateVendorProfileDto** - Create/update vendor profile with validation
- **CreateUpdateRatingDto** - Create/update rating with validation
- **CreateUpdateServiceAvailabilityDto** - Create/update service availability with validation
- **CreateUpdateBlockedSlotsDto** - Create/update blocked slots with validation

## Features

- All DTOs include proper validation attributes
- Required fields are marked with `[Required]`
- String length validation with `[StringLength]`
- Range validation for numeric values
- Email and phone validation where appropriate
- Default values for optional fields
