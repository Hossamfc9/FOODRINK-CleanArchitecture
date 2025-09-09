using FOODRINK.Core.Bases;
using FOODRINK.Core.Features.Customer.Queries.Models;
using FOODRINK.Core.Features.Customer.Queries.Response;
using FOODRINK.Core.Resources;
using FOODRINK.Service;
using Mapster;
using MediatR;
using Microsoft.Extensions.Localization;

namespace FOODRINK.Core.Features.Customer.Queries.Handlers;
public class CustomerQueryHandler : ResponseHandler,
        IRequestHandler<GetCustomersQuery, Response<List<GetCustomerResponse>>>,
        IRequestHandler<GetCustomerByIdQuery, Response<GetCustomerResponse>>
{
    #region Fields
    private readonly ICustomerService _customerService;
    private readonly IStringLocalizer<SharedResources> _sharedResources;
    #endregion
    public CustomerQueryHandler(ICustomerService customerService, IStringLocalizer<SharedResources> sharedResources) : base(sharedResources)
    {
        _customerService = customerService;
        _sharedResources = sharedResources;
    }
    public async Task<Response<List<GetCustomerResponse>>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var customerList = await _customerService.GetAll();

        var result = customerList.Adapt<List<GetCustomerResponse>>();
        return Success(result);
    }

    public async Task<Response<GetCustomerResponse>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _customerService.GetByIdAsync(request.Id);
        if (customer == null)
            return NotFound<GetCustomerResponse>($"Customer with ID {request.Id} not found.");

        var result = customer.Adapt<GetCustomerResponse>();
        return Success(result);
    }
}
