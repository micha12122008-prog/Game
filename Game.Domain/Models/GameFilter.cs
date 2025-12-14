namespace Game.Domain.Models;

public class GameFilter
{
    public string? Title { get; set; }
    public string? Genre { get; set; }
    public string? Studio { get; set; }

    public double? MinRating { get; set; }
    public double? MaxRating { get; set; }

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public int? MinYear { get; set; }
    public int? MaxYear { get; set; }

    // Pagination
    public int Limit { get; set; } = 10;
    public int Offset { get; set; } = 0;
}