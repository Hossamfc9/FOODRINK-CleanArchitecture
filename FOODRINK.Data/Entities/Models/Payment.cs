using FOODRINK.Data.Entities.Enums;

namespace FOODRINK.Data.Entities.Models;

public class Payment : BaseEntity
{
    public decimal TotalAmount { get; set; }
    public decimal Discount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public Status Status { get; set; }
}