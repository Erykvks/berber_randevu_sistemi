using System;

namespace berber_randevu_sistemi.Model
{
    
    public class Berber
    {
        public int Id { get; set; }                 // Berber id
        public string AdSoyad { get; set; }         // Berber adı soyadı
        public string UzmanlikAlani { get; set; }   // Uzmanlık alanı
        public bool AktifMi { get; set; }           // Çalışıyor mu
    }
}