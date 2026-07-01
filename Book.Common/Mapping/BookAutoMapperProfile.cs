using AutoMapper;
using Book.Common.Dtos;
using Book.DB.Models;

namespace Book.Common.Mapping;

public class BookAutoMapperProfile : Profile
{
    public BookAutoMapperProfile()
    {
        // User mappings
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.ProfileImagePath, opt => opt.MapFrom(src => src.ProfileImagePath));
        CreateMap<User, CreateUpdateUserDto>().ReverseMap()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Client, opt => opt.Ignore())
            .ForMember(dest => dest.VendorProfile, opt => opt.Ignore())
            .ForMember(dest => dest.ApprovedServices, opt => opt.Ignore())
            .ForMember(dest => dest.ProfileImagePath, opt => opt.MapFrom(src => src.ProfileImagePath));





        // Client mappings
        CreateMap<Client, ClientDto>().ReverseMap();
        CreateMap<Client, CreateUpdateClientDto>().ReverseMap()
            .ForMember(dest => dest.Ratings, opt => opt.Ignore())
            .ForMember(dest => dest.Bookings, opt => opt.Ignore());

        // Service mappings
      CreateMap<Service, ServiceDto>()
    .ForMember(dest => dest.DurationInMinutes, opt => opt.MapFrom(src => src.durationInMinutes))
    .ForMember(dest => dest.VendorShopName, opt => opt.MapFrom(src => src.VendorProfile.ShopeName))
    .ForMember(dest => dest.VendorFullName, opt => opt.MapFrom(src => src.VendorProfile.User.FullName))
    .ForMember(dest => dest.ImagePath, opt => opt.MapFrom(src => src.ImagePath))
    .ReverseMap();

CreateMap<Service, CreateUpdateServiceDto>().ReverseMap()
    .ForMember(dest => dest.User, opt => opt.Ignore())
    .ForMember(dest => dest.VendorProfile, opt => opt.Ignore())
    .ForMember(dest => dest.ServiceAvailabilities, opt => opt.Ignore())
    .ForMember(dest => dest.Ratings, opt => opt.Ignore())
    .ForMember(dest => dest.Bookings, opt => opt.Ignore())
    .ForMember(dest => dest.ImagePath, opt => opt.MapFrom(src => src.ImageFile));
        // Book mappings
        CreateMap<Boook, BookDto>().ReverseMap();
        CreateMap<Boook, CreateUpdateBookDto>().ReverseMap()
            .ForMember(dest => dest.Service, opt => opt.Ignore())
            .ForMember(dest => dest.Client, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

        // VendorProfile mappings
        CreateMap<VendorProfile, VendorProfileDto>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.ProfileImagePath, opt => opt.MapFrom(src => src.ProfileImagePath))
            .ReverseMap()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.ProfileImagePath, opt => opt.MapFrom(src => src.ProfileImagePath));
        CreateMap<VendorProfile, CreateUpdateVendorProfileDto>().ReverseMap()
            .ForMember(dest => dest.User, opt => opt.Ignore())
            .ForMember(dest => dest.Services, opt => opt.Ignore())
            .ForMember(dest => dest.BlockedSlots, opt => opt.Ignore())
            .ForMember(dest => dest.Ratings, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.ProfileImagePath, opt => opt.MapFrom(src => src.ProfileImagePath));

        // Rating mappings
        CreateMap<Rating, RatingDto>().ReverseMap();
        CreateMap<Rating, CreateUpdateRatingDto>().ReverseMap()
            .ForMember(dest => dest.VendorProfile, opt => opt.Ignore())
            .ForMember(dest => dest.Client, opt => opt.Ignore())
            .ForMember(dest => dest.Service, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

        // ServiceAvailability mappings
        CreateMap<ServiceAvailability, ServiceAvailabilityDto>().ReverseMap();
        CreateMap<ServiceAvailability, CreateUpdateServiceAvailabilityDto>().ReverseMap()
            .ForMember(dest => dest.Service, opt => opt.Ignore());

        // BlockedSlots mappings
        CreateMap<BlockedSlots, BlockedSlotsDto>().ReverseMap();
        CreateMap<BlockedSlots, CreateUpdateBlockedSlotsDto>().ReverseMap()
            .ForMember(dest => dest.VendorProfile, opt => opt.Ignore());
    }
}
