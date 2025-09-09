using FOODRINK.Core.Bases;
using FOODRINK.Core.Features.Common.Queries.Response;
using FOODRINK.Core.Wrappers;
using FOODRINK.Data.Helpers;
using MediatR;

namespace FOODRINK.Core.Features.Common.Queries.Models;
public class GetUsersPaginatedQuery : IRequest<Response<PaginatedResult<GetUserPaginatedListResponse>>>
{
    public int PageNumber { get; set; } = 1;
    public int TotalCount { get; set; }
    public int PageSize { get; set; } = 5;
    public UserOrderingEnum OrderBy { get; set; }
    public string? Search { get; set; }
}
