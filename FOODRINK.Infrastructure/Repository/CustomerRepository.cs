using FOODRINK.Data.Entities.Enums;
using FOODRINK.Data.Entities.Models;
using FOODRINK.Infrastructure.Data;
using FOODRINK.Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;

namespace FOODRINK.Infrastructure.Repository;
public class CustomerRepository : Repository<User>, ICustomerRepository
{
    private readonly DbSet<User> _dbSet;

    public CustomerRepository(Context context) : base(context)
    {
        _dbSet = context.Set<User>();
    }
    public async Task<List<User>> GetCustomersListAsync() => await _dbSet.Where(u => u.Role == Role.Customer).ToListAsync();
    public async Task<User> GetByIdAsync(int id) => await _dbSet.FirstOrDefaultAsync(u => u.Id == id && u.Role == Role.Customer);
    public async Task AddCustomerAsync(User customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer), "Customer cannot be null");
        if (await _dbSet.AnyAsync(u => u.Id == customer.Id && u.Role == Role.Customer))
            throw new InvalidOperationException("Customer already exists");
        await _dbSet.AddAsync(customer);
        await _dbContext.SaveChangesAsync();
    }
    public async Task<bool> DeleteCustomerAsync(User customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer), "Customer cannot be null");
        var existingCustomer = await _dbSet.FirstOrDefaultAsync(u => u.Id == customer.Id && u.Role == Role.Customer);
        if (existingCustomer == null)
            throw new InvalidOperationException("Customer not found");
        _dbSet.Remove(existingCustomer);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    object ICustomerRepository.BeginTransaction()
    {
        return BeginTransaction();
    }

    Task ICustomerRepository.DeleteCustomerAsync(User customer)
    {
        return DeleteCustomerAsync(customer);
    }
}
