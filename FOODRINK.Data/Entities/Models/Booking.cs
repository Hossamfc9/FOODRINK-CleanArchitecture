namespace FOODRINK.Data.Entities.Models;

public class Booking : BaseEntity
{
    public DateTime BookingDate { get; set; }
    public int UserId { get; set; }
    public int TableId { get; set; }
    public User User { get; set; }
    public Table Table { get; set; }
}
