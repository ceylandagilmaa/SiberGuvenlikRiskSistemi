namespace SiberGuvenlik.Core.Entities;

/// <summary>
/// Tüm veritabanı varlık sınıflarının türediği soyut temel sınıf.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
}
