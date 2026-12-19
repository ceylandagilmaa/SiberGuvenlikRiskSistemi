namespace SiberGuvenlik.Core.Enums;

/// <summary>
/// Hesaplanan veya analiz edilen güvenlik riskinin ciddiyet düzeyini belirtir.
/// </summary>
public enum RiskSeviyesi
{
    Dusuk = 1,
    Orta = 2,
    Yuksek = 3,
    Kritik = 4
}

/// <summary>
/// Bir risk kaydının yaşam döngüsü durumunu temsil eder.
/// </summary>
public enum RiskDurumu
{
    Acik = 1,
    Inceleniyor = 2,
    Cozuldu = 3,
    KabulEdildi = 4
}

/// <summary>
/// İzlenen bilgi varlığının türünü belirtir.
/// </summary>
public enum VarlikTuru
{
    KisiselBilgisayar = 1,
    Sunucu = 2,
    WebUygulamasi = 3,
    EpostaHesabi = 4,
    AgCihazi = 5,
    MobilCihaz = 6
}

/// <summary>
/// C# analiz motorları tarafından gerçekleştirilen analiz türünü belirtir.
/// </summary>
public enum AnalizTuru
{
    ParolaGuvenlik = 1,
    OltalamaMetni = 2,
    SistemDurumKontrolu = 3
}
