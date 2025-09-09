using FOODRINK.Core.Bases;
using MediatR;

namespace FOODRINK.Core.Features.Customer.Commands.Models;
public class DeleteCustomerCommand : IRequest<Response<string>>
{
    public DeleteCustomerCommand(int id)
    {
        Id = id;
    }

    public int Id { get; set; }
}
