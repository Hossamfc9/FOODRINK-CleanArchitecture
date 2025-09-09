using FOODRINK.Data.Entities.Models;

namespace FOODRINK.Infrastructure.Interface;
public interface IUserRepository : IRepository<User>
{
    public Task<List<User>> GetAllAsync();
}
