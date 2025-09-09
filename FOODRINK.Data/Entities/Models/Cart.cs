namespace FOODRINK.Data.Entities.Models;

public class Cart : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; }
    public int? OrderId { get; set; }
    public Order Order { get; set; }
    public ICollection<CartItem> CartItems { get; set; }
}