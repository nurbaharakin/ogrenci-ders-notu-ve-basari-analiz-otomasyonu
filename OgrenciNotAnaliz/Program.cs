using System;

namespace OgrenciNotOtomasyonu
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] numaralar = new string[50];
            string[] adSoyadlar = new string[50];
            double[] vizeler = new double[50];
            double[] finaller = new double[50];
            double[] ortalamalar = new double[50];
            string[] harfNotlari = new string[50];
            int sayac = 0;
            bool calisiyor = true;

            while (calisiyor)
            {
                Console.Clear();
                Console.WriteLine("--- OGRENCI NOT VE BASARI ANALIZI ---");
                Console.WriteLine("1- Ogrenci Notu Ekle");
                Console.WriteLine("2- Tum Ogrencileri Listele");
                Console.WriteLine("3- Ogrenci Ara");
                Console.WriteLine("4- Ortalamalari Sirala");
                Console.WriteLine("5- Sinif Istatistikleri");
                Console.WriteLine("0- Cikis");
                Console.Write("Secim: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    

                    case "0":
                        calisiyor = false;
                        Console.WriteLine("Cikis yapiliyor...");
                        break;

                    default:
                        Console.WriteLine("Yanlis secim yaptiniz.");
                        break;
                }

                if (calisiyor)
                {
                    Console.WriteLine("\nDevam etmek icin bir tusa basin...");
                    Console.ReadKey();
                }
            }
        }

        // vize %40, final %60 ortalama metodu
        static double OrtalamaBul(double vize, double final)
        {
            return (vize * 0.4) + (final * 0.6);
        }

        
    }
}
