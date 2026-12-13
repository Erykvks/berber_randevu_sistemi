using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using berber_randevu_sistemi.Model;

namespace berber_randevu_sistemi.Repository
{
    public class MusteriRepository
    {
        public List<Musteri> TumunuGetir()
        {
            List<Musteri> liste = new List<Musteri>();

            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM Musteriler ORDER BY Id DESC";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Musteri m = new Musteri();
                    m.Id = Convert.ToInt32(okuyucu["Id"]);
                    m.AdSoyad = okuyucu["AdSoyad"].ToString();
                    m.Telefon = okuyucu["Telefon"].ToString();
                    m.Notlar = okuyucu["Notlar"].ToString();
                    liste.Add(m);
                }
            }

            return liste;
        }

        public void Ekle(Musteri musteri)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Musteriler (AdSoyad, Telefon, Notlar) VALUES (@adSoyad, @telefon, @notlar)";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
                komut.Parameters.AddWithValue("@telefon", musteri.Telefon);
                komut.Parameters.AddWithValue("@notlar", musteri.Notlar ?? "");
                komut.ExecuteNonQuery();
            }
        }

        public void Guncelle(Musteri musteri)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE Musteriler SET AdSoyad = @adSoyad, Telefon = @telefon, Notlar = @notlar WHERE Id = @id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad);
                komut.Parameters.AddWithValue("@telefon", musteri.Telefon);
                komut.Parameters.AddWithValue("@notlar", musteri.Notlar ?? "");
                komut.Parameters.AddWithValue("@id", musteri.Id);
                komut.ExecuteNonQuery();
            }
        }

        public void Sil(int id)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "DELETE FROM Musteriler WHERE Id = @id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
        }
    }
}