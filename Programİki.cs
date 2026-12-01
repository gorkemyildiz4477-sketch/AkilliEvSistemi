using System;
using System.Collections.Generic;

namespace AkilliEvSistemi
{
    public interface IAyarlanabilir
    {
        void Ayarla(int deger);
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

        public void Ac()
        {
            if (AcikMi)
            {
                Console.WriteLine($"{Ad} zaten açık durumda.");
            }
            else
            {
                AcikMi = true;
                Console.WriteLine($"{Ad} açıldı.");
            }
        }

        public void Kapat()
        {
            if (!AcikMi)
            {
                Console.WriteLine($"{Ad} zaten kapalı durumda.");
            }
            else
            {
                AcikMi = false;
                Console.WriteLine($"{Ad} kapatıldı.");
            }
        }

        public virtual void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {GetType().Name} | Durum: {durum}");
        }
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50;
        }

        public void Ayarla(int deger)
        {
            if (deger < 1 || deger > 100)
            {
                Console.WriteLine("Hata: Parlaklık 1 ile 100 arasında olmalıdır. Mevcut değer korundu.");
                return;
            }

            Parlaklik = deger;
            Console.WriteLine($"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.");
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24;
        }

        public void Ayarla(int deger)
        {
            if (deger < 16 || deger > 30)
            {
                Console.WriteLine("Hata: Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut değer korundu.");
                return;
            }

            HedefSicaklik = deger;
            Console.WriteLine($"{Ad} hedef sıcaklığı {HedefSicaklik} °C olarak ayarlandı.");
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Oturma Odası Kliması"),
                new GuvenlikSistemi(3, "Ana Kapı Alarmı")
            };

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
                        Console.WriteLine("\n--- Kayıtlı Cihazlar ---");
                        if (cihazlar.Count == 0)
                        {
                            Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                        }
                        else
                        {
                            foreach (Cihaz cihaz in cihazlar)
                            {
                                cihaz.BilgileriGoster();
                            }
                        }
                        break;

                    case "2":
                        Console.Write("\nCihaz Kimliği (Sayı): ");
                        if (!int.TryParse(Console.ReadLine(), out int yeniKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayısal kimlik giriniz.");
                            break;
                        }

                        bool kimlikVarMi = false;
                        foreach (Cihaz cihaz in cihazlar)
                        {
                            if (cihaz.Kimlik == yeniKimlik)
                            {
                                kimlikVarMi = true;
                                break;
                            }
                        }

                        if (kimlikVarMi)
                        {
                            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut.");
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

                        cihazlar.Add(yeniCihaz);
                        Console.WriteLine("Yeni cihaz başarıyla eklendi.");
                        break;

                    case "3":
                        Console.Write("\nAçmak istediğiniz cihazın kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int acilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                            break;
                        }

                        Cihaz acilacakCihaz = null;
                        foreach (Cihaz cihaz in cihazlar)
                        {
                            if (cihaz.Kimlik == acilacakKimlik)
                            {
                                acilacakCihaz = cihaz;
                                break;
                            }
                        }

                        if (acilacakCihaz == null)
                        {
                            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                        }
                        else
                        {
                            acilacakCihaz.Ac();
                        }
                        break;

                    case "4":
                        Console.Write("\nKapatmak istediğiniz cihazın kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int kapatilacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                            break;
                        }

                        Cihaz kapatilacakCihaz = null;
                        foreach (Cihaz cihaz in cihazlar)
                        {
                            if (cihaz.Kimlik == kapatilacakKimlik)
                            {
                                kapatilacakCihaz = cihaz;
                                break;
                            }
                        }

                        if (kapatilacakCihaz == null)
                        {
                            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                        }
                        else
                        {
                            kapatilacakCihaz.Kapat();
                        }
                        break;

                    case "5":
                        Console.Write("\nAyarlamak istediğiniz cihazın kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int ayarlanacakKimlik))
                        {
                            Console.WriteLine("Hata: Geçerli bir kimlik giriniz.");
                            break;
                        }

                        Cihaz ayarlanacakCihaz = null;
                        foreach (Cihaz cihaz in cihazlar)
                        {
                            if (cihaz.Kimlik == ayarlanacakKimlik)
                            {
                                ayarlanacakCihaz = cihaz;
                                break;
                            }
                        }

                        if (ayarlanacakCihaz == null)
                        {
                            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                            break;
                        }

                        if (ayarlanacakCihaz is IAyarlanabilir ayarlanabilir)
                        {
                            if (ayarlanacakCihaz is Lamba)
                            {
                                Console.Write("Yeni parlaklık değeri (1-100): ");
                            }
                            else if (ayarlanacakCihaz is Klima)
                            {
                                Console.Write("Yeni hedef sıcaklık değeri (16-30 °C): ");
                            }

                            if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                            {
                                Console.WriteLine("Hata: Geçerli bir sayısal değer giriniz.");
                                break;
                            }

                            ayarlanabilir.Ayarla(yeniDeger);
                        }
                        else
                        {
                            Console.WriteLine($"{ayarlanacakCihaz.Ad} ayarlanabilir bir cihaz değildir, yalnızca açılıp kapatılabilir.");
                        }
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
