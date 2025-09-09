namespace FOODRINK.Data.Entities.Models;

public class MenuItem : BaseEntity
{
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public List<string> Pics { get; set; } = new List<string>();
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public ICollection<User> Users { get; set; }
    public ICollection<Ingredient> Ingredients { get; set; }
}