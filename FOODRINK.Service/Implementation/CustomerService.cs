using FOODRINK.Data.Entities.Models;
using FOODRINK.Infrastructure.Interface;

namespace FOODRINK.Service.Implementation;
public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    public CustomerService(ICustomerRepository userRepository)
    {
        _customerRepository = userRepository;
    }

    public async Task<string> AddAsync(User customer)
    {
        // check if customer already exists
        var temp = _customerRepository.GetByIdAsync(customer.Id);
        if (temp != null)
        {
            return "customer exists";
        }

        // add customer
        await _customerRepository.AddAsync(customer);
        return "customer added";
    }

    public async Task EditAsync(User customer)
    {
        await _customerRepository.UpdateAsync(customer);
    }

    public Task<List<User>> GetAll()
    {
        var result = _customerRepository.GetCustomersListAsync();
        if (result == null)
        {
            Console.Write("error");
        }
        return result;
    }
    public Task<User> GetByIdAsync(int id)
    {
        return _customerRepository.GetByIdAsync(id);
    }
    public Task DeleteCustomerAsync(User customer)
    {
        var trans = _customerRepository.BeginTransaction();
        return _customerRepository.DeleteCustomerAsync(customer);
    }
}
