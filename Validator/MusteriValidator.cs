using System;
using berber_randevu_sistemi.Model;

namespace berber_randevu_sistemi.Validator
{
    public class MusteriValidator
    {
        // Müşteri eklemeden veya güncellemeden önce bilgileri kontrol ediyor
        // Sorun yoksa boş string ("") döner, hata varsa hata mesajı
        public string Dogrula(Musteri musteri)
        {
            if (string.IsNullOrWhiteSpace(musteri.AdSoyad))
            {
                return "Müşteri adı soyadı boş bırakılamaz.";
            }

            if (musteri.AdSoyad.Trim().Length < 3)
            {
                return "Müşteri adı en az 3 karakter olmalıdır.";
            }

            if (string.IsNullOrWhiteSpace(musteri.Telefon))
            {
                return "Telefon numarası boş bırakılamaz.";
            }

            // Boşlukları temizleyip uzunluğa bakıyorum (örn: 0555 123 45 67)
            string temizTelefon = musteri.Telefon.Replace(" ", "");
            if (temizTelefon.Length < 10 || temizTelefon.Length > 11)
            {
                return "Telefon numarası 10 veya 11 haneli olmalıdır.";
            }

            return "";
        }
    }
}