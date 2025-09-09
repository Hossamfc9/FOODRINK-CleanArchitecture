using FluentValidation;
using FOODRINK.Core.Features.Customer.Commands.Models;
using FOODRINK.Service;

namespace FOODRINK.Core.Features.Customer.Commands.Validations;
public class EditCustomerValidator : AbstractValidator<EditCustomerCommand>
{
    private readonly ICustomerService _customerService;
    public EditCustomerValidator(ICustomerService customerService)
    {
        _customerService = customerService;
        ApplyValidationRules();
    }
    public void ApplyValidationRules()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required.")
            .NotNull().WithMessage("Id cannot be null.");
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First Name is required.")
            .NotNull().WithMessage("First Name cannot be null.")
            .Length(2, 50).WithMessage("First Name must be between 2 and 50 characters.");
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last Name is required.")
            .NotNull().WithMessage("Last Name cannot be null.")
            .Length(2, 50).WithMessage("Last Name must be between 2 and 50 characters.");
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone Number is required.")
            .NotNull().WithMessage("Phone Number cannot be null.")
            .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Phone Number must be a valid international format.");
        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Email must be a valid email address.");
    }
}
