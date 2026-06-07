using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {

        Dictionary<string, string> soruHavuzu = new Dictionary<string, string>() //bir tane string key digeri value
        {

            {"Atmosferde En çok hangi gaz bulunur", "azot"},
            {"C# Dilinde Metinsel ifadeleri tutan Nedir?", "string"},
            {"81 Hangi İlin plaka kodudur", "düzce"},
            {"Dünyanin En buyuk Okyanusunun Adi Nedir?", "pasifik"},
            {"Gozleri görmediği halde şiiriyle taninan Halk ozani kimdir(sadece ad)", "veysel"},
            {"Mona Lisa Tablosunu kim Yapmiştir?", "davinci"},
            {"Bir Dögüyü aniden sonlandirmak için hangi kelime kulanilir?", "break"},
            {"SQL de mevcut veriyi güncelemek için hangi Anahtar kelime Kulanilir?", "update"},
            {"periyodik tabloda 'Au' sembolü neyin Formülüdür?", "altin"},
            {"Avrupa Birliğinin Resmi Para Birimi Nedir?", "euro"},
            {"Kudüs Fatihi olarak bilinen Hükümdar Kimdir?(Ad)", "selahaddin"},
            {"Dünyanin En uzun nehrinin ismi Nedir?", "nil"},
            {"Dicle ve Firat arasindaki tarihi bolge ne isim verilir?", "mezopotamya"},
            {"Saf Altini ayari Kactir", "24"},
            {"Türkiyenin En Büyük nehri ismi Nedir", "kizilirmak"},
            {"Türkiye kac Cografi Bölgeye Ayrilir?", "7"},
            {"En Büyük kitanin ismi Nedir?", "asya"},
            {"Hangi Hayvan Çöl Gemisi olarak Bilinir?", "deve"},
            {"Hangi metal sivi halde bulunabilir?", "civa"},
            {"Hangi organ nefes almaya yardim eder?", "akciğer"},
            {"Türkiyenin en doğusundaki ilin ismi nedir?", "iğdir"},
            {"kağidi bulan İlk uygarlik?", "çin"},
            {"Dünyanin en kalabalik ülkesinin ismi Nedir?", "hindistan"},
            {"Robotiğin Babasi olarak bilinen bilim insani kidir?", "cezeri"},
            {"Dünyanin En kalabalik şehri Haagi Ülkededir", "japonya"},
            {"En sert Made Nedir?", "elmas"},
            {"ilk yerli otomobilin Adi Nedir?", "devrim"},
            {"Güneşin dogdugu ilk ülke", "japonya"},
            {"Nobel odüllü nerde verilir?", "isviçre"},
            {"İnsanda kaç duyu vardir?", "5"},
            {"Pirinç üretiminin en fazla olduğu ülke", "çin"},
            {"Elektirik akimi birimi?", "amper"}

        };


        Random rastgele = new Random();
        List<string> sorular = new List<string>(soruHavuzu.Keys);// liste halinde belirtik cunku soruların rasgele gelmesı için index numarasi lazimdi

        
        int kalanCan = 3;
        int kalanJoker = 4;
        int bilinenSoru = 0;

        while (kalanCan > 0)
        { 

            if (sorular.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("=================================");
                Console.WriteLine(" TÜM SORULARI BİLDİNİZ");
                Console.WriteLine($"Toplam Skor: {bilinenSoru} Doğru");
                Console.WriteLine("=================================");
               Console.ReadLine(); 

                return; 

            }

          
            string secilenSoru = sorular[rastgele.Next(sorular.Count)];  //  yeni soruyu seçiyoruz COUNT yardımıyla 
            
            string dogruKelime = soruHavuzu[secilenSoru];// köseli parantezle dogru kelimeyi getriyoruz
            string cizgiler = new string('_', dogruKelime.Length);
            bool bildimi = false;

            while (kalanCan > 0 && bildimi == false)
            {
                Console.Clear(); //Her döngüde ekrani Temizler
                
            
                Console.WriteLine("Harflerde sadece 'I' Yerine 'i' kulanin");
                Console.WriteLine("^_^ ================================= ^_^");
                Console.WriteLine($"SORU{bilinenSoru + 1}        DOĞRU:{bilinenSoru} ");
                Console.WriteLine("=================================");
                Console.WriteLine($"SORU: {secilenSoru}\n");
                
                Console.Write("CEVAP: ");
                foreach (char c in cizgiler) // burda butun kelimeleri char yapiyor harf istemek için
                {

                    Console.Write($"{c} ");
                }
                
                Console.WriteLine($"\n\n Doğru kelime {dogruKelime.Length} Harflidir.");
                Console.WriteLine($" {kalanCan}❤️         {kalanJoker}💡");
                Console.WriteLine("-----------------------------------------");

                Console.Write("Cevabinizi Yazin (Yardim için 'joker' yazin): ");
                string oyuncuGiris = Console.ReadLine().Trim().ToLower();//trim fazlaa boşluklari siler 

                if (string.IsNullOrEmpty(oyuncuGiris))//bu sayede boş girildiğine oyun hata vermez
                {
                    continue;
                }




                // JOKER KONTROLÜ
                if (oyuncuGiris == "joker")

                {

                    if (kalanJoker <= 0)
                    {

                        Console.WriteLine("\nMalesef hiç jokeriniz kalmadi");

                    }
                    else
                    {

                        List<int> kapaliAlanlar = new List<int>();//indeksleme için int kulandik kapali alanlar için  boş bir sepet oluştuduk


                        for (int i = 0; i < cizgiler.Length; i++)
                        {
                            if (cizgiler[i] == '_') kapaliAlanlar.Add(i);

                        }

                        if (kapaliAlanlar.Count > 0)
                        {

                            int rasgeleHarf = kapaliAlanlar[rastgele.Next(kapaliAlanlar.Count)];
                            char[] harfler = cizgiler.ToCharArray();// Harfleri tek tek dizerki harf iteme işlemi gercekleşebilsin

                            harfler[rasgeleHarf] = dogruKelime[rasgeleHarf];
                            cizgiler = new string(harfler);

                            kalanJoker--;

                            Console.WriteLine("\n Joker Kullanildi! Rastgele bir harf açildi.");
                        }
                        else
                        {

                            Console.WriteLine("\nZaten tüm harfler açik");

                        }


                    }
                    Console.WriteLine("Devam etmek için ENTER a basin.....");
                    Console.ReadLine();
                    
                    continue;

                } 

                // DOĞRU  YANLIŞ CEVAP KONTROLu
                if (oyuncuGiris == dogruKelime)
                {
                    bildimi = true;

                    bilinenSoru++;

                    sorular.Remove(secilenSoru); // Bilinen soruyu havuzdan siler
                    Console.WriteLine("\n TEBRİKLER Doğru bildiniz");
                    Console.WriteLine("Sonraki soruya geçmek için ENTER'a basin...");
                    Console.ReadLine();
                }

                else

                {

                    kalanCan--;
                    Console.WriteLine($"\n YANLİŞ CEVAP Kalan Caniniz: {kalanCan}");
                    Console.WriteLine("Yeniden denemek için ENTER'a basin....");
                    Console.ReadLine();

                }
            }
        }


        // CANLAR BİTTİĞİNDE ÇALIŞACAK OYUN BİTİ EKRANI
        Console.Clear();
        Console.WriteLine("=================================");
        Console.WriteLine("OYUN BİTİ Tüm canlariniz tükendi.");
        Console.WriteLine($"Toplam Bildiğiniz Soru Sayisi: {bilinenSoru}");
        Console.WriteLine("=================================");
        Console.ReadLine();

    }

}