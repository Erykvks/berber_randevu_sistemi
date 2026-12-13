using System;
using System.Collections.Generic;
using berber_randevu_sistemi.Model;
using berber_randevu_sistemi.Repository;
using berber_randevu_sistemi.Validator;

namespace berber_randevu_sistemi.Service
{
    public class RandevuService
    {
        RandevuRepository randevuRepo = new RandevuRepository();
        RandevuValidator randevuValidator = new RandevuValidator();

        public List<Randevu> TumunuGetir()
        {
            return randevuRepo.TumunuGetir();
        }

        public string Ekle(Randevu randevu)
        {
            string hata = randevuValidator.Dogrula(randevu);
            if (hata != "")
            {
                return hata;
            }

            if (randevuRepo.CakismaVarMi(randevu.BerberId, randevu.RandevuTarihi, randevu.Saat))
            {
                return "Seçilen berberin bu tarih ve saatte başka bir randevusu bulunmaktadır.";
            }

            randevuRepo.Ekle(randevu);
            return "";
        }

        public string Guncelle(Randevu randevu)
        {
            if (randevu.Id <= 0)
            {
                return "Lütfen tablodan güncellenecek randevuyu seçiniz.";
            }

            string hata = randevuValidator.Dogrula(randevu);
            if (hata != "")
            {
                return hata;
            }

            if (randevuRepo.CakismaVarMi(randevu.BerberId, randevu.RandevuTarihi, randevu.Saat, randevu.Id))
            {
                return "Seçilen berberin bu tarih ve saatte başka bir randevusu bulunmaktadır.";
            }

            randevuRepo.Guncelle(randevu);
            return "";
        }

        public string Sil(int id)
        {
            if (id <= 0)
            {
                return "Lütfen tablodan silinecek randevuyu seçiniz.";
            }

            randevuRepo.Sil(id);
            return "";
        }
    }
}