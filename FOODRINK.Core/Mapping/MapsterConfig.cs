using FOODRINK.Core.Features.Common.Commands.Models;
using FOODRINK.Core.Features.Common.Queries.Response;
using FOODRINK.Core.Features.Customer.Commands.Models;
using FOODRINK.Core.Features.Customer.Queries.Response;
using FOODRINK.Data.Entities.Models;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace FOODRINK.Core.Mapping;
public static class MapsterConfig
{
    public static void Configure(this IServiceCollection services)
    {
        #region Customer
        TypeAdapterConfig<User, GetCustomerResponse>.NewConfig()
            .Map(dest => dest.FullName,
                 src => $"{src.Localize(src.FirstNameAr, src.FirstNameEn)} {src.Localize(src.LastNameAr, src.LastNameEn)}")
            .Map(dest => dest.PhoneNumber, src => src.PhoneNumber);

        TypeAdapterConfig<User, AddCustomerCommand>.NewConfig()
            .Map(dest => dest.FirstNameAr, src => src.FirstNameAr)
            .Map(dest => dest.FirstNameEn, src => src.FirstNameEn)
            .Map(dest => dest.LastNameAr, src => src.LastNameAr)
            .Map(dest => dest.LastNameEn, src => src.LastNameEn)
            .Map(dest => dest.PhoneNumber, src => src.PhoneNumber);

        TypeAdapterConfig<User, EditCustomerCommand>.NewConfig()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.FirstNameAr, src => src.FirstNameAr)
            .Map(dest => dest.FirstNameEn, src => src.FirstNameEn)
            .Map(dest => dest.LastNameAr, src => src.LastNameAr)
            .Map(dest => dest.LastNameEn, src => src.LastNameEn)
            .Map(dest => dest.PhoneNumber, src => src.PhoneNumber)
            .Map(dest => dest.Email, src => src.Email);

        TypeAdapterConfig<User, GetUserResponse>.NewConfig()
            .Map(dest => dest.FullName,
                 src => $"{src.Localize(src.FirstNameAr, src.FirstNameEn)} {src.Localize(src.LastNameAr, src.LastNameEn)}");

        TypeAdapterConfig<User, AddUserCommand>.NewConfig()
            .Map(dest => dest.FirstNameAr, src => src.FirstNameAr)
            .Map(dest => dest.FirstNameEn, src => src.FirstNameEn)
            .Map(dest => dest.LastNameAr, src => src.LastNameAr)
            .Map(dest => dest.LastNameEn, src => src.LastNameEn);

        TypeAdapterConfig<User, EditUserCommand>.NewConfig()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Username, src => src.UserName) // IdentityUser field
            .Map(dest => dest.FirstNameAr, src => src.FirstNameAr)
            .Map(dest => dest.FirstNameEn, src => src.FirstNameEn)
            .Map(dest => dest.LastNameAr, src => src.LastNameAr)
            .Map(dest => dest.LastNameEn, src => src.LastNameEn)
            .Map(dest => dest.Email, src => src.Email)
            .Map(dest => dest.PhoneNumber, src => src.PhoneNumber)
            .Map(dest => dest.ImageUrl, src => src.ImageUrl);
        #endregion
    }
}
