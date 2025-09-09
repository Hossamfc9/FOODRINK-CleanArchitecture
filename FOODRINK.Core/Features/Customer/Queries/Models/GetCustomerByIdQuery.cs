using FOODRINK.Core.Bases;
using FOODRINK.Core.Features.Customer.Queries.Response;
using MediatR;

namespace FOODRINK.Core.Features.Customer.Queries.Models;
public class GetCustomerByIdQuery(int id) : IRequest<Response<GetCustomerResponse>>
{
    public int Id { get; set; } = id;
}
