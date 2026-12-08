using System;
using System.Collections.Generic;



interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"[BİLDİRİM] {mesaj}");
    }
}



abstract class Cihaz
{
    public int Kimlik { get; set; }
    public string Ad { get; set; }
    public bool AcikMi { get; protected set; }

    protected Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public virtual void Ac()
    {
        AcikMi = true;
    }

    public virtual void Kapat()
    {
        AcikMi = false;
    }

    public virtual void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {GetType().Name} | Durum: {(AcikMi ? "Açık" : "Kapalı")}");
    }
}

interface IAyarlanabilir
{
    
    string AyarMetni { get; }

    // Ayar başarılıysa true döner; değilse hata mesajını verir.
    bool Ayarla(int hedefDeger, out string hata);
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    public string AyarMetni => $"%{Parlaklik} parlaklığa";

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public bool Ayarla(int hedefDeger, out string hata)
    {
        if (!AcikMi)
        {
            hata = "Lamba açık değildir. Önce lambayı açınız.";
            return false;
        }

        if (hedefDeger < 1 || hedefDeger > 100)
        {
            hata = "Hedef parlaklık 1 ile 100 arasında olmalıdır.";
            return false;
        }

        Parlaklik = hedefDeger;
        hata = "";
        return true;
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {(AcikMi ? "Açık" : "Kapalı")} | Parlaklık: %{Parlaklik}");
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }

    public string AyarMetni => $"{HedefSicaklik} dereceye";

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public bool Ayarla(int hedefDeger, out string hata)
    {
        if (!AcikMi)
        {
            hata = "Klima açık değildir. Önce klimayı açınız.";
            return false;
        }

        if (hedefDeger < 16 || hedefDeger > 30)
        {
            hata = "Hedef sıcaklık 16 ile 30 derece arasında olmalıdır.";
            return false;
        }

        HedefSicaklik = hedefDeger;
        hata = "";
        return true;
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {(AcikMi ? "Açık" : "Kapalı")} | Hedef sıcaklık: {HedefSicaklik}°C");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {(AcikMi ? "Açık" : "Kapalı")}");
    }
}

// ---------------- Cihaz Yönetimi ----------------

class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar = new List<Cihaz>();
    private readonly IBildirimServisi bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        this.bildirimServisi = bildirimServisi;
    }

    public Cihaz? CihazBul(int kimlik)
    {
        return cihazlar.Find(c => c.Kimlik == kimlik);
    }

    public void CihazEkle(Cihaz cihaz)
    {
        if (CihazBul(cihaz.Kimlik) != null)
        {
            Console.WriteLine("Bu kimliğe sahip bir cihaz zaten var.");
            return;
        }

        cihazlar.Add(cihaz);
        bildirimServisi.BildirimGonder($"{cihaz.Ad} eklendi.");
    }

    public void CihazlariListele()
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Kayıtlı cihaz yok.");
            return;
        }

        foreach (Cihaz cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
        }
    }

    public void CihazAc(int kimlik)
    {
        Cihaz? cihaz = BulVeyaUyar(kimlik);
        if (cihaz == null) return;

        if (cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} zaten açık.");
            return;
        }

        cihaz.Ac();
        bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz? cihaz = BulVeyaUyar(kimlik);
        if (cihaz == null) return;

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} zaten kapalı.");
            return;
        }

        cihaz.Kapat();
        bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
    }

    // Cihaz yoksa veya ayarlanamıyorsa nedenini yazar.
    public bool AyarlanabilirMi(int kimlik)
    {
        Cihaz? cihaz = BulVeyaUyar(kimlik);
        if (cihaz == null) return false;

        if (cihaz is not IAyarlanabilir)
        {
            Console.WriteLine("Bu cihaz ayarlanabilir değildir.");
            return false;
        }

        return true;
    }

    public void CihazAyarla(int kimlik, int hedefDeger)
    {
        if (!AyarlanabilirMi(kimlik)) return;

        Cihaz cihaz = CihazBul(kimlik)!;
        IAyarlanabilir ayarlanabilir = (IAyarlanabilir)cihaz;

        if (!ayarlanabilir.Ayarla(hedefDeger, out string hata))
        {
            Console.WriteLine(hata);
            return;
        }

        bildirimServisi.BildirimGonder($"{cihaz.Ad} {ayarlanabilir.AyarMetni} ayarlandı.");
    }

    private Cihaz? BulVeyaUyar(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadı.");
        }

        return cihaz;
    }
}

// ---------------- Menü ----------------

class Program
{
    static void Main()
    {
        
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

        while (true)
        {
            Console.WriteLine("\n--- AKILLI EV SİSTEMİ ---");
            Console.WriteLine("1 - Cihazları Listele");
            Console.WriteLine("2 - Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Aç");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");

            string? secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    yonetici.CihazlariListele();
                    break;
                case "2":
                    CihazEkle(yonetici);
                    break;
                case "3":
                    if (KimlikOku(out int acilacak))
                    {
                        yonetici.CihazAc(acilacak);
                    }
                    break;
                case "4":
                    if (KimlikOku(out int kapatilacak))
                    {
                        yonetici.CihazKapat(kapatilacak);
                    }
                    break;
                case "5":
                    CihazAyarla(yonetici);
                    break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Geçersiz seçim.");
                    break;
            }
        }
    }

    static bool KimlikOku(out int kimlik)
    {
        Console.Write("Cihaz kimliği: ");

        if (int.TryParse(Console.ReadLine(), out kimlik))
        {
            return true;
        }

        Console.WriteLine("Kimlik bir tam sayı olmalıdır.");
        return false;
    }

    static void CihazEkle(CihazYoneticisi yonetici)
    {
        Console.Write("Cihaz türü (1 - Lamba, 2 - Klima, 3 - Güvenlik Sistemi): ");
        string? tur = Console.ReadLine();

        if (tur != "1" && tur != "2" && tur != "3")
        {
            Console.WriteLine("Geçersiz cihaz türü.");
            return;
        }

        if (!KimlikOku(out int kimlik)) return;

        if (yonetici.CihazBul(kimlik) != null)
        {
            Console.WriteLine("Bu kimliğe sahip bir cihaz zaten var.");
            return;
        }

        Console.Write("Cihaz adı: ");
        string? ad = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Cihaz adı boş olamaz.");
            return;
        }

        Cihaz yeniCihaz;

        if (tur == "1")
        {
            yeniCihaz = new Lamba(kimlik, ad);
        }
        else if (tur == "2")
        {
            yeniCihaz = new Klima(kimlik, ad);
        }
        else
        {
            yeniCihaz = new GuvenlikSistemi(kimlik, ad);
        }

        yonetici.CihazEkle(yeniCihaz);
    }

    static void CihazAyarla(CihazYoneticisi yonetici)
    {
        if (!KimlikOku(out int kimlik)) return;
        if (!yonetici.AyarlanabilirMi(kimlik)) return;

        Console.Write("Yeni değer (Lamba: 1-100, Klima: 16-30): ");

        if (!int.TryParse(Console.ReadLine(), out int deger))
        {
            Console.WriteLine("Geçersiz değer. Mevcut ayar korundu.");
            return;
        }

        yonetici.CihazAyarla(kimlik, deger);
    }
}