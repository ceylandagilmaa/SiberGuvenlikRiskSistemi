using Microsoft.EntityFrameworkCore;
using SiberGuvenlik.Core.Entities;
using SiberGuvenlik.Core.Enums;

namespace SiberGuvenlik.Data;

/// <summary>
/// İlk çalıştırmada SQLite veritabanını oluşturur ve örnek başlangıç verilerini ekler.
/// </summary>
public static class DatabaseInitializer
{
    public static async Task BaslatVeOrnekVeriEkleAsync(Func<AppDbContext> contextFactory)
    {
        await using var db = contextFactory();
        await db.Database.EnsureCreatedAsync();

        if (await db.RiskKategorileri.AnyAsync())
            return;

        var kategoriler = new List<RiskKategorisi>
        {
            new() { Ad = "Kimlik ve Parola Güvenliği", Aciklama = "Zayıf parola, 2FA eksikliği ve hesap güvenliği riskleri" },
            new() { Ad = "Sosyal Mühendislik ve Oltalama", Aciklama = "Phishing e-posta, sahte link ve insan faktörü riskleri" },
            new() { Ad = "Ağ ve Bağlantı Güvenliği", Aciklama = "Güvensiz Wi-Fi, açık portlar ve şifresiz trafik riskleri" },
            new() { Ad = "Yazılım ve Yama Yönetimi", Aciklama = "Güncel olmayan işletim sistemi ve uygulama zafiyetleri" },
            new() { Ad = "Veri Yedekleme ve Süreklilik", Aciklama = "Yedek eksikliği ve fidye yazılımına karşı hazırlık riskleri" }
        };

        await db.RiskKategorileri.AddRangeAsync(kategoriler);
        await db.SaveChangesAsync();

        var varliklar = new List<Varlik>
        {
            new() { Ad = "Öğrenci Dizüstü Bilgisayarı", Tur = VarlikTuru.KisiselBilgisayar, KritiklikDerecesi = 5, Sahip = "Kişisel", Aciklama = "Günlük geliştirme ve ders projeleri bilgisayarı" },
            new() { Ad = "Ana E-posta & GitHub Hesabı", Tur = VarlikTuru.EpostaHesabi, KritiklikDerecesi = 5, Sahip = "Kişisel", Aciklama = "Akademik ve geliştirici hesapları" },
            new() { Ad = "Ev Wi-Fi Yönlendirici", Tur = VarlikTuru.AgCihazi, KritiklikDerecesi = 4, Sahip = "Ev Ağı", Aciklama = "İnternet çıkış noktası modem/router" },
            new() { Ad = "Proje Demo Sunucusu", Tur = VarlikTuru.Sunucu, KritiklikDerecesi = 4, Sahip = "Lab", Aciklama = "Yerel test ve veri tabanı ortamı" }
        };

        await db.Varliklar.AddRangeAsync(varliklar);
        await db.SaveChangesAsync();

        var riskler = new List<RiskKaydi>
        {
            new()
            {
                Baslik = "E-posta hesabında 2FA etkin değil",
                Aciklama = "Ana e-posta hesabına yalnızca parola ile giriş yapılabiliyor; parola sızıntısında tüm bağlı hesaplar risk altında.",
                Olasilik = 4,
                Etki = 5,
                Durum = RiskDurumu.Acik,
                CozumOnerisi = "Authenticator uygulaması tabanlı İki Aşamalı Doğrulama (2FA) etkinleştirilmeli.",
                VarlikId = varliklar[1].Id,
                RiskKategorisiId = kategoriler[0].Id
            },
            new()
            {
                Baslik = "Yedekleme planı oluşturulmamış",
                Aciklama = "Proje ve kişisel belgeler yalnızca bilgisayarın yerel diskinde tutuluyor.",
                Olasilik = 3,
                Etki = 5,
                Durum = RiskDurumu.Inceleniyor,
                CozumOnerisi = "Haftalık harici disk veya şifreli bulut yedeklemesi planlanmalı.",
                VarlikId = varliklar[0].Id,
                RiskKategorisiId = kategoriler[4].Id
            },
            new()
            {
                Baslik = "Modem arayüzünde varsayılan yönetim parolası",
                Aciklama = "Ev yönlendirici arayüzünde güçlü ve benzersiz bir yönetici şifresi tanımlanmalı.",
                Olasilik = 3,
                Etki = 4,
                Durum = RiskDurumu.Acik,
                CozumOnerisi = "WPA2/WPA3 doğrulaması ve 14+ karakterli modem arayüz parolası ayarlanmalı.",
                VarlikId = varliklar[2].Id,
                RiskKategorisiId = kategoriler[2].Id
            },
            new()
            {
                Baslik = "Tarayıcı ve eklenti güncellemeleri gecikmiş",
                Aciklama = "Test sunucusunda kullanılan yardımcı araçlar en son güvenlik yamalarına sahip değil.",
                Olasilik = 2,
                Etki = 3,
                Durum = RiskDurumu.Cozuldu,
                CozumOnerisi = "Otomatik güvenlik yamaları aktif edildi.",
                VarlikId = varliklar[3].Id,
                RiskKategorisiId = kategoriler[3].Id
            }
        };

        await db.RiskKayitlari.AddRangeAsync(riskler);
        await db.SaveChangesAsync();
    }
}
