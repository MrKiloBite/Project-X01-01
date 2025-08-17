using System;

namespace HaccamApp
{
    /// <summary>
    /// Veritabanındaki MUSTERI tablosunun C# karşılığı olan model sınıfı.
    /// Müşteri verilerini bir nesne olarak taşımak için kullanılır.
    /// </summary>
    public class Musteri
    {
        public int ID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string MusteriTuru { get; set; }
        public string Hesap { get; set; }
        public DateTime SonSatinAlma { get; set; }
        public string Acenta { get; set; }
        public string Depozito { get; set; }
        public DateTime DogumTarihi { get; set; }
        public string Telefon { get; set; }
        public string Eposta { get; set; }
        public string AdresDaire { get; set; }
        public string AdresSokak { get; set; }
        public string AdresMahalle { get; set; }
        public string AdresIlce { get; set; }
        public string AdresSehir { get; set; }
        public string AdresBolge { get; set; }
        public string AdresUlke { get; set; }
        public string Cinsiyet { get; set; }
        public DateTime KayitTarihi { get; set; }
        public bool Aktif { get; set; }
        public string Notlar { get; set; }

        public Musteri()
        {
            // Varsayılan değerler atanabilir.
            Ad = string.Empty;
            Soyad = string.Empty;
            MusteriTuru = "SIRADAN";
            Hesap = "0";
            SonSatinAlma = DateTime.Now;
            Acenta = "YOK";
            Depozito = "0";
            DogumTarihi = DateTime.Now;
            Telefon = string.Empty;
            Eposta = string.Empty;
            AdresDaire = string.Empty;
            AdresSokak = string.Empty;
            AdresMahalle = string.Empty;
            AdresIlce = "SEFERİHİSAR";
            AdresSehir = "İZMİR";
            AdresBolge = "EGE";
            AdresUlke = "TÜRKİYE";
            Cinsiyet = "BELİRTİLMEMİŞ";
            KayitTarihi = DateTime.Now;
            Aktif = true;
            Notlar = string.Empty;
        }
    }
}
