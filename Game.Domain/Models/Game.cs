namespace Game.Domain.Models;

public class Game
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Genre { get; set; }
    public required string Studio { get; set; }
    public DateTime ReleaseTime { get; set; }
    public decimal Price { get; set; }
    public double Rating { get; set; }
    public DateTime? DeletedAt { get; set; }
}