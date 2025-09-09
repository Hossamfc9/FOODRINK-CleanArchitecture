using FOODRINK.Core.Bases;
using MediatR;

namespace FOODRINK.Core.Features.Customer.Commands.Models;
public class EditCustomerCommand : IRequest<Response<string>>
{
    public int Id { get; set; }
    public string FirstNameAr { get; set; }
    public string LastNameAr { get; set; }
    public string FirstNameEn { get; set; }
    public string LastNameEn { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
}
