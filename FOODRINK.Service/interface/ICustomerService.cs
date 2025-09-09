using FOODRINK.Data.Entities.Models;

namespace FOODRINK.Service;
public interface ICustomerService
{
    public Task<List<User>> GetAll();
    public Task<User> GetByIdAsync(int id);
    public Task<string> AddAsync(User customer);
    public Task EditAsync(User customer);
    public Task DeleteCustomerAsync(User customer);
}
