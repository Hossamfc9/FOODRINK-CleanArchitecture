using FOODRINK.Core.Bases;
using FOODRINK.Core.Features.Common.Queries.Models;
using FOODRINK.Core.Features.Common.Queries.Response;
using FOODRINK.Core.Resources;
using FOODRINK.Core.Wrappers;
using FOODRINK.Data.Entities.Models;
using FOODRINK.Service;
using Mapster;
using MediatR;
using Microsoft.Extensions.Localization;
using SchoolProject.Core.Wrappers;
using System.Linq.Expressions;

namespace FOODRINK.Core.Features.Common.Queries.Handlers;
public class UserQueryHandler : ResponseHandler,
                        IRequestHandler<GetUsersQuery, Response<List<GetUserResponse>>>,
                        IRequestHandler<GetUsersPaginatedQuery, Response<PaginatedResult<GetUserPaginatedListResponse>>>
{
    #region Fields
    private readonly IUserService _userService;
    private readonly IStringLocalizer<SharedResources> _sharedResources;
    #endregion
    #region Constructor
    public UserQueryHandler(IUserService userService, IStringLocalizer<SharedResources> sharedResources) : base(sharedResources)
    {
        _userService = userService;
        _sharedResources = sharedResources;
    }
    #endregion
    #region Handlers
    public async Task<Response<List<GetUserResponse>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userService.GetAll();
        var result = users.Adapt<List<GetUserResponse>>();
        if (result == null || !result.Any())
        {
            return NotFound<List<GetUserResponse>>();
        }
        return Success(result, "all users");
    }

    public async Task<Response<PaginatedResult<GetUserPaginatedListResponse>>> Handle(GetUsersPaginatedQuery request, CancellationToken cancellationToken)
    {
        Expression<Func<User, GetUserPaginatedListResponse>> experssion =
            u => new GetUserPaginatedListResponse(u.Id, u.UserName, $"{u.Localize(u.FirstNameAr, u.FirstNameEn)} {u.Localize(u.FirstNameAr, u.FirstNameEn)}", u.PhoneNumber, u.Email);

        var filterQuery = _userService.FilterUserPaginatedQueryable(request.OrderBy, request.Search);
        var paginated = await filterQuery.Select(experssion).ToPaginatedListAsync(request.PageNumber, request.PageSize);
        return Success(paginated);
    }
    #endregion
}
