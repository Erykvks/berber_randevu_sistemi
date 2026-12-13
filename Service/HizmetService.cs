using System;
using System.Collections.Generic;
using berber_randevu_sistemi.Model;
using berber_randevu_sistemi.Repository;
using berber_randevu_sistemi.Validator;

namespace berber_randevu_sistemi.Service
{
    public class HizmetService
    {
        HizmetRepository hizmetRepo = new HizmetRepository();
        HizmetValidator hizmetValidator = new HizmetValidator();

        public List<Hizmet> TumunuGetir()
        {
            return hizmetRepo.TumunuGetir();
        }

        public string Ekle(Hizmet hizmet)
        {
            string hata = hizmetValidator.Dogrula(hizmet);
            if (hata != "")
            {
                return hata;
            }

            hizmetRepo.Ekle(hizmet);
            return "";
        }

        public string Guncelle(Hizmet hizmet)
        {
            if (hizmet.Id <= 0)
            {
                return "Lütfen tablodan güncellenecek hizmeti seçiniz.";
            }

            string hata = hizmetValidator.Dogrula(hizmet);
            if (hata != "")
            {
                return hata;
            }

            hizmetRepo.Guncelle(hizmet);
            return "";
        }

        public string Sil(int id)
        {
            if (id <= 0)
            {
                return "Lütfen tablodan silinecek hizmeti seçiniz.";
            }

            hizmetRepo.Sil(id);
            return "";
        }
    }
}