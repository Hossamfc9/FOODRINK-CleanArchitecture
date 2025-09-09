using FOODRINK.Data.Entities.Models;

namespace FOODRINK.Infrastructure.Interface;
public interface ICustomerRepository : IRepository<User>
{
    public Task<List<User>> GetCustomersListAsync();
    public Task<User> GetByIdAsync(int id);
    public Task DeleteCustomerAsync(User customer);
    public object BeginTransaction();
}
