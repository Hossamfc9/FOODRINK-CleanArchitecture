namespace FOODRINK.Core.Features.Common.Queries.Response;
public class GetUserResponse
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string? ImageUrl { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
}
