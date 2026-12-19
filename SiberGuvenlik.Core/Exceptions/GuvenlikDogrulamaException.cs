namespace SiberGuvenlik.Core.Exceptions;

/// <summary>
/// İş kuralları ve girdi doğrulama kontrolleri başarısız olduğunda fırlatılan özel istisna sınıfı.
/// </summary>
public class GuvenlikDogrulamaException : Exception
{
    public GuvenlikDogrulamaException(string message) : base(message)
    {
    }

    public GuvenlikDogrulamaException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
