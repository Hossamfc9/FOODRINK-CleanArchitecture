namespace FOODRINK.Data.Entities.Models;

public class CartItem : BaseEntity
{
    public int Quantity { get; set; }
    public int CartId { get; set; }
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; }
    public Cart Cart { get; set; }
}