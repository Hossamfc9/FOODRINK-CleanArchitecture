using FluentValidation;
using FOODRINK.Core.Features.Customer.Commands.Models;
using FOODRINK.Core.Resources;
using Microsoft.Extensions.Localization;

namespace FOODRINK.Core.Features.Customer.Commands.Validations;
public class AddCustomerValidator : AbstractValidator<AddCustomerCommand>
{
    #region Fields
    private readonly IStringLocalizer<SharedResources> _sharedResources;
    #endregion
    #region Constructors    
    public AddCustomerValidator(IStringLocalizer<SharedResources> sharedResources)
    {
        _sharedResources = sharedResources;
        ApplyValidations();
    }
    #endregion
    #region Actions
    public void ApplyValidations()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MaximumLength(100).WithMessage("Full name must not exceed 100 characters.");
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Phone number is not valid.");
    }
    #endregion
}
