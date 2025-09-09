using FOODRINK.API.Base;
using FOODRINK.Core.Features.Common.Commands.Models;
using FOODRINK.Core.Features.Common.Queries.Models;
using FOODRINK.Data.AppMetaData;
using Microsoft.AspNetCore.Mvc;

namespace FOODRINK.API.Controllers;

[ApiController]
public class UserController : AppControllerBase
{
    [HttpPost(Router.UserRout.GetAll)]
    public async Task<IActionResult> CreateUser([FromForm] AddUserCommand command)
    {
        return NewResult(await _mediator.Send(command));
    }
    [HttpGet(Router.UserRout.GetAll)]
    public async Task<IActionResult> GetUserList()
    {
        var response = await _mediator.Send(new GetUsersQuery());
        if (response.Succeeded)
        {
            return Ok(response);
        }
        else
        {
            return BadRequest(response);
        }
    }
    [HttpGet(Router.UserRout.GetAllPaginated)]
    public async Task<IActionResult> GetUserPaginatedList([FromQuery] GetUsersPaginatedQuery query)
    {
        var response = await _mediator.Send(query);
        if (response.Succeeded)
        {
            return Ok(response);
        }
        else
        {
            return BadRequest(response);
        }
    }
    [HttpPut(Router.UserRout.Edit)]
    public async Task<IActionResult> EditUser([FromForm] EditUserCommand command)
    {
        return NewResult(await _mediator.Send(command));
    }
}
