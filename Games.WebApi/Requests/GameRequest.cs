namespace Games.WebApi.Requests;

public class GameRequest
{
    public string Title { get; set; } = null!;
    public string Genre { get; set; } = null!;
    public string Studio { get; set; } = null!;
    public decimal Price { get; set; }
    public double Rating { get; set; }
    public DateTime ReleaseTime { get; set; }
}