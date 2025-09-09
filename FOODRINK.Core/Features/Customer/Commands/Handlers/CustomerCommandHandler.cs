using FOODRINK.Core.Bases;
using FOODRINK.Core.Features.Customer.Commands.Models;
using FOODRINK.Core.Resources;
using FOODRINK.Data.Entities.Models;
using FOODRINK.Service;
using Mapster;
using MediatR;
using Microsoft.Extensions.Localization;

namespace FOODRINK.Core.Features.Customer.Commands.Handlers;
public class CustomerCommandHandler : ResponseHandler,
             IRequestHandler<AddCustomerCommand, Response<string>>,
             IRequestHandler<EditCustomerCommand, Response<string>>,
             IRequestHandler<DeleteCustomerCommand, Response<string>>

{
    #region Fields
    private readonly ICustomerService _customerService;
    private readonly IStringLocalizer<SharedResources> _sharedResources;
    #endregion

    #region Constructors
    public CustomerCommandHandler(ICustomerService customerService, IStringLocalizer<SharedResources> sharedResources) : base(sharedResources)
    {
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _sharedResources = sharedResources;
    }
    #endregion

    #region Handle Methods
    public async Task<Response<string>> Handle(AddCustomerCommand request, CancellationToken cancellationToken)
    {
        // mapping request to entity
        var student = request.Adapt<User>();

        // add customer
        var result = await _customerService.AddAsync(student);

        // check conditions
        if (result == "Exist")
        {
            return UnprocessableEntity<string>("Customer already exists.");
        }
        else
        {
            return Created(result, "Customer added successfully.");
        }
    }

    public async Task<Response<string>> Handle(EditCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerService.GetByIdAsync(request.Id);
        if (customer == null)
        {
            NotFound<string>("Customer is not found");
        }
        var mapper = request.Adapt<User>();

        await _customerService.EditAsync(mapper);
        return Success("Customer updated successfully.");
    }

    public async Task<Response<string>> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerService.GetByIdAsync(request.Id);
        await _customerService.DeleteCustomerAsync(customer);
        return Success("Customer deleted successfully.");
    }
    #endregion
}
