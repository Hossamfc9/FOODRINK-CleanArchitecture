using FOODRINK.Data.Entities.Enums;

namespace FOODRINK.Data.Entities.Models;

public class Order : BaseEntity
{
    public Status Status { get; set; }
    public int CartId { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }

    public Cart Cart { get; set; }
    public User Customer { get; set; }
}