using System;
using System.Collections.Generic;

namespace AkilliEvSistemi
{
    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    public interface IAyarlanabilir
    {
        bool Ayarla(int deger);
    }

    public abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public bool Ac()
        {
            if (AcikMi)
            {
                return false;
            }

            AcikMi = true;
            return true;
        }

        public bool Kapat()
        {
            if (!AcikMi)
            {
                return false;
            }

            AcikMi = false;
            return true;
        }

        public virtual string BilgiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {GetType().Name} | Durum: {durum}";
        }
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50;
        }

        public bool Ayarla(int deger)
        {
            if (deger < 1 || deger > 100)
            {
                return false;
            }

            Parlaklik = deger;
            return true;
        }

        public override string BilgiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}";
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24;
        }

        public bool Ayarla(int deger)
        {
            if (deger < 16 || deger > 30)
            {
                return false;
            }

            HedefSicaklik = deger;
            return true;
        }

        public override string BilgiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C";
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }
    }

    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi;
            _cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Oturma Odası Kliması"),
                new GuvenlikSistemi(3, "Ana Kapı Alarmı")
            };
        }

        public Cihaz CihazBul(int kimlik)
        {
            foreach (Cihaz cihaz in _cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                {
                    return cihaz;
                }
            }

            return null;
        }

        public void CihazlariListele()
        {
            Console.WriteLine("\n--- Kayıtlı Cihazlar ---");
            if (_cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            foreach (Cihaz cihaz in _cihazlar)
            {
                Console.WriteLine(cihaz.BilgiGetir());
            }
        }

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (CihazBul(yeniCihaz.Kimlik) != null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut.");
                return;
            }

            _cihazlar.Add(yeniCihaz);
            _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
        }

        public void CihazAc(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                return;
            }

            if (cihaz.Ac())
            {
                _bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
            }
            else
            {
                Console.WriteLine($"{cihaz.Ad} zaten açık durumda.");
            }
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                return;
            }

            if (cihaz.Kapat())
            {
                _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
            }
            else
            {
                Console.WriteLine($"{cihaz.Ad} zaten kapalı durumda.");
            }
        }

        public void CihazAyarla(int kimlik, int yeniDeger)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                return;
            }

            if (cihaz is IAyarlanabilir ayarlanabilir)
            {
                if (ayarlanabilir.Ayarla(yeniDeger))
                {
                    if (cihaz is Lamba lamba)
                    {
                        _bildirimServisi.BildirimGonder($"{lamba.Ad} parlaklığı %{lamba.Parlaklik} olarak ayarlandı.");
                    }
                    else if (cihaz is Klima klima)
                    {
                        _bildirimServisi.BildirimGonder($"{klima.Ad} {klima.HedefSicaklik} dereceye ayarlandı.");
                    }
                }
                else
                {
                    if (cihaz is Lamba)
                    {
                        Console.WriteLine("Hata: Parlaklık 1 ile 100 arasında olmalıdır. Mevcut değer korundu.");
                    }
                    else if (cihaz is Klima)
                    {
                        Console.WriteLine("Hata: Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut değer korundu.");
                    }
                }
            }
            else
            {
                Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz değildir, yalnızca açılıp kapatılabilir.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n--- Evdeki Cihazları Yönetme Sistemi ---");
                Console.WriteLine("1. Cihazları Listele");
                Console.WriteLine("2. Yeni Cihaz Ekle");
                Console.WriteLine("3. Cihaz Aç");
                Console.WriteLine("4. Cihaz Kapat");
                Console.WriteLine("5. Cihaz Ayarla");
                Console.WriteLine("6. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;

                    case "2":
                        Console.Write("\nCihaz Kimliği (Sayı): ");
                        if (!int.TryParse(Console.ReadLine(), out int yeniKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                            break;
                        }

                        Console.Write("Cihaz Adı: ");
                        string yeniAd = Console.ReadLine();

                        Console.WriteLine("Cihaz Türünü Seçiniz (1: Lamba, 2: Klima, 3: GuvenlikSistemi): ");
                        string turSecim = Console.ReadLine();

                        Cihaz yeniCihaz = null;
                        if (turSecim == "1")
                        {
                            yeniCihaz = new Lamba(yeniKimlik, yeniAd);
                        }
                        else if (turSecim == "2")
                        {
                            yeniCihaz = new Klima(yeniKimlik, yeniAd);
                        }
                        else if (turSecim == "3")
                        {
                            yeniCihaz = new GuvenlikSistemi(yeniKimlik, yeniAd);
                        }
                        else
                        {
                            Console.WriteLine("Hata: Geçersiz cihaz türü seçtiniz.");
                            break;
                        }

                        yonetici.CihazEkle(yeniCihaz);
                        break;

                    case "3":
                        Console.Write("\nAçmak istediğiniz cihazın kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int acilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                            break;
                        }

                        yonetici.CihazAc(acilacakKimlik);
                        break;

                    case "4":
                        Console.Write("\nKapatmak istediğiniz cihazın kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int kapatilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                            break;
                        }

                        yonetici.CihazKapat(kapatilacakKimlik);
                        break;

                    case "5":
                        Console.Write("\nAyarlamak istediğiniz cihazın kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int ayarlanacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                            break;
                        }

                        Cihaz secilenCihaz = yonetici.CihazBul(ayarlanacakKimlik);
                        if (secilenCihaz == null)
                        {
                            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                            break;
                        }

                        if (!(secilenCihaz is IAyarlanabilir))
                        {
                            Console.WriteLine($"{secilenCihaz.Ad} ayarlanabilir bir cihaz değildir, yalnızca açılıp kapatılabilir.");
                            break;
                        }

                        if (secilenCihaz is Lamba)
                        {
                            Console.Write("Yeni parlaklık değeri (1-100): ");
                        }
                        else if (secilenCihaz is Klima)
                        {
                            Console.Write("Yeni hedef sıcaklık değeri (16-30 °C): ");
                        }

                        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayısal değer giriniz.");
                            break;
                        }

                        yonetici.CihazAyarla(ayarlanacakKimlik, yeniDeger);
                        break;

                    case "6":
                        devam = false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim. Lütfen 1 ile 6 arasında bir değer giriniz.");
                        break;
                }
            }
        }
    }
}
