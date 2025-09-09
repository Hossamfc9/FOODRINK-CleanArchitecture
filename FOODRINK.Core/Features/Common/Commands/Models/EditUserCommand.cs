using FOODRINK.Core.Bases;
using MediatR;

namespace FOODRINK.Core.Features.Common.Commands.Models
{
    public class EditUserCommand : IRequest<Response<string>>
    {
        public int Id { get; set; }

        public string Username { get; set; }

        // Multilingual names (match entity structure)
        public string FirstNameAr { get; set; }
        public string FirstNameEn { get; set; }
        public string LastNameAr { get; set; }
        public string LastNameEn { get; set; }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public string? ImageUrl { get; set; }
    }
}
