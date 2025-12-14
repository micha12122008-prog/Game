namespace Game.Domain.Models;

public class Review
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public required string Author { get; set; }
    public required string Text { get; set; }
    public int Score { get; set; }    
}