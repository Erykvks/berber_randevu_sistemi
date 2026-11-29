using System;

namespace berber_randevu_sistemi.Model
{
    
    public class Musteri
    {
        public int Id { get; set; }           // Müşteri id
        public string AdSoyad { get; set; }   // Ad soyad
        public string Telefon { get; set; }   // Telefon numarası
        public string Notlar { get; set; }    // Müşteri notu
    }
}