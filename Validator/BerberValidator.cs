using System;
using berber_randevu_sistemi.Model;

namespace berber_randevu_sistemi.Validator
{
    public class BerberValidator
    {
        // Berber eklemeden veya güncellemeden önce bilgileri kontrol ediyor
        public string Dogrula(Berber berber)
        {
            if (string.IsNullOrWhiteSpace(berber.AdSoyad))
            {
                return "Berber adı soyadı boş bırakılamaz.";
            }

            if (berber.AdSoyad.Trim().Length < 3)
            {
                return "Berber adı soyadı en az 3 karakter olmalıdır.";
            }

            return "";
        }
    }
}