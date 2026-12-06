using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using berber_randevu_sistemi.Model;

namespace berber_randevu_sistemi.Repository
{
    public class BerberRepository
    {
        // Bütün berberleri listelemek için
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
                    b.AktifMi = Convert.ToBoolean(okuyucu["AktifMi"]);
                    liste.Add(b);
                }
            }

            return liste;
        }

        // Randevu ekranında sadece aktif çalışan berberleri göstermek için
        public List<Berber> AktifleriGetir()
        {
            List<Berber> liste = new List<Berber>();

            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM Berberler WHERE AktifMi = 1";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Berber b = new Berber();
                    b.Id = Convert.ToInt32(okuyucu["Id"]);
                    b.AdSoyad = okuyucu["AdSoyad"].ToString();
                    b.AktifMi = Convert.ToBoolean(okuyucu["AktifMi"]);
                    liste.Add(b);
                }
            }

            return liste;
        }

        // Yeni berber ekleme
        public void Ekle(Berber berber)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Berberler (AdSoyad, AktifMi) VALUES (@adSoyad, @aktifMi)";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@adSoyad", berber.AdSoyad);
                komut.Parameters.AddWithValue("@aktifMi", berber.AktifMi);
                komut.ExecuteNonQuery();
            }
        }

        // Berber bilgilerini güncelleme
        public void Guncelle(Berber berber)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE Berberler SET AdSoyad = @adSoyad, AktifMi = @aktifMi WHERE Id = @id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@adSoyad", berber.AdSoyad);
                komut.Parameters.AddWithValue("@aktifMi", berber.AktifMi);
                komut.Parameters.AddWithValue("@id", berber.Id);
                komut.ExecuteNonQuery();
            }
        }

        // Id'ye göre berber silme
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