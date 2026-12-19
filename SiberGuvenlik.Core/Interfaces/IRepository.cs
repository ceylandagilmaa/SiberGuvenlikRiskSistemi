using SiberGuvenlik.Core.Entities;

namespace SiberGuvenlik.Core.Interfaces;

/// <summary>
/// Tüm veri erişim depoları için generic CRUD sözleşmesi.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<List<T>> TumunuGetirAsync();
    Task<T?> IdIleGetirAsync(int id);
    Task<T> EkleAsync(T entity);
    Task GuncelleAsync(T entity);
    Task SilAsync(int id);
}
