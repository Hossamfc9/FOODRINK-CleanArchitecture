using FOODRINK.Data.Common;
using FOODRINK.Data.Entities.Enums;
using Microsoft.AspNetCore.Identity;

namespace FOODRINK.Data.Entities.Models;
public class User : IdentityUser<int>, ILocalizable
{
    public string FirstNameAr { get; set; }
    public string LastNameAr { get; set; }
    public string FirstNameEn { get; set; }
    public string LastNameEn { get; set; }
    public Role Role { get; set; }
    public string? ImageUrl { get; set; }
    public int? CartId { get; set; }
    #region Navigation Properties
    public Cart? Cart { get; set; }

    public ICollection<Review> Reviews { get; set; }
    public ICollection<Order> Orders { get; set; }
    public ICollection<Booking> Bookings { get; set; }
    public ICollection<MenuItem> ManagedMenuItems { get; set; }
    public ICollection<Payment> Payments { get; set; }

    public string Localize(string textAr, string textEn)
    {
        if (Thread.CurrentThread.CurrentCulture.Name == "ar")
            return textAr;
        return textEn;
    }
    #endregion
}
