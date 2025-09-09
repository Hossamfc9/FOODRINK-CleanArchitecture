using FOODRINK.Core.Bases;
using FOODRINK.Data.Entities.Models;
using MediatR;

namespace FOODRINK.Core.Features.Common.Queries.Models;
public class GetUserByIdQuery : IRequest<Response<User>>
{
    public int Id { get; set; }
}
