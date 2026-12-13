using System;
using System.Collections.Generic;
using berber_randevu_sistemi.Model;
using berber_randevu_sistemi.Repository;
using berber_randevu_sistemi.Validator;

namespace berber_randevu_sistemi.Service
{
    public class BerberService
    {
        BerberRepository berberRepo = new BerberRepository();
        BerberValidator berberValidator = new BerberValidator();

        public List<Berber> TumunuGetir()
        {
            return berberRepo.TumunuGetir();
        }

        public string Ekle(Berber berber)
        {
            string hata = berberValidator.Dogrula(berber);
            if (hata != "")
            {
                return hata;
            }

            berberRepo.Ekle(berber);
            return "";
        }

        public string Guncelle(Berber berber)
        {
            if (berber.Id <= 0)
            {
                return "Lütfen tablodan güncellenecek berberi seçiniz.";
            }

            string hata = berberValidator.Dogrula(berber);
            if (hata != "")
            {
                return hata;
            }

            berberRepo.Guncelle(berber);
            return "";
        }

        public string Sil(int id)
        {
            if (id <= 0)
            {
                return "Lütfen tablodan silinecek berberi seçiniz.";
            }

            berberRepo.Sil(id);
            return "";
        }
    }
}