using System;

namespace BankaUygulamasi
{
    // Hesap sınıfı: Banka hesabının blueprint'idir.
    public class Hesap
    {
        // 1. Alanlar (Kapsülleme)
        private string hesapNumarasi;
        private decimal bakiye;

        // 2. Yapıcı Metot (Constructor)
        public Hesap(string numara)
        {
            this.hesapNumarasi = numara;
            this.bakiye = 0.0m;
            Console.WriteLine($"*** Yeni hesap oluşturuldu: {this.hesapNumarasi}");
        }

        // 3. Özellikler (Sadece Okunabilir - get)
        public string HesapNumarasi
        {
            get { return hesapNumarasi; }
        }

        public decimal Bakiye
        {
            get { return bakiye; }
        }

        // 4. Metotlar (Davranışlar)

        /// <summary>
        /// Belirtilen miktarda parayı hesaba yatırır.
        /// </summary>
        public void ParaYatir(decimal miktar)
        {
            if (miktar <= 0)
            {
                Console.WriteLine("HATA: Yatırılacak miktar pozitif olmalıdır.");
                return;
            }
            bakiye += miktar;
            Console.WriteLine($"+{miktar:C} yatırıldı. Yeni Bakiye: {bakiye:C}");
        }

        /// <summary>
        /// Belirtilen miktarda parayı hesaptan çekmeye çalışır.
        /// </summary>
        public bool ParaCek(decimal miktar)
        {
            if (miktar <= 0)
            {
                Console.WriteLine("HATA: Çekilecek miktar pozitif olmalıdır.");
                return false;
            }

            if (bakiye >= miktar)
            {
                bakiye -= miktar;
                Console.WriteLine($"-{miktar:C} çekildi. Yeni Bakiye: {bakiye:C}");
                return true;
            }
            else
            {
                Console.WriteLine($"HATA: Yetersiz bakiye! Hesapta {bakiye:C} var, istenen {miktar:C}.");
                return false;
            }
        }

        /// <summary>
        /// Hesabın güncel durumunu ekrana yazdırır.
        /// </summary>
        public void DurumuGoster()
        {
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine($"Hesap No: {HesapNumarasi}");
            Console.WriteLine($"Güncel Bakiye: {Bakiye:C}");
            Console.WriteLine("-------------------------------------------");
        }
    }

    // UYGULAMANIN GİRİŞ NOKTASI (ENTRY POINT)
    class Program
    {
        // Çalıştırılabilir her C# uygulamasının başlangıç metodu.
        static void Main(string[] args)
        {
            Console.WriteLine(">> Banka Hesap Yönetim Sistemi Başlatılıyor <<\n");

            // Hesap nesnesi oluşturma
            Hesap ahmetHesap = new Hesap("4523-A");

            Console.WriteLine("\n--- İşlemler Başlıyor ---");

            // Para yatırma
            ahmetHesap.ParaYatir(750.00m);

            // Başarılı para çekme
            ahmetHesap.ParaCek(200.50m);

            // Durumu kontrol etme
            ahmetHesap.DurumuGoster();

            // Yetersiz bakiye nedeniyle başarısız olacak işlem
            ahmetHesap.ParaCek(1000.00m);

            ahmetHesap.DurumuGoster();

            Console.ReadKey();
        }
    }
}