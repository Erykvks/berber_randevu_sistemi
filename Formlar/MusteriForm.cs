using System;
using System.Windows.Forms;
using berber_randevu_sistemi.Model;
using berber_randevu_sistemi.Service;

namespace berber_randevu_sistemi.Formlar
{
    public partial class MusteriForm : Form
    {
        MusteriService musteriService = new MusteriService();
        int seciliId = 0;

        public MusteriForm()
        {
            InitializeComponent();
        }

        private void MusteriForm_Load(object sender, EventArgs e)
        {
            lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd");
            Listele();
        }

        void Listele()
        {
            dgvMusteriler.DataSource = musteriService.TumunuGetir();

            if (dgvMusteriler.Columns["AdSoyad"] != null) dgvMusteriler.Columns["AdSoyad"].HeaderText = "Ad Soyad";
            if (dgvMusteriler.Columns["Telefon"] != null) dgvMusteriler.Columns["Telefon"].HeaderText = "Telefon";
            if (dgvMusteriler.Columns["Notlar"] != null) dgvMusteriler.Columns["Notlar"].HeaderText = "Notlar";
        }

        void Temizle()
        {
            seciliId = 0;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtNotlar.Clear();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Musteri m = new Musteri();
            m.AdSoyad = txtAdSoyad.Text.Trim();
            m.Telefon = txtTelefon.Text.Trim();
            m.Notlar = txtNotlar.Text.Trim();

            string sonuc = musteriService.Ekle(m);
            if (sonuc == "")
            {
                MessageBox.Show("Müşteri başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                Temizle();
            }
            else
            {
                MessageBox.Show(sonuc, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            Musteri m = new Musteri();
            m.Id = seciliId;
            m.AdSoyad = txtAdSoyad.Text.Trim();
            m.Telefon = txtTelefon.Text.Trim();
            m.Notlar = txtNotlar.Text.Trim();

            string sonuc = musteriService.Guncelle(m);
            if (sonuc == "")
            {
                MessageBox.Show("Müşteri bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                Temizle();
            }
            else
            {
                MessageBox.Show(sonuc, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliId <= 0)
            {
                MessageBox.Show("Lütfen tablodan silinecek müşteriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                string sonuc = musteriService.Sil(seciliId);
                if (sonuc == "")
                {
                    MessageBox.Show("Müşteri silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele();
                    Temizle();
                }
                else
                {
                    MessageBox.Show(sonuc, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvMusteriler.Rows[e.RowIndex];
                seciliId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtAdSoyad.Text = satir.Cells["AdSoyad"].Value.ToString();
                txtTelefon.Text = satir.Cells["Telefon"].Value.ToString();
                txtNotlar.Text = satir.Cells["Notlar"].Value?.ToString() ?? "";
            }
        }
    }
}