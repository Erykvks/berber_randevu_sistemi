using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using berber_randevu_sistemi.Model;

namespace berber_randevu_sistemi.Repository
{
    public class HizmetRepository
    {
        // Bütün hizmetleri listelemek için
        public List<Hizmet> TumunuGetir()
        {
            List<Hizmet> liste = new List<Hizmet>();

            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM Hizmetler ORDER BY Id DESC";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Hizmet h = new Hizmet();
                    h.Id = Convert.ToInt32(okuyucu["Id"]);
                    h.HizmetAdi = okuyucu["HizmetAdi"].ToString();
                    h.SureDakika = Convert.ToInt32(okuyucu["SureDakika"]);
                    h.Ucret = Convert.ToDecimal(okuyucu["Ucret"]);
                    liste.Add(h);
                }
            }

            return liste;
        }

        // Yeni hizmet ekleme
        public void Ekle(Hizmet hizmet)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Hizmetler (HizmetAdi, SureDakika, Ucret) VALUES (@hizmetAdi, @sure, @ucret)";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@hizmetAdi", hizmet.HizmetAdi);
                komut.Parameters.AddWithValue("@sure", hizmet.SureDakika);
                komut.Parameters.AddWithValue("@ucret", hizmet.Ucret);
                komut.ExecuteNonQuery();
            }
        }

        // Hizmet bilgilerini güncelleme
        public void Guncelle(Hizmet hizmet)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE Hizmetler SET HizmetAdi = @hizmetAdi, SureDakika = @sure, Ucret = @ucret WHERE Id = @id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@hizmetAdi", hizmet.HizmetAdi);
                komut.Parameters.AddWithValue("@sure", hizmet.SureDakika);
                komut.Parameters.AddWithValue("@ucret", hizmet.Ucret);
                komut.Parameters.AddWithValue("@id", hizmet.Id);
                komut.ExecuteNonQuery();
            }
        }

        // Id'ye göre hizmet silme
        public void Sil(int id)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "DELETE FROM Hizmetler WHERE Id = @id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
        }
    }
}