using System;
using berber_randevu_sistemi.Model;

namespace berber_randevu_sistemi.Validator
{
    public class RandevuValidator
    {
        // Randevu kaydetmeden önce temel kuralları kontrol ediyor
        public string Dogrula(Randevu randevu)
        {
            if (randevu.MusteriId <= 0)
            {
                return "Lütfen bir müşteri seçiniz.";
            }

            if (randevu.BerberId <= 0)
            {
                return "Lütfen bir berber seçiniz.";
            }

            if (randevu.HizmetId <= 0)
            {
                return "Lütfen bir hizmet seçiniz.";
            }

            // Geçmiş güne yeni randevu alınamasın diye tarih kontrolü ekledim
            if (randevu.Id == 0 && randevu.RandevuTarihi.Date < DateTime.Today)
            {
                return "Geçmiş bir tarihe randevu oluşturulamaz.";
            }

            // Dükkan çalışma saatleri 09:00 ile 21:00 arası
            TimeSpan acilis = new TimeSpan(9, 0, 0);
            TimeSpan kapanis = new TimeSpan(21, 0, 0);

            if (randevu.Saat < acilis || randevu.Saat > kapanis)
            {
                return "Randevu saati 09:00 ile 21:00 arasında olmalıdır.";
            }

            if (string.IsNullOrWhiteSpace(randevu.Durum))
            {
                return "Randevu durumu boş bırakılamaz.";
            }

            return "";
        }
    }
}