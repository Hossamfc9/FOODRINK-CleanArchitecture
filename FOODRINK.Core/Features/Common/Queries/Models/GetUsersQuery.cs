using FOODRINK.Core.Bases;
using FOODRINK.Core.Features.Common.Queries.Response;
using MediatR;

namespace FOODRINK.Core.Features.Common.Queries.Models;
public class GetUsersQuery : IRequest<Response<List<GetUserResponse>>>
{
}
