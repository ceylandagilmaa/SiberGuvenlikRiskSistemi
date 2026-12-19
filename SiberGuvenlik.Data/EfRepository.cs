using Microsoft.EntityFrameworkCore;
using SiberGuvenlik.Core.Entities;
using SiberGuvenlik.Core.Interfaces;

namespace SiberGuvenlik.Data;

/// <summary>
/// Entity Framework Core tabanlı generic CRUD veri erişim sınıfı.
/// </summary>
public class EfRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly Func<AppDbContext> _contextFactory;

    public EfRepository(Func<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<T>> TumunuGetirAsync()
    {
        await using var db = _contextFactory();
        return await db.Set<T>().AsNoTracking().ToListAsync();
    }

    public async Task<T?> IdIleGetirAsync(int id)
    {
        await using var db = _contextFactory();
        return await db.Set<T>().FindAsync(id);
    }

    public async Task<T> EkleAsync(T entity)
    {
        await using var db = _contextFactory();
        await db.Set<T>().AddAsync(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task GuncelleAsync(T entity)
    {
        await using var db = _contextFactory();
        db.Set<T>().Update(entity);
        await db.SaveChangesAsync();
    }

    public async Task SilAsync(int id)
    {
        await using var db = _contextFactory();
        var kayit = await db.Set<T>().FindAsync(id);
        if (kayit is not null)
        {
            db.Set<T>().Remove(kayit);
            await db.SaveChangesAsync();
        }
    }
}
