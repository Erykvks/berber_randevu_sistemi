using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using berber_randevu_sistemi.Model;

namespace berber_randevu_sistemi.Repository
{
    public class RandevuRepository
    {
        // Bütün randevuları müşteri, berber ve hizmet isimleriyle beraber listelemek için
        public List<Randevu> TumunuGetir()
        {
            List<Randevu> liste = new List<Randevu>();

            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                // Tablolardaki id'ler yerine isimler gözüksün diye tabloları birleştirdim
                string sorgu = @"SELECT r.*, m.AdSoyad AS MusteriAdi, b.AdSoyad AS BerberAdi, h.HizmetAdi 
                                 FROM Randevular r
                                 INNER JOIN Musteriler m ON r.MusteriId = m.Id
                                 INNER JOIN Berberler b ON r.BerberId = b.Id
                                 INNER JOIN Hizmetler h ON r.HizmetId = h.Id
                                 ORDER BY r.RandevuTarihi DESC, r.Saat ASC";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                MySqlDataReader okuyucu = komut.ExecuteReader();

                while (okuyucu.Read())
                {
                    Randevu r = new Randevu();
                    r.Id = Convert.ToInt32(okuyucu["Id"]);
                    r.MusteriId = Convert.ToInt32(okuyucu["MusteriId"]);
                    r.BerberId = Convert.ToInt32(okuyucu["BerberId"]);
                    r.HizmetId = Convert.ToInt32(okuyucu["HizmetId"]);
                    r.RandevuTarihi = Convert.ToDateTime(okuyucu["RandevuTarihi"]);
                    r.Saat = (TimeSpan)okuyucu["Saat"];
                    r.Durum = okuyucu["Durum"].ToString();

                    // Ekrandaki tabloda isimleri göstermek için
                    r.MusteriAdi = okuyucu["MusteriAdi"].ToString();
                    r.BerberAdi = okuyucu["BerberAdi"].ToString();
                    r.HizmetAdi = okuyucu["HizmetAdi"].ToString();

                    liste.Add(r);
                }
            }

            return liste;
        }

        // Seçilen berberin o tarih ve saatte başka randevusu var mı diye kontrol ettirdim
        public bool CakismaVarMi(int berberId, DateTime tarih, TimeSpan saat, int haricRandevuId = 0)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                // İptal edilmemiş randevular içinde aynı berber, tarih ve saat var mı sayıyoruz
                string sorgu = @"SELECT COUNT(*) FROM Randevular 
                                 WHERE BerberId = @berberId 
                                 AND RandevuTarihi = @tarih 
                                 AND Saat = @saat 
                                 AND Durum != 'İptal Edildi'
                                 AND Id != @haricId";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@berberId", berberId);
                komut.Parameters.AddWithValue("@tarih", tarih.Date);
                komut.Parameters.AddWithValue("@saat", saat);
                komut.Parameters.AddWithValue("@haricId", haricRandevuId);

                int kayitSayisi = Convert.ToInt32(komut.ExecuteScalar());
                return kayitSayisi > 0;
            }
        }

        // Yeni randevu ekleme
        public void Ekle(Randevu randevu)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = @"INSERT INTO Randevular (MusteriId, BerberId, HizmetId, RandevuTarihi, Saat, Durum) 
                                 VALUES (@musteriId, @berberId, @hizmetId, @tarih, @saat, @durum)";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@musteriId", randevu.MusteriId);
                komut.Parameters.AddWithValue("@berberId", randevu.BerberId);
                komut.Parameters.AddWithValue("@hizmetId", randevu.HizmetId);
                komut.Parameters.AddWithValue("@tarih", randevu.RandevuTarihi.Date);
                komut.Parameters.AddWithValue("@saat", randevu.Saat);
                komut.Parameters.AddWithValue("@durum", randevu.Durum);
                komut.ExecuteNonQuery();
            }
        }

        // Mevcut randevuyu güncelleme
        public void Guncelle(Randevu randevu)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = @"UPDATE Randevular 
                                 SET MusteriId = @musteriId, BerberId = @berberId, HizmetId = @hizmetId, 
                                     RandevuTarihi = @tarih, Saat = @saat, Durum = @durum 
                                 WHERE Id = @id";

                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@musteriId", randevu.MusteriId);
                komut.Parameters.AddWithValue("@berberId", randevu.BerberId);
                komut.Parameters.AddWithValue("@hizmetId", randevu.HizmetId);
                komut.Parameters.AddWithValue("@tarih", randevu.RandevuTarihi.Date);
                komut.Parameters.AddWithValue("@saat", randevu.Saat);
                komut.Parameters.AddWithValue("@durum", randevu.Durum);
                komut.Parameters.AddWithValue("@id", randevu.Id);
                komut.ExecuteNonQuery();
            }
        }

        // Id'ye göre randevu silme
        public void Sil(int id)
        {
            using (MySqlConnection baglanti = VeritabaniBaglantisi.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "DELETE FROM Randevular WHERE Id = @id";
                MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
            }
        }
    }
}