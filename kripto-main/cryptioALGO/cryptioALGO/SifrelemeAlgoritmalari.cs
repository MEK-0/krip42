using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cryptioALGO
{
    public class SifrelemeAlgoritmalari
    {
        // 29 harflik standart Türkçe alfabe
        public static readonly string Alfabe = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZZ";

        /// <summary>
        /// Kullanıcının girdiği metni Türkçe kurallarına göre büyütür, 
        /// boşluk, noktalama ve sayılardan arındırarak sadece harfleri bırakır.
        /// </summary>
        public static string MetniTemizle(string girdi)
        {
            if (string.IsNullOrEmpty(girdi))
                return "";

            // 1. Adım: Türkçe kurallarına uygun olarak tüm metni BÜYÜK HARF yap
            girdi = girdi.ToUpper(new CultureInfo("tr-TR"));

            StringBuilder temizMetin = new StringBuilder();

            // 2. Adım: Sadece belirlediğimiz alfabede olan karakterleri filtrele
            foreach (char c in girdi)
            {
                // Eğer karakter alfabemizin içinde geçiyorsa (noktalama/boşluk değilse) ekle
                if (Alfabe.Contains(c.ToString()))
                {
                    temizMetin.Append(c);
                }
            }

            return temizMetin.ToString();
        }
        public static string ZigzagSifrele(string metin, int raySayisi)
        {
            // Önce metni kurallara göre temizle
            string islenecekMetin = MetniTemizle(metin);

            // Eğer metin boşsa veya ray sayısı 1 ve daha küçükse işlem yapmaya gerek yok
            if (string.IsNullOrEmpty(islenecekMetin) || raySayisi <= 1)
                return islenecekMetin;

            // Her bir ray (satır) için bir metin tutucu oluşturuyoruz
            StringBuilder[] raylar = new StringBuilder[raySayisi];
            for (int i = 0; i < raySayisi; i++)
            {
                raylar[i] = new StringBuilder();
            }

            int satir = 0;
            bool asagiIniyor = false;

            // Metnin harflerinde tek tek gezin
            foreach (char c in islenecekMetin)
            {
                raylar[satir].Append(c);

                // En üst veya en alt satıra ulaştıysak yön değiştir
                if (satir == 0 || satir == raySayisi - 1)
                {
                    asagiIniyor = !asagiIniyor;
                }

                // Yöne göre satır numarasını artır veya azalt
                satir += asagiIniyor ? 1 : -1;
            }

            // Tüm rayları (satırları) birleştirip sonucu oluştur
            StringBuilder sonuc = new StringBuilder();
            foreach (var ray in raylar)
            {
                sonuc.Append(ray.ToString());
            }

            return sonuc.ToString();
        }
        public static string ZigzagCoz(string sifreliMetin, int raySayisi)
        {
            if (string.IsNullOrEmpty(sifreliMetin) || raySayisi <= 1)
                return sifreliMetin;

            int uzunluk = sifreliMetin.Length;

            // 1. ADIM: Hangi rayda (satırda) kaç harf olması gerektiğini bul (Simülasyon)
            int[] rayUzunluklari = new int[raySayisi];
            int satir = 0;
            bool asagiIniyor = false;

            for (int i = 0; i < uzunluk; i++)
            {
                rayUzunluklari[satir]++;

                if (satir == 0 || satir == raySayisi - 1)
                    asagiIniyor = !asagiIniyor;

                satir += asagiIniyor ? 1 : -1;
            }

            // 2. ADIM: Şifreli metni parçalayarak ait oldukları raylara dağıt
            string[] raylar = new string[raySayisi];
            int index = 0;
            for (int i = 0; i < raySayisi; i++)
            {
                raylar[i] = sifreliMetin.Substring(index, rayUzunluklari[i]);
                index += rayUzunluklari[i];
            }

            // 3. ADIM: Raylardan tekrar zikzak çizerek orijinal metni oku
            StringBuilder sonuc = new StringBuilder();
            satir = 0;
            asagiIniyor = false;
            int[] rayIndex = new int[raySayisi]; // Her rayda kaçıncı harfte kaldığımızı tutar

            for (int i = 0; i < uzunluk; i++)
            {
                // İlgili satırdaki sıradaki harfi al
                sonuc.Append(raylar[satir][rayIndex[satir]]);
                rayIndex[satir]++;

                // Yönü güncelle
                if (satir == 0 || satir == raySayisi - 1)
                    asagiIniyor = !asagiIniyor;

                satir += asagiIniyor ? 1 : -1;
            }

            return sonuc.ToString();
        }
        public static string RotaSifrele(string metin, int sutunSayisi)
        {
            string islenecek = MetniTemizle(metin);

            if (string.IsNullOrEmpty(islenecek) || sutunSayisi <= 1)
                return islenecek;

            // Satır sayısını hesapla (Örn: 10 harf, 3 sütun -> 4 satır gerekir)
            int satirSayisi = (int)Math.Ceiling((double)islenecek.Length / sutunSayisi);
            char[,] matris = new char[satirSayisi, sutunSayisi];
            int index = 0;

            // 1. ADIM: Matrisi satır satır doldur
            for (int i = 0; i < satirSayisi; i++)
            {
                for (int j = 0; j < sutunSayisi; j++)
                {
                    if (index < islenecek.Length)
                    {
                        matris[i, j] = islenecek[index++];
                    }
                    else
                    {
                        // Metin bittiyse boş kalan hücreleri 'X' ile doldur (Padding)
                        matris[i, j] = 'X';
                    }
                }
            }

            // 2. ADIM: Rotayı izleyerek şifreli metni oluştur
            StringBuilder sonuc = new StringBuilder();

            for (int j = 0; j < sutunSayisi; j++)
            {
                if (j % 2 == 0)
                {
                    // Çift indeksli sütunlar (0, 2, 4...): Yukarıdan aşağıya oku
                    for (int i = 0; i < satirSayisi; i++)
                        sonuc.Append(matris[i, j]);
                }
                else
                {
                    // Tek indeksli sütunlar (1, 3, 5...): Aşağıdan yukarıya oku
                    for (int i = satirSayisi - 1; i >= 0; i--)
                        sonuc.Append(matris[i, j]);
                }
            }

            return sonuc.ToString();
        }
        public static string RotaCoz(string sifreliMetin, int sutunSayisi)
        {
            if (string.IsNullOrEmpty(sifreliMetin) || sutunSayisi <= 1)
                return sifreliMetin;

            // Şifreleme sırasında matrisi X ile doldurduğumuz için 
            // şifreli metnin uzunluğu sütun sayısına tam bölünür.
            int satirSayisi = sifreliMetin.Length / sutunSayisi;
            char[,] matris = new char[satirSayisi, sutunSayisi];
            int index = 0;

            // 1. ADIM: Şifreli metindeki harfleri rotayı izleyerek matrise geri yerleştir
            for (int j = 0; j < sutunSayisi; j++)
            {
                if (j % 2 == 0)
                {
                    // Yukarıdan aşağıya doldur
                    for (int i = 0; i < satirSayisi; i++)
                        matris[i, j] = sifreliMetin[index++];
                }
                else
                {
                    // Aşağıdan yukarıya doldur
                    for (int i = satirSayisi - 1; i >= 0; i--)
                        matris[i, j] = sifreliMetin[index++];
                }
            }

            // 2. ADIM: Matrisi satır satır okuyarak orijinal metni elde et
            StringBuilder sonuc = new StringBuilder();
            for (int i = 0; i < satirSayisi; i++)
            {
                for (int j = 0; j < sutunSayisi; j++)
                {
                    sonuc.Append(matris[i, j]);
                }
            }

            // Not: Metnin sonuna eklediğimiz dolgu 'X' karakterleri sonuçta görünecektir.
            // Klasik kriptografide bu durum normaldir (kullanıcı metnin sonundaki anlamsız X'leri göz ardı eder).
            return sonuc.ToString();
        }
        public static string PermutasyonSifrele(string metin, string anahtarKelime)
        {
            string islenecek = MetniTemizle(metin);
            // Anahtar kelimeyi de aynı kurallarla temizliyoruz (Büyük harf, Türkçe karakter vs.)
            string anahtar = MetniTemizle(anahtarKelime);

            if (string.IsNullOrEmpty(islenecek) || string.IsNullOrEmpty(anahtar))
                return islenecek;

            int sutunSayisi = anahtar.Length;
            int satirSayisi = (int)Math.Ceiling((double)islenecek.Length / sutunSayisi);

            char[,] matris = new char[satirSayisi, sutunSayisi];
            int index = 0;

            // 1. ADIM: Matrisi satır satır doldur (Eksikleri 'X' ile tamamla)
            for (int i = 0; i < satirSayisi; i++)
            {
                for (int j = 0; j < sutunSayisi; j++)
                {
                    if (index < islenecek.Length)
                        matris[i, j] = islenecek[index++];
                    else
                        matris[i, j] = 'X';
                }
            }

            // 2. ADIM: Anahtar kelimenin harflerini alfabetik olarak sırala 
            // ve orijinal indekslerini (hangi sütuna denk geldiklerini) hafızada tut.
            var siraliAnahtar = anahtar
                .Select((harf, i) => new { Harf = harf, OrijinalIndex = i })
                .OrderBy(x => x.Harf)
                .ToList();

            // 3. ADIM: Alfabetik sıraya göre sütunları oku
            StringBuilder sonuc = new StringBuilder();
            foreach (var eleman in siraliAnahtar)
            {
                int okunacakSutun = eleman.OrijinalIndex;
                for (int i = 0; i < satirSayisi; i++)
                {
                    sonuc.Append(matris[i, okunacakSutun]);
                }
            }

            return sonuc.ToString();
        }
        public static string PermutasyonCoz(string sifreliMetin, string anahtarKelime)
        {
            string anahtar = MetniTemizle(anahtarKelime);

            if (string.IsNullOrEmpty(sifreliMetin) || string.IsNullOrEmpty(anahtar))
                return sifreliMetin;

            int sutunSayisi = anahtar.Length;
            // Şifrelerken X ile doldurduğumuz için tam bölünür
            int satirSayisi = sifreliMetin.Length / sutunSayisi;
            char[,] matris = new char[satirSayisi, sutunSayisi];

            var siraliAnahtar = anahtar
                .Select((harf, i) => new { Harf = harf, OrijinalIndex = i })
                .OrderBy(x => x.Harf)
                .ToList();

            int index = 0;

            // 1. ADIM: Şifreli metni sütun sütun matrise geri yerleştir
            foreach (var eleman in siraliAnahtar)
            {
                int yazilacakSutun = eleman.OrijinalIndex;
                for (int i = 0; i < satirSayisi; i++)
                {
                    matris[i, yazilacakSutun] = sifreliMetin[index++];
                }
            }

            // 2. ADIM: Matrisi satır satır okuyarak orijinal metni elde et
            StringBuilder sonuc = new StringBuilder();
            for (int i = 0; i < satirSayisi; i++)
            {
                for (int j = 0; j < sutunSayisi; j++)
                {
                    sonuc.Append(matris[i, j]);
                }
            }

            return sonuc.ToString();
        }
    
        // 1. KAYDIRMALI ŞİFRELEME (CAESAR / SHIFT)
    public static string KaydirmaliSifrele(string metin, int kaydirma)
        {
            string islenecek = MetniTemizle(metin);
            if (string.IsNullOrEmpty(islenecek)) return islenecek;

            StringBuilder sonuc = new StringBuilder();
            int m = Alfabe.Length; // 29

            foreach (char c in islenecek)
            {
                int index = Alfabe.IndexOf(c);

                // (index + kaydirma) mod 29
                int yeniIndex = (index + kaydirma) % m;
                // Negatif sayı ihtimaline karşı mod aritmetiği düzeltmesi
                if (yeniIndex < 0) yeniIndex += m;

                sonuc.Append(Alfabe[yeniIndex]);
            }
            return sonuc.ToString();
        }

        public static string KaydirmaliCoz(string sifreliMetin, int kaydirma)
        {
            if (string.IsNullOrEmpty(sifreliMetin)) return sifreliMetin;

            StringBuilder sonuc = new StringBuilder();
            int m = Alfabe.Length; // 29

            foreach (char c in sifreliMetin)
            {
                int index = Alfabe.IndexOf(c);
                if (index == -1) continue; // Alfabede olmayan karakterleri yoksay

                // (index - kaydirma) mod 29
                int yeniIndex = (index - kaydirma) % m;
                if (yeniIndex < 0) yeniIndex += m;

                sonuc.Append(Alfabe[yeniIndex]);
            }
            return sonuc.ToString();
        }

        // -----------------------------------------------------------------

        // DOĞRUSAL ŞİFRELEME İÇİN YARDIMCI MATEMATİK FONKSİYONU
        // Formül (D(x) = a^-1 (x - b) mod 29) için a'nın çarpmaya göre tersini bulur.
        private static int ModulerTersBul(int a, int m)
        {
            a = a % m;
            for (int x = 1; x < m; x++)
            {
                if ((a * x) % m == 1) return x;
            }
            return -1; // Ters bulunamadıysa (Aralarında asal değilse)
        }

        // 2. DOĞRUSAL ŞİFRELEME (AFFINE)
        public static string DogrusalSifrele(string metin, int a, int b)
        {
            string islenecek = MetniTemizle(metin);
            if (string.IsNullOrEmpty(islenecek)) return islenecek;

            StringBuilder sonuc = new StringBuilder();
            int m = Alfabe.Length; // 29

            foreach (char c in islenecek)
            {
                int x = Alfabe.IndexOf(c);

                // Formül: E(x) = (a * x + b) mod 29
                int yeniIndex = (a * x + b) % m;
                if (yeniIndex < 0) yeniIndex += m;

                sonuc.Append(Alfabe[yeniIndex]);
            }
            return sonuc.ToString();
        }

        public static string DogrusalCoz(string sifreliMetin, int a, int b)
        {
            if (string.IsNullOrEmpty(sifreliMetin)) return sifreliMetin;

            int m = Alfabe.Length; // 29
            int aTers = ModulerTersBul(a, m);

            if (aTers == -1)
            {
                throw new ArgumentException($"HATA: 'a' anahtarı ({a}) alfabe uzunluğu ({m}) ile aralarında asal olmalıdır!");
            }

            StringBuilder sonuc = new StringBuilder();

            foreach (char c in sifreliMetin)
            {
                int y = Alfabe.IndexOf(c);
                if (y == -1) continue;

                // Formül: D(y) = a^-1 * (y - b) mod 29
                int x = (aTers * (y - b)) % m;
                if (x < 0) x += m;

                sonuc.Append(Alfabe[x]);
            }
            return sonuc.ToString();
        }

        // -----------------------------------------------------------------

        // 3. YER DEĞİŞTİRME ŞİFRELEME (SUBSTITUTION)
        public static string YerDegistirmeSifrele(string metin, string anahtarAlfabe)
        {
            string islenecek = MetniTemizle(metin);
            string anahtar = MetniTemizle(anahtarAlfabe); // Anahtarı da kurallara uydur

            if (string.IsNullOrEmpty(islenecek)) return islenecek;

            if (anahtar.Length != Alfabe.Length)
            {
                throw new ArgumentException($"Yer değiştirme anahtarı tam {Alfabe.Length} karakter olmalıdır! Sizin girdiğiniz: {anahtar.Length}");
            }

            StringBuilder sonuc = new StringBuilder();
            foreach (char c in islenecek)
            {
                int index = Alfabe.IndexOf(c);
                sonuc.Append(anahtar[index]); // Alfabedeki sırayı, yeni anahtar alfabesinden çeker
            }
            return sonuc.ToString();
        }

        public static string YerDegistirmeCoz(string sifreliMetin, string anahtarAlfabe)
        {
            string anahtar = MetniTemizle(anahtarAlfabe);

            if (string.IsNullOrEmpty(sifreliMetin)) return sifreliMetin;

            if (anahtar.Length != Alfabe.Length)
            {
                throw new ArgumentException($"Yer değiştirme anahtarı tam {Alfabe.Length} karakter olmalıdır!");
            }

            StringBuilder sonuc = new StringBuilder();
            foreach (char c in sifreliMetin)
            {
                int index = anahtar.IndexOf(c); // Bu kez harfi anahtar alfabesinde arıyoruz
                if (index != -1)
                {
                    sonuc.Append(Alfabe[index]); // Orijinal alfabedeki karşılığını yazıyoruz
                }
            }
            return sonuc.ToString();
        }

        // -----------------------------------------------------------------

        // 4. SAYI ANAHTARLI ŞİFRELEME (NUMERIC TRANSPOSITION)
        public static string SayiAnahtarliSifrele(string metin, int[] anahtarDizisi)
        {
            string islenecek = MetniTemizle(metin);
            if (string.IsNullOrEmpty(islenecek) || anahtarDizisi == null || anahtarDizisi.Length == 0)
                return islenecek;

            int sutunSayisi = anahtarDizisi.Length;
            int satirSayisi = (int)Math.Ceiling((double)islenecek.Length / sutunSayisi);

            char[,] matris = new char[satirSayisi, sutunSayisi];
            int index = 0;

            // Matrisi satır satır doldur (Eksikleri X ile tamamla)
            for (int i = 0; i < satirSayisi; i++)
            {
                for (int j = 0; j < sutunSayisi; j++)
                {
                    matris[i, j] = index < islenecek.Length ? islenecek[index++] : 'X';
                }
            }

            StringBuilder sonuc = new StringBuilder();

            // Anahtar dizisindeki sayı sırasına göre sütunları oku (Örn: 1, 2, 3...)
            for (int k = 0; k < sutunSayisi; k++)
            {
                // Array.IndexOf ile "k+1" (yani sırasıyla 1, 2, 3...) sayısının kaçıncı sütunda olduğunu buluyoruz
                int okunacakSutun = Array.IndexOf(anahtarDizisi, k + 1);

                if (okunacakSutun == -1)
                    throw new ArgumentException("Sayı anahtarı 1'den başlayarak ardışık tam sayıları içermelidir. (Örn: 3,1,4,2)");

                for (int i = 0; i < satirSayisi; i++)
                {
                    sonuc.Append(matris[i, okunacakSutun]);
                }
            }
            return sonuc.ToString();
        }

        public static string SayiAnahtarliCoz(string sifreliMetin, int[] anahtarDizisi)
        {
            if (string.IsNullOrEmpty(sifreliMetin) || anahtarDizisi == null || anahtarDizisi.Length == 0)
                return sifreliMetin;

            int sutunSayisi = anahtarDizisi.Length;
            int satirSayisi = sifreliMetin.Length / sutunSayisi;

            char[,] matris = new char[satirSayisi, sutunSayisi];
            int index = 0;

            // Şifreli metni, anahtardaki sayı sırasına göre sütunlara geri yerleştir
            for (int k = 0; k < sutunSayisi; k++)
            {
                int doldurulacakSutun = Array.IndexOf(anahtarDizisi, k + 1);

                for (int i = 0; i < satirSayisi; i++)
                {
                    if (index < sifreliMetin.Length)
                        matris[i, doldurulacakSutun] = sifreliMetin[index++];
                }
            }

            // Matrisi satır satır okuyup orijinal metni elde et
            StringBuilder sonuc = new StringBuilder();
            for (int i = 0; i < satirSayisi; i++)
            {
                for (int j = 0; j < sutunSayisi; j++)
                {
                    sonuc.Append(matris[i, j]);
                }
            }

            return sonuc.ToString();
        }
    }
}
