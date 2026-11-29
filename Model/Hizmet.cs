using System;

namespace berber_randevu_sistemi.Model
{
    
    public class Hizmet
    {
        public int Id { get; set; }             // Hizmet id
        public string HizmetAdi { get; set; }   // Hizmet adı
        public int SureDakika { get; set; }     // İşlem süresi (dk)
        public decimal Ucret { get; set; }      // Hizmet ücreti
    }
}