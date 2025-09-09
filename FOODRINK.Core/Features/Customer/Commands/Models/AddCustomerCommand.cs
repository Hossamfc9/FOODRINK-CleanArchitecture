using FOODRINK.Core.Bases;
using MediatR;

namespace FOODRINK.Core.Features.Customer.Commands.Models;
public class AddCustomerCommand : IRequest<Response<string>>
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
}
