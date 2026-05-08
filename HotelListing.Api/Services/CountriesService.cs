using HotelListing.Api.Constants;
using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.DTOs.Country;
using HotelListing.Api.DTOs.Hotel;
using HotelListing.Api.Results;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Services;

public class CountriesService(HotelListingDbContext context) : ICountriesService
{
    public async Task<Result<IEnumerable<GetCountriesDto>>> GetCountriesAsync()
    {
        var countries = await context.Countries.Select(c => new GetCountriesDto(c.CountryId, c.Name, c.ShortName)).ToListAsync();
        return Result<IEnumerable<GetCountriesDto>>.Success(countries);
    }

    public async Task<Result<GetCountryDto>> GetCountryAsync(int id)
    {
        var country = await context.Countries
            .Where(q => q.CountryId == id)
            .Select(c => new GetCountryDto(
                c.CountryId,
                c.Name,
                c.ShortName,
                c.Hotels.Select(h => new GetHotelSlimDto(h.Id, h.Name, h.Address, h.Rating)).ToList()
             ))
            .FirstOrDefaultAsync();

        return country is null ? Result<GetCountryDto>.NotFound() : Result<GetCountryDto>.Success(country);
    }

    public async Task<Result> UpdateCountryAsync(int id, UpdateCountryDto countryDto)
    {
        Console.WriteLine("El id es: " + id);
        Console.WriteLine("El CountryId es: " + countryDto.Id);

        if (id != countryDto.Id)
        {
            return Result.BadRequest(new Error(ErrorCodes.Validation, "Id route value does not match payload Id."));
        }

        var country = await context.Countries.FindAsync(id);

        if (country is null)
        {
            return Result.NotFound(new Error(ErrorCodes.NotFound, $"Country '{id}' not found"));
        }

        country.Name = countryDto.Name;
        country.ShortName = countryDto.ShortName;

        context.Countries.Update(country);
        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result<GetCountryDto>> CreateCountryAsync(CreateCountryDto countryDto)
    {

        var exists = await CountryExistsAsync(countryDto.Name);
        if (exists)
        {
            return Result<GetCountryDto>.Failure(new Error(ErrorCodes.Conflict, $"Country with name '{countryDto.Name}' already exists."));
        }
        var country = new Country { Name = countryDto.Name, ShortName = countryDto.ShortName };
        context.Countries.Add(country);
        await context.SaveChangesAsync();

        return Result<GetCountryDto>.Success(new GetCountryDto(
            country.CountryId,
            country.Name,
            country.ShortName, []));
    }

    public async Task<Result> DeleteCountryAsync(int id)
    {
        var country = await context.Countries.FindAsync(id);

        if (country is null)
        {
            return Result.NotFound(new Error(ErrorCodes.NotFound, "Country not found"));
        }

        context.Countries.Remove(country);
        await context.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<bool> CountryExistsAsync(int id)
    {
        return await context.Countries.AnyAsync(e => e.CountryId == id);
    }

    public async Task<bool> CountryExistsAsync(string name)
    {
        return await context.Countries.AnyAsync(e => e.Name.ToLower().Trim() == name.ToLower().Trim());
    }

}
