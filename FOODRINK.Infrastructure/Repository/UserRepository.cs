using FOODRINK.Data.Entities.Models;
using FOODRINK.Infrastructure.Data;
using FOODRINK.Infrastructure.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FOODRINK.Infrastructure.Repository;

public class UserRepository : Repository<User>, IUserRepository
{
    private readonly Context _context;
    private readonly DbSet<User> _dbSet;
    private readonly UserManager<User> _userManager;

    public UserRepository(Context context, UserManager<User> userManager) : base(context)
    {
        _context = context;
        _dbSet = _context.Set<User>();
        _userManager = userManager;
    }

    public async Task<bool> AddAsync(User model)
    {
        var result = await _userManager.CreateAsync(model);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(model, model.Role.ToString());
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _dbSet.FindAsync(id);
        if (user != null)
        {
            _dbSet.Remove(user);
            return true;
        }
        return false;
    }

    public async Task<List<User>> Filter(Expression<Func<User, bool>> expr)
    {
        return await _dbSet
            .Where(expr)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<User> GetByIdAsync(int Id)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == Id);
    }

    public IQueryable<User> GetTableNoTracking()
    {
        return _dbSet.AsNoTracking();
    }

    public async Task<bool> IsExistAsync(int id)
    {
        return await _dbSet
            .AnyAsync(u => u.Id == id);
    }
}