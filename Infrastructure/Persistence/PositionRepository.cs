using System.Runtime.CompilerServices;
using Infrastructure.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class PositionRepository(AppDbContext context) : IPositionRepository
{
    public async Task Create(Position entity)
    {
        await context.Positions.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        var position = await context.Positions.FirstOrDefaultAsync(x => x.Id == id);
        if (position == null) return;
        context.Positions.Remove(position);
        await context.SaveChangesAsync();
    }

    public async Task<Position?> GetByIdAsync(int id)
    {
        return await context.Positions.FindAsync(id);
    }

    public async Task<IEnumerable<Position>> GetsAsync()
    {
        return await context.Positions.ToListAsync();
    }
    public async Task UpdateAsync(int? id, Position entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var existingPosition = await context.Positions
            .FirstOrDefaultAsync(x => x.Id == id) ?? throw new KeyNotFoundException($"Không tìm thấy Position với Id = {id}");

        // CHỈ CẬP NHẬT CÁC TRƯỜNG ĐƯỢC PHÉP
        existingPosition.Name = entity.Name;

        // ... thêm các field khác, KHÔNG ĐỘNG VÀO Id

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new InvalidOperationException("Dữ liệu đã bị thay đổi.", ex);
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Lỗi cập nhật CSDL.", ex);
        }
    }

}
