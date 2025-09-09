using FOODRINK.Core.Bases;
using FOODRINK.Data.Entities.Enums;
using MediatR;

namespace FOODRINK.Core.Features.Common.Commands.Models;
public class AddUserCommand : IRequest<Response<string>>
{
    public string Username { get; set; }
    public string FirstNameAr { get; set; }
    public string LastNameAr { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string PhoneNumber { get; set; }
    public Role Role { get; set; }
}
