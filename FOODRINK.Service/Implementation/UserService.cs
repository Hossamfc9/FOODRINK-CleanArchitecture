using FOODRINK.Data.Entities.Models;
using FOODRINK.Data.Helpers;
using FOODRINK.Infrastructure.Interface;
using Microsoft.AspNetCore.Identity;

namespace FOODRINK.Service.Implementation;
public class UserService : IUserService
{
    public UserManager<User> _userManager { get; }
    public IUserRepository _userRepository { get; }
    public UserService(UserManager<User> userManager, IUserRepository userRepository)
    {
        _userManager = userManager;
        _userRepository = userRepository;
    }
    public async Task<bool> AddAsync(User model)
    {
        await _userRepository.AddAsync(model);
        return true;
    }

    public async Task<bool> DeleteAsync(User customer)
    {
        var transaction = _userRepository.BeginTransaction();
        try
        {
            await _userRepository.DeleteAsync(customer);
            await transaction.CommitAsync();
            return true;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            return false;
        }
    }

    public async Task<bool> EditAsync(User customer)
    {
        await _userRepository.UpdateAsync(customer);
        return true;
    }

    public Task<List<User>> GetAll()
    {
        return _userRepository.GetAllAsync();
    }

    public async Task<User> GetByIdAsync(int id)
    {
        var result = await _userRepository.GetByIdAsync(id);
        if (result == null)
        {
            throw new Exception("User not found");
        }
        return result;
    }

    public IQueryable<User> GetAllQueryable()
    {
        return _userRepository.GetTableNoTracking();
    }
    public IQueryable<User> FilterUserPaginatedQueryable(UserOrderingEnum OrderBy, string Search)
    {
        var queryable = _userRepository.GetTableNoTracking();
        if (Search != null)
        {
            queryable = queryable.Where(u => u.FirstNameAr.Contains(Search));
        }
        switch (OrderBy)
        {
            case UserOrderingEnum.Id:
                queryable = queryable.OrderBy(u => u.Id);
                break;
            case UserOrderingEnum.UserName:
                queryable = queryable.OrderBy(u => u.UserName);
                break;
            case UserOrderingEnum.Name:
                queryable = queryable.OrderBy(u => u.FirstNameAr).ThenBy(u => u.LastNameAr);
                break;
        }

        return queryable;
    }
}
