namespace FOODRINK.Core.Features.Common.Queries.Response;
public class GetUserPaginatedListResponse
{
    public GetUserPaginatedListResponse(int id, string userName, string name, string phoneNumber, string email)
    {
        Id = id;
        UserName = userName;
        Name = name;
        PhoneNumber = phoneNumber;
        Email = email;
    }
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
}
