using System;
using System.Collections.Generic;
using berber_randevu_sistemi.Model;
using berber_randevu_sistemi.Repository;
using berber_randevu_sistemi.Validator;

namespace berber_randevu_sistemi.Service
{
    public class MusteriService
    {
        MusteriRepository musteriRepo = new MusteriRepository();
        MusteriValidator musteriValidator = new MusteriValidator();

        public List<Musteri> TumunuGetir()
        {
            return musteriRepo.TumunuGetir();
        }

        public string Ekle(Musteri musteri)
        {
            string hata = musteriValidator.Dogrula(musteri);
            if (hata != "")
            {
                return hata;
            }

            musteriRepo.Ekle(musteri);
            return "";
        }

        public string Guncelle(Musteri musteri)
        {
            if (musteri.Id <= 0)
            {
                return "Lütfen tablodan güncellenecek müşteriyi seçiniz.";
            }

            string hata = musteriValidator.Dogrula(musteri);
            if (hata != "")
            {
                return hata;
            }

            musteriRepo.Guncelle(musteri);
            return "";
        }

        public string Sil(int id)
        {
            if (id <= 0)
            {
                return "Lütfen tablodan silinecek müşteriyi seçiniz.";
            }

            musteriRepo.Sil(id);
            return "";
        }
    }
}