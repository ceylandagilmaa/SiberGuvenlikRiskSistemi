using SiberGuvenlik.Core.Entities;
using SiberGuvenlik.Core.Interfaces;
using SiberGuvenlik.Core.Models;

namespace SiberGuvenlik.Core.Services;

/// <summary>
/// Siber güvenlik farkındalık soru bankasını, puanlamayı ve seviye rozetlerini yönetir.
/// </summary>
public class FarkindalikTestServisi : IFarkindalikTestServisi
{
    private readonly IRepository<FarkindalikTestSonucu> _testRepo;

    private static readonly IReadOnlyList<FarkindalikSorusu> SoruBankasi =
    [
        new FarkindalikSorusu
        {
            Id = 1,
            Kategori = "Oltalama (Phishing)",
            Senaryo = "Bankanızdan gelmiş gibi görünen bir e-posta 'Hesabınız 2 saat içinde kapatılacak, hemen doğrulayın' diyerek bir link paylaşıyor. İlk ne yapmalısınız?",
            Secenekler =
            [
                "Hemen linke tıklayıp şifremi girerek hesabımı kurtarırım.",
                "Linke tıklamam; bankanın resmi uygulamasından veya adresini kendim yazarak kontrol ederim.",
                "E-postayı arkadaşlarıma yönlendirip onların da bakmasını isterim.",
                "Göndericiye yanıt verip TC kimlik numaramı yazarım."
            ],
            DogruSecenekIndeksi = 1,
            Aciklama = "Sahte aciliyet hissi oltalama saldırılarının en yaygın taktiğidir. Daima resmi kanaldan bağımsız doğrulama yapılmalıdır."
        },
        new FarkindalikSorusu
        {
            Id = 2,
            Kategori = "Kimlik Doğrulama",
            Senaryo = "E-posta ve GitHub hesaplarınızda yalnızca güçlü bir parola kullanmak yerine İki Aşamalı Doğrulama (2FA) açmanızın temel faydası nedir?",
            Secenekler =
            [
                "İnternet hızını artırır.",
                "Parolanız sızsa bile ikinci doğrulama adımı olmadan saldırganın giriş yapmasını zorlaştırır.",
                "Parola belirleme zorunluluğunu tamamen ortadan kaldırır.",
                "Bilgisayarı virüslere karşı tek başına korur."
            ],
            DogruSecenekIndeksi = 1,
            Aciklama = "2FA, parola ele geçirilse dahi ikinci bir doğrulama faktörü (Authenticator/anahtar) isteyerek hesap güvenliğini katlar."
        },
        new FarkindalikSorusu
        {
            Id = 3,
            Kategori = "Ağ Güvenliği",
            Senaryo = "Bir kafede şifresiz (herkese açık) Wi-Fi ağına bağlandığınızda aşağıdakilerden hangisini yapmanız en risklidir?",
            Secenekler =
            [
                "Genel haber sitelerini okumak",
                "Hava durumu uygulamasına bakmak",
                "VPN veya şifreli bağlantı doğrulaması olmadan banka/e-devlet oturumu açmak",
                "Ekran parlaklığını azaltmak"
            ],
            DogruSecenekIndeksi = 2,
            Aciklama = "Ortak ağlarda Ortadaki Adam (MITM) ve sahte erişim noktası riskleri yüksektir; hassas işlemler mobil veri veya güvenilir VPN ile yapılmalıdır."
        },
        new FarkindalikSorusu
        {
            Id = 4,
            Kategori = "Parola Hijyeni",
            Senaryo = "Birden fazla web sitesinde aynı parolayı kullanmanın en büyük tehlikesi nedir?",
            Secenekler =
            [
                "Bir site veri ihlaline uğradığında saldırganlar aynı parola ile diğer hesaplarınıza da girebilir (Credential Stuffing).",
                "Tarayıcı daha fazla RAM tüketir.",
                "Web siteleri daha yavaş açılır.",
                "Sadece kurumsal şirketler için risklidir, bireyleri etkilemez."
            ],
            DogruSecenekIndeksi = 0,
            Aciklama = "Sızan bir parolanın diğer servislerde otomatik denenmesi (Credential Stuffing) en yaygın hesap ele geçirme yöntemlerindendir."
        },
        new FarkindalikSorusu
        {
            Id = 5,
            Kategori = "Fiziksel / Donanım Güvenliği",
            Senaryo = "Okul koridorunda veya otoparkta sahipsiz bir USB bellek buldunuz. İçinde kimin olduğu yazmıyor. Ne yapmalısınız?",
            Secenekler =
            [
                "Kendi bilgisayarıma takıp kimin dosyaları olduğuna bakarım.",
                "Sadece fotoğraf var mı diye kontrol edip çıkarırım.",
                "Bilgisayara kesinlikle takmam; güvenliğe veya idareye teslim ederim.",
                "İnterneti kapatıp takarsam sorun olmaz."
            ],
            DogruSecenekIndeksi = 2,
            Aciklama = "USB Drop saldırılarında zararlı yazılımlar veya klavye enjeksiyon cihazları (BadUSB) internet kapalıyken bile sistemi enfekte edebilir."
        },
        new FarkindalikSorusu
        {
            Id = 6,
            Kategori = "Yazılım Güncellemeleri",
            Senaryo = "İşletim sistemi ve tarayıcı güncellemelerini ertelemek neden ciddi bir güvenlik riski oluşturur?",
            Secenekler =
            [
                "Sadece arayüz temasını eskide bırakır.",
                "Bilinen ve yaması yayınlanmış güvenlik açıklarının saldırganlarca istismar edilmesine kapı aralar.",
                "Dosyaları otomatik siler.",
                "Antivirüs programını devre dışı bırakır."
            ],
            DogruSecenekIndeksi = 1,
            Aciklama = "Güncellemeler bilinen CVE güvenlik açıklarını kapatır; yamalanmamış sistemler otomatik tarama araçlarının ilk hedefidir."
        },
        new FarkindalikSorusu
        {
            Id = 7,
            Kategori = "Yedekleme & Fidye Yazılımı",
            Senaryo = "Fidye yazılımı (Ransomware) saldırısına karşı en etkili kurtarma güvencesi aşağıdakilerden hangisidir?",
            Secenekler =
            [
                "Dosyaları aynı diskte başka bir klasöre kopyalamak",
                "Düzenli aralıklarla çevrimdışı/izole ortama yedekleme yapmak (3-2-1 kuralı)",
                "Masaüstünü düzenli tutmak",
                "Sadece gizli sekme kullanmak"
            ],
            DogruSecenekIndeksi = 1,
            Aciklama = "Bilgisayara sürekli bağlı olmayan (çevrimdışı veya sürüm korumalı bulut) yedekler sayesinde fidye ödemeden sistem kurtarılabilir."
        },
        new FarkindalikSorusu
        {
            Id = 8,
            Kategori = "Sosyal Mühendislik",
            Senaryo = "Kendini BT destek ekibinden tanıtan biri telefonla arayıp 'acil güncelleme için ekran paylaşım kodu veya SMS onay kodu' istiyor. Doğru tepki nedir?",
            Secenekler =
            [
                "Kurum içi olduğu için hemen kodu söylerim.",
                "Yalnızca ilk 3 hanesini veririm.",
                "Kodu paylaşmam; telefonu kapatıp resmi kurum numarasından durumu teyit ederim.",
                "E-posta ile göndermesini isterim."
            ],
            DogruSecenekIndeksi = 2,
            Aciklama = "Hiçbir gerçek BT destek birimi telefonla tek kullanımlık doğrulama kodu veya parola istemez."
        }
    ];

    public FarkindalikTestServisi(IRepository<FarkindalikTestSonucu> testRepo)
    {
        _testRepo = testRepo;
    }

    public IReadOnlyList<FarkindalikSorusu> SorulariGetir() => SoruBankasi;

    public string RozetHesapla(int puan) => puan switch
    {
        >= 88 => "Siber Kalkan Uzmanı",
        >= 70 => "Bilinçli Kullanıcı",
        >= 50 => "Gelişmekte Olan Farkındalık",
        _ => "Temel Eğitim Önerilir"
    };

    public async Task<FarkindalikTestSonucu> SonucKaydetAsync(string katilimciAdi, int dogruSayisi, int toplamSoru)
    {
        int puan = toplamSoru > 0 ? (int)Math.Round(dogruSayisi * 100.0 / toplamSoru) : 0;
        var sonuc = new FarkindalikTestSonucu
        {
            KatilimciAdi = katilimciAdi,
            DogruSayisi = dogruSayisi,
            ToplamSoru = toplamSoru,
            Puan = puan,
            SeviyeRozeti = RozetHesapla(puan)
        };

        return await _testRepo.EkleAsync(sonuc);
    }

    public async Task<List<FarkindalikTestSonucu>> GecmisSonuclariGetirAsync()
    {
        var liste = await _testRepo.TumunuGetirAsync();
        return liste.OrderByDescending(s => s.OlusturmaTarihi).ToList();
    }
}
