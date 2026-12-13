using System;
using berber_randevu_sistemi.Model;

namespace berber_randevu_sistemi.Validator
{
    public class HizmetValidator
    {
        public string Dogrula(Hizmet hizmet)
        {
            if (string.IsNullOrWhiteSpace(hizmet.HizmetAdi))
            {
                return "Hizmet adı boş bırakılamaz.";
            }

            if (hizmet.SureDakika <= 0)
            {
                return "Hizmet süresi 0 dakikadan büyük olmalıdır.";
            }

            if (hizmet.Ucret <= 0)
            {
                return "Hizmet ücreti 0'dan büyük olmalıdır.";
            }

            return "";
        }
    }
}