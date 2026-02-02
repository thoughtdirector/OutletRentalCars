using AutoMapper;
using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Domain.Entities;
namespace OutletRentalCars.Application.Mappings;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Vehicle, VehicleDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.VehicleTypeName, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.Ignore())
            .ForMember(dest => dest.PassengerCapacity, opt => opt.Ignore())
            .ForMember(dest => dest.Transmission, opt => opt.Ignore())
            .ForMember(dest => dest.PricePerDay, opt => opt.Ignore())
            .ForMember(dest => dest.LocationName, opt => opt.Ignore());
        CreateMap<Reservation, ReservationDto>()
            .ForMember(dest => dest.PickupDate, opt => opt.MapFrom(src => src.DateRange.StartDate))
            .ForMember(dest => dest.ReturnDate, opt => opt.MapFrom(src => src.DateRange.EndDate))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.VehicleLicensePlate, opt => opt.Ignore())
            .ForMember(dest => dest.PickupLocationName, opt => opt.Ignore())
            .ForMember(dest => dest.ReturnLocationName, opt => opt.Ignore());
    }
}