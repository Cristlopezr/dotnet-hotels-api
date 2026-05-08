using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotelListing.Api.Constants;
using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Hotel;
using HotelListing.Api.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Services;

public class HotelsService(HotelListingDbContext context, ICountriesService countriesService, IMapper mapper) : IHotelsService
{
    public async Task<Result<IEnumerable<GetHotelsDto>>> GetHotelsAsync()
    {
        var hotels = await context.Hotels.Select(h => new GetHotelsDto(h.Id, h.Name, h.Address, h.Rating, h.CountryId)).ToListAsync();

        return Result<IEnumerable<GetHotelsDto>>.Success(hotels);
        //return await context.Hotels
        //.Include(h => h.Country)
        //.ToListAsync();
    }

    public async Task<Result<GetHotelDto>> GetHotelAsync(int id)
    {
        //SELECT * FROM Hotels
        //LEFT JOIN Countries ON Hotels.CountryId = Countries.CountryId
        //WHERE Hotels.Id = @id

        //SIN MAPPER
        //var hotel = await context.Hotels
        //.Where(h => h.Id == id)
        //.Select(h => new GetHotelDto(h.Id, h.Name, h.Address, h.Rating, h.Country!.Name))
        //.FirstOrDefaultAsync();

        //return hotel ?? null;

        //Con mapper
        var hotel = await context.Hotels
            .Where(h => h.Id == id)
            .Include(q => q.Country)
            .ProjectTo<GetHotelDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        return hotel is null ? Result<GetHotelDto>.NotFound() : Result<GetHotelDto>.Success(hotel);
    }

    public async Task<Result> UpdateHotelAsync(int id, UpdateHotelDto hotelDto)
    {

        if (id != hotelDto.Id)
        {
            return Result.BadRequest(new Error(ErrorCodes.Validation, "Id route value does not match payload Id."));
        }

        var hotel = await context.Hotels.FindAsync(id);

        if (hotel is null)
        {
            return Result.NotFound(new Error(ErrorCodes.NotFound, "Hotel not found"));
        }

        var countryExists = await countriesService.CountryExistsAsync(hotelDto.CountryId);
        if (!countryExists)
        {
            return Result.Failure(new Error(ErrorCodes.NotFound, $"Country '{hotelDto.CountryId}' not found"));
        }

        hotel.Name = hotelDto.Name;
        hotel.Address = hotelDto.Address;
        hotel.Rating = hotelDto.Rating;
        hotel.CountryId = hotelDto.CountryId;
        context.Hotels.Update(hotel);
        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result<GetHotelDto>> CreateHotelAsync(CreateHotelDto hotelDto)
    {
        //Sin mapper
        //var hotel = new Hotel
        //{
        //   Name = hotelDto.Name,
        //  Address = hotelDto.Address,
        //Rating = hotelDto.Rating,
        //CountryId = hotelDto.CountryId,
        //};
        //context.Hotels.Add(hotel);
        //await context.SaveChangesAsync();
        //return new GetHotelDto(hotel.Id, hotel.Name, hotel.Address, hotel.Rating, string.Empty);

        //Con Mapper
        var countryExists = await countriesService.CountryExistsAsync(hotelDto.CountryId);
        if (!countryExists)
        {
            return Result<GetHotelDto>.Failure(new Error(ErrorCodes.NotFound, $"Country '{hotelDto.CountryId}' not found"));
        }

        var duplicate = await HotelExistsAsync(hotelDto.Name, hotelDto.CountryId);
        if (duplicate)
        {
            return Result<GetHotelDto>.Failure(new Error(ErrorCodes.Conflict, $"hOTEL '{hotelDto.Name}' already exists in the selected country"));
        }

        var hotel = mapper.Map<Hotel>(hotelDto);
        context.Hotels.Add(hotel);
        await context.SaveChangesAsync();
        var returnObj = mapper.Map<GetHotelDto>(hotel);
        return Result<GetHotelDto>.Success(returnObj);
    }

    public async Task<Result> DeleteHotelAsync(int id)
    {
        var hotel = await context.Hotels.FindAsync(id);
        if (hotel is null)
        {
            return Result.NotFound(new Error(ErrorCodes.NotFound, $"Hotel '{id}' not found"));
        }

        context.Hotels.Remove(hotel);
        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<bool> HotelExistsAsync(int id)
    {
        return await context.Hotels.AnyAsync(e => e.Id == id);
    }

    public async Task<bool> HotelExistsAsync(string name)
    {
        return await context.Hotels.AnyAsync(e => e.Name.ToLower().Trim() == name.ToLower().Trim());
    }

    public async Task<bool> HotelExistsAsync(string name, int countryId)
    {
        return await context.Hotels
            .AnyAsync(e => e.Name.ToLower().Trim() == name.ToLower().Trim() && e.CountryId == countryId);
    }
}
