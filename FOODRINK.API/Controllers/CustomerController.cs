using FOODRINK.API.Base;
using FOODRINK.Core.Features.Customer.Commands.Models;
using FOODRINK.Core.Features.Customer.Queries.Models;
using FOODRINK.Data.AppMetaData;
using Microsoft.AspNetCore.Mvc;

namespace FOODRINK.API.Controllers;
[ApiController]
public class CustomerController : AppControllerBase
{
    [HttpGet(Router.CustomerRout.GetAll)]
    public async Task<IActionResult> GetCustomerList()
    {
        var response = await _mediator.Send(new GetCustomersQuery());
        return Ok(response);
    }
    [HttpGet(Router.CustomerRout.GetById)]
    public async Task<IActionResult> GetCustomerById(int id)
    {
        return NewResult(await _mediator.Send(new GetCustomerByIdQuery(id)));
    }
    [HttpPost(Router.CustomerRout.Add)]
    public async Task<IActionResult> AddCustomer([FromBody] AddCustomerCommand command)
    {
        return NewResult(await _mediator.Send(command));
    }
    [HttpPut(Router.CustomerRout.Edit)]
    public async Task<IActionResult> EditCustomer([FromBody] EditCustomerCommand command)
    {
        return NewResult(await _mediator.Send(command));
    }
    [HttpDelete(Router.CustomerRout.Delete)]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        return NewResult(await _mediator.Send(new DeleteCustomerCommand(id)));
    }
}
