namespace Game.Domain.Models;

public class Studio
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Country { get; set; }
    public DateTime FoundedDate { get; set; }
}

public class Country
{
    public required string  IsoCode { get; set; }
    public required string Name { get; set; }
}