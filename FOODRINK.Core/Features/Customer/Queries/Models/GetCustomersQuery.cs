using FOODRINK.Core.Bases;
using FOODRINK.Core.Features.Customer.Queries.Response;
using FOODRINK.Data.Entities.Models;
using MediatR;

namespace FOODRINK.Core.Features.Customer.Queries.Models;
public class GetCustomersQuery : IRequest<Response<List<GetCustomerResponse>>>
{

}
