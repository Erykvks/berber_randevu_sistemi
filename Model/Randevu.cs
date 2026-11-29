using System;

namespace berber_randevu_sistemi.Model
{
    
    public class Randevu
    {
        public int Id { get; set; }                   // Randevu id
        public int MusteriId { get; set; }            // Müşteri id
        public int BerberId { get; set; }             // Berber id
        public int HizmetId { get; set; }             // Hizmet id
        public DateTime RandevuTarihi { get; set; }   // Randevu tarihi
        public TimeSpan Saat { get; set; }            // Randevu saati
        public string Durum { get; set; }             // Randevu durumu

        // Ekranda tabloda isimleri göstermek için ek alanlar
        public string MusteriAdi { get; set; }
        public string BerberAdi { get; set; }
        public string HizmetAdi { get; set; }
    }
}