using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using berber_randevu_sistemi.Model;

namespace berber_randevu_sistemi.Repository
{
    public class BerberRepository
    {
        public List<Berber> TumunuGetir()
        {
            List<Berber> liste = new List<Berber>();

            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM Berberler ORDER BY Id DESC";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Berber b = new Berber();
                    b.Id = Convert.ToInt32(okuyucu["Id"]);
                    b.AdSoyad = okuyucu["AdSoyad"].ToString();
                    b.Aktif = Convert.ToBoolean(okuyucu["AktifMi"]);
                    liste.Add(b);
                }
            }

            return liste;
        }

        public void Ekle(Berber berber)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Berberler (AdSoyad, AktifMi) VALUES (@adSoyad, @aktif)";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@adSoyad", berber.AdSoyad);
                komut.Parameters.AddWithValue("@aktif", berber.Aktif);
                komut.ExecuteNonQuery();
            }
        }

        public void Guncelle(Berber berber)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE Berberler SET AdSoyad = @adSoyad, AktifMi = @aktif WHERE Id = @id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@adSoyad", berber.AdSoyad);
                komut.Parameters.AddWithValue("@aktif", berber.Aktif);
                komut.Parameters.AddWithValue("@id", berber.Id);
                komut.ExecuteNonQuery();
            }
        }

        public void Sil(int id)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "DELETE FROM Berberler WHERE Id = @id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
        }
    }
}