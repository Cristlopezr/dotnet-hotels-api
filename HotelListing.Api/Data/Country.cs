namespace HotelListing.Api.Data;

public class Country
{
    public int CountryId { get; set; }

    public required string Name { get; set; }

    public required string ShortName { get; set; }

    //Este igual podria ser nullable, es solo codigo, no representa data en la db.
    public IList<Hotel> Hotels { get; set; } = [];
}

