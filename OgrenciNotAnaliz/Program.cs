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
                    case "1":
                        if (sayac >= 50)
                        {
                            Console.WriteLine("Sinif kontenjani doldu.");
                            break;
                        }

                        Console.Write("Ogrenci No: ");
                        string ogrNo = Console.ReadLine().Trim();

                        Console.Write("Ad Soyad: ");
                        string ad = Console.ReadLine().Trim();

                        double vize = NotAl("Vize Notu (0-100): ");
                        double final = NotAl("Final Notu (0-100): ");

                        double ort = OrtalamaBul(vize, final);
                        string harf = "";

                        if (ort >= 90)
                            harf = "AA";
                        else if (ort >= 80)
                            harf = "BA";
                        else if (ort >= 70)
                            harf = "BB";
                        else if (ort >= 60)
                            harf = "CB";
                        else if (ort >= 50)
                            harf = "CC";
                        else
                            harf = "FF";

                        numaralar[sayac] = ogrNo;
                        adSoyadlar[sayac] = ad;
                        vizeler[sayac] = vize;
                        finaller[sayac] = final;
                        ortalamalar[sayac] = ort;
                        harfNotlari[sayac] = harf;
                        sayac++;

                        Console.WriteLine("\nOgrenci kaydedildi.");
                        Console.WriteLine("Ortalama: " + Math.Round(ort, 2));
                        Console.WriteLine("Harf Notu: " + harf);
                        Console.WriteLine("Durum: " + (ort >= 50 ? "Gecti" : "Kaldi"));
                        break;

                    

                   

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

     

        // 0-100 arasi not alma metodu
        static double NotAl(string yazi)
        {
            double notDegeri;
            bool gecerli = false;
            do
            {
                Console.Write(yazi);
                if (double.TryParse(Console.ReadLine(), out notDegeri) && notDegeri >= 0 && notDegeri <= 100)
                    gecerli = true;
                else
                    Console.WriteLine("0 ile 100 arasi gecerli bir not girin.");
            } while (!gecerli);

            return notDegeri;
        }
    }
}
