using FOODRINK.Data.Entities.Models;
using FOODRINK.Data.Helpers;

namespace FOODRINK.Service;
public interface IUserService
{
    public Task<List<User>> GetAll();
    public Task<User> GetByIdAsync(int id);
    public Task<bool> AddAsync(User customer);
    public Task<bool> EditAsync(User customer);
    public Task<bool> DeleteAsync(User customer);
    public IQueryable<User> GetAllQueryable();
    public IQueryable<User> FilterUserPaginatedQueryable(UserOrderingEnum OrderBy, string Search);
}
