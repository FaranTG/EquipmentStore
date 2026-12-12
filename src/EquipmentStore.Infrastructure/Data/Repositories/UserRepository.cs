using EquipmentStore.Core.Entities;
using EquipmentStore.Core.Interfaces.Repositories;
using EquipmentStore.Infrastructure.Data.Context;
using EquipmentStore.Infrastructure.Data.Extensions;
using EquipmentStore.Shared.DTOs.Filter;
using EquipmentStore.Shared.DTOs.User;
using EquipmentStore.Shared.Responses;
using Microsoft.EntityFrameworkCore;

namespace EquipmentStore.Infrastructure.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResponse<UserInfo>> GetPagedAsync(
        PaginationFilter filter,
        CancellationToken ct = default)
    {
        IQueryable<User> query = _context.Users.AsNoTracking();

        int totalCount = await query.CountAsync(ct);

        UserInfo[] items = await query
            .OrderBy(u => u.Id)
            .ApplyPagination(filter)
            .Select(u => new UserInfo
            (
                u.Id,
                u.Name,
                u.Phone,
                u.Email,
                u.Role,
                u.IsApproved,
                u.CreatedAt
            ))
            .ToArrayAsync(ct);

        return new PagedResponse<UserInfo>(items, totalCount);
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        string lowerEmail = email.ToLower();

        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == lowerEmail, ct);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
    {
        string lowerEmail = email.ToLower();

        return await _context.Users
            .AsNoTracking()
            .AnyAsync(u => u.Email.ToLower() == lowerEmail, ct);
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
    }
}