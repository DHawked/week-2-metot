using System;

namespace MetotPratik
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Metot Uygulaması ===");
            Console.WriteLine();

            // 1. Void metot çağırma
            Console.WriteLine("1. Sevdiğim Şarkı Sözü:");
            SarkiSozuYazdir();
            Console.WriteLine();

            // 2. Geriye tamsayı döndüren metot çağırma
            Console.WriteLine("2. Rastgele Sayının 2'ye Bölümünden Kalan:");
            int kalan = RastgeleSayiKalan();
            Console.WriteLine($"Sonuç: {kalan}");
            Console.WriteLine();

            // 3. Parametre alan ve geriye değer döndüren metot çağırma
            Console.WriteLine("3. İki Sayının Çarpımı:");
            int sayi1 = 15;
            int sayi2 = 8;
            int carpim = IkiSayiCarpimi(sayi1, sayi2);
            Console.WriteLine($"{sayi1} x {sayi2} = {carpim}");
            Console.WriteLine();

            // 4. Parametre alan ve geriye değer döndürmeyen metot çağırma
            Console.WriteLine("4. Hoş Geldiniz Mesajı:");
            HosGeldinizMesaji("Ahmet", "Yılmaz");
            Console.WriteLine();

            Console.WriteLine("Program tamamlandı!");
            Console.ReadKey();
        }

        // 1. Geriye Değer Döndürmeyen Void Metot
        // Sevdiğim şarkı sözünü ekrana yazdırır
        static void SarkiSozuYazdir()
        {
            Console.WriteLine("🎵 'Hayat bir şarkıdır, sen de bir nota,'");
            Console.WriteLine("   'Her sesin bir yeri var bu melodide.'");
            Console.WriteLine("   'Çal kendi şarkını, dinle kalbini,'");
            Console.WriteLine("   'Mutluluk seninle başlar bu şarkıda.' 🎵");
        }

        // 2. Geriye Tamsayı Döndüren Metot
        // Rastgele bir sayı üretip bu sayının 2'ye bölümünden kalanı döndürür
        static int RastgeleSayiKalan()
        {
            Random rastgele = new Random();
            int rastgeleSayi = rastgele.Next(1, 100); // 1-99 arası rastgele sayı
            int kalan = rastgeleSayi % 2;
            
            Console.WriteLine($"Üretilen rastgele sayı: {rastgeleSayi}");
            Console.WriteLine($"2'ye bölümünden kalan: {kalan}");
            
            return kalan;
        }

        // 3. Parametre Alan ve Geriye Değer Döndüren Metot
        // İki sayının çarpımını geriye döndürür
        static int IkiSayiCarpimi(int birinciSayi, int ikinciSayi)
        {
            int sonuc = birinciSayi * ikinciSayi;
            return sonuc;
        }

        // 4. Parametre Alan ve Geriye Değer Döndürmeyen Metot
        // İsim ve soyisim bilgilerini alıp hoş geldiniz mesajı yazdırır
        static void HosGeldinizMesaji(string isim, string soyisim)
        {
            Console.WriteLine($"Hoş Geldiniz {isim} {soyisim}");
        }
    }
}
