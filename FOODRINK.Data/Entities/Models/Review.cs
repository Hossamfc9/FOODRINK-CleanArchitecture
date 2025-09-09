namespace FOODRINK.Data.Entities.Models;

public class Review : BaseEntity
{
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; }
}