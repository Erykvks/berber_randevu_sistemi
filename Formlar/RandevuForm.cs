using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using berber_randevu_sistemi.Model;
using berber_randevu_sistemi.Service;

namespace berber_randevu_sistemi.Formlar
{
    public partial class RandevuForm : Form
    {
        RandevuService randevuService = new RandevuService();
        MusteriService musteriService = new MusteriService();
        BerberService berberService = new BerberService();
        HizmetService hizmetService = new HizmetService();

        List<Randevu> tumRandevular = new List<Randevu>();
        int seciliId = 0;

        public RandevuForm()
        {
            InitializeComponent();
        }

        private void RandevuForm_Load(object sender, EventArgs e)
        {
            lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd");
            cmbDurum.SelectedIndex = 0;
            cmbDurumFiltre.SelectedIndex = 0;
            KutulariDoldur();
            Listele();
        }

        void KutulariDoldur()
        {
            cmbMusteri.DataSource = musteriService.TumunuGetir();
            cmbMusteri.DisplayMember = "AdSoyad";
            cmbMusteri.ValueMember = "Id";

            cmbBerber.DataSource = berberService.TumunuGetir();
            cmbBerber.DisplayMember = "AdSoyad";
            cmbBerber.ValueMember = "Id";

            cmbHizmet.DataSource = hizmetService.TumunuGetir();
            cmbHizmet.DisplayMember = "HizmetAdi";
            cmbHizmet.ValueMember = "Id";
        }

        void Listele()
        {
            tumRandevular = randevuService.TumunuGetir();
            TabloyuGuncelle(tumRandevular);
        }

        void TabloyuGuncelle(List<Randevu> liste)
        {
            dgvRandevular.DataSource = null;
            dgvRandevular.DataSource = liste;

            if (dgvRandevular.Columns["MusteriId"] != null) dgvRandevular.Columns["MusteriId"].Visible = false;
            if (dgvRandevular.Columns["BerberId"] != null) dgvRandevular.Columns["BerberId"].Visible = false;
            if (dgvRandevular.Columns["HizmetId"] != null) dgvRandevular.Columns["HizmetId"].Visible = false;

            if (dgvRandevular.Columns["MusteriAdi"] != null) dgvRandevular.Columns["MusteriAdi"].HeaderText = "Müşteri";
            if (dgvRandevular.Columns["BerberAdi"] != null) dgvRandevular.Columns["BerberAdi"].HeaderText = "Berber";
            if (dgvRandevular.Columns["HizmetAdi"] != null) dgvRandevular.Columns["HizmetAdi"].HeaderText = "Hizmet";
            if (dgvRandevular.Columns["RandevuTarihi"] != null) dgvRandevular.Columns["RandevuTarihi"].HeaderText = "Tarih";
        }

        private void Filtrele(object sender, EventArgs e)
        {
            if (tumRandevular == null) return;

            string aranan = txtAra.Text.Trim().ToLower();
            string seciliDurum = cmbDurumFiltre.Text;

            var filtrelenmis = tumRandevular.Where(r =>
                (string.IsNullOrEmpty(aranan) ||
                 (r.MusteriAdi != null && r.MusteriAdi.ToLower().Contains(aranan)) ||
                 (r.BerberAdi != null && r.BerberAdi.ToLower().Contains(aranan))) &&
                (seciliDurum == "Tümü" || string.IsNullOrEmpty(seciliDurum) || r.Durum == seciliDurum)
            ).ToList();

            TabloyuGuncelle(filtrelenmis);
        }

        void Temizle()
        {
            seciliId = 0;
            if (cmbMusteri.Items.Count > 0) cmbMusteri.SelectedIndex = 0;
            if (cmbBerber.Items.Count > 0) cmbBerber.SelectedIndex = 0;
            if (cmbHizmet.Items.Count > 0) cmbHizmet.SelectedIndex = 0;
            dtpTarih.Value = DateTime.Today;
            txtSaat.Text = "14:30";
            cmbDurum.SelectedIndex = 0;
            txtAra.Clear();
            cmbDurumFiltre.SelectedIndex = 0;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            TimeSpan saat;
            if (!TimeSpan.TryParse(txtSaat.Text, out saat))
            {
                MessageBox.Show("Lütfen saati doğru formatta giriniz (Örn: 14:30).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Randevu r = new Randevu();
            r.MusteriId = Convert.ToInt32(cmbMusteri.SelectedValue);
            r.BerberId = Convert.ToInt32(cmbBerber.SelectedValue);
            r.HizmetId = Convert.ToInt32(cmbHizmet.SelectedValue);
            r.RandevuTarihi = dtpTarih.Value.Date;
            r.Saat = saat;
            r.Durum = cmbDurum.Text;

            string sonuc = randevuService.Ekle(r);
            if (sonuc == "")
            {
                MessageBox.Show("Randevu başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            TimeSpan saat;
            if (!TimeSpan.TryParse(txtSaat.Text, out saat))
            {
                MessageBox.Show("Lütfen saati doğru formatta giriniz (Örn: 14:30).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Randevu r = new Randevu();
            r.Id = seciliId;
            r.MusteriId = Convert.ToInt32(cmbMusteri.SelectedValue);
            r.BerberId = Convert.ToInt32(cmbBerber.SelectedValue);
            r.HizmetId = Convert.ToInt32(cmbHizmet.SelectedValue);
            r.RandevuTarihi = dtpTarih.Value.Date;
            r.Saat = saat;
            r.Durum = cmbDurum.Text;

            string sonuc = randevuService.Guncelle(r);
            if (sonuc == "")
            {
                MessageBox.Show("Randevu güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lütfen tablodan silinecek randevuyu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili randevuyu silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                string sonuc = randevuService.Sil(seciliId);
                if (sonuc == "")
                {
                    MessageBox.Show("Randevu silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            Listele();
        }

        private void dgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvRandevular.Rows[e.RowIndex];
                seciliId = Convert.ToInt32(satir.Cells["Id"].Value);
                cmbMusteri.SelectedValue = Convert.ToInt32(satir.Cells["MusteriId"].Value);
                cmbBerber.SelectedValue = Convert.ToInt32(satir.Cells["BerberId"].Value);
                cmbHizmet.SelectedValue = Convert.ToInt32(satir.Cells["HizmetId"].Value);
                dtpTarih.Value = Convert.ToDateTime(satir.Cells["RandevuTarihi"].Value);
                txtSaat.Text = TimeSpan.Parse(satir.Cells["Saat"].Value.ToString()).ToString(@"hh\:mm");
                cmbDurum.Text = satir.Cells["Durum"].Value.ToString();
            }
        }

        private void dgvRandevular_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvRandevular.Columns[e.ColumnIndex].Name == "Durum" && e.Value != null)
            {
                string durum = e.Value.ToString();
                if (durum == "Tamamlandı")
                {
                    e.CellStyle.BackColor = Color.FromArgb(187, 247, 208);
                    e.CellStyle.ForeColor = Color.FromArgb(20, 83, 45);
                }
                else if (durum == "Bekliyor")
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 240, 138);
                    e.CellStyle.ForeColor = Color.FromArgb(113, 63, 18);
                }
                else if (durum == "İptal Edildi")
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 202, 202);
                    e.CellStyle.ForeColor = Color.FromArgb(127, 29, 29);
                }
            }
        }
    }
}