using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.Data;

public class Hotel
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Address { get; set; }

    public double Rating { get; set; }

    public int CountryId { get; set; }

    //Puedes hacer estos nullable porque no son "data" in db, son solo codigo. Es para luego traer la data Hotel + country
    public Country? Country { get; set; }
}

