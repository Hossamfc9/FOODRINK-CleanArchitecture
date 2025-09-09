using FOODRINK.Core.Bases;
using FOODRINK.Core.Features.Common.Commands.Models;
using FOODRINK.Core.Resources;
using FOODRINK.Data.Entities.Models;
using FOODRINK.Service;
using Mapster;
using MediatR;
using Microsoft.Extensions.Localization;

namespace FOODRINK.Core.Features.Common.Commands.Handlers;
public class UserCommandHandler : ResponseHandler,
                IRequestHandler<AddUserCommand, Response<string>>,
                IRequestHandler<EditUserCommand, Response<string>>
{
    #region Fields
    private readonly IUserService _userService;
    private readonly IStringLocalizer<SharedResources> _localizer;
    #endregion
    public UserCommandHandler(IUserService userService, IStringLocalizer<SharedResources> localizer) : base(localizer)
    {
        _userService = userService;
        _localizer = localizer;
    }
    public async Task<Response<string>> Handle(AddUserCommand request, CancellationToken cancellationToken)
    {
        var user = request.Adapt<User>();
        var result = await _userService.AddAsync(user);
        if (!result)
        {
            return UnprocessableEntity<string>("User already exists.");
        }
        else
        {
            return Created("User added successfully.");
        }
    }

    public async Task<Response<string>> Handle(EditUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userService.GetByIdAsync(request.Id);
        if (user == null)
        {
            return NotFound<string>("User not found.");
        }
        request.Adapt(user);

        var result = await _userService.EditAsync(user);
        if (result)
        {
            return Success("User updated successfully.");
        }
        else
        {
            return NotFound<string>("Failed to update.");
        }
    }
}
