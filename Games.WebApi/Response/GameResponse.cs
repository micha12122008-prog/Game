namespace Games.WebApi.Responses;

public class GameResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Genre { get; set; } = null!;
    public string Studio { get; set; } = null!;
    public decimal Price { get; set; }
    public double Rating { get; set; }
}