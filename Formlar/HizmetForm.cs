using System;
using System.Windows.Forms;
using berber_randevu_sistemi.Model;
using berber_randevu_sistemi.Service;

namespace berber_randevu_sistemi.Formlar
{
    public partial class HizmetForm : Form
    {
        HizmetService hizmetService = new HizmetService();
        int seciliId = 0;

        public HizmetForm()
        {
            InitializeComponent();
        }

        private void HizmetForm_Load(object sender, EventArgs e)
        {
            lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd");
            Listele();
        }

        void Listele()
        {
            dgvHizmetler.DataSource = hizmetService.TumunuGetir();

            if (dgvHizmetler.Columns["HizmetAdi"] != null) dgvHizmetler.Columns["HizmetAdi"].HeaderText = "Hizmet Adı";
            if (dgvHizmetler.Columns["SureDakika"] != null) dgvHizmetler.Columns["SureDakika"].HeaderText = "Süre (Dk)";
            if (dgvHizmetler.Columns["Ucret"] != null) dgvHizmetler.Columns["Ucret"].HeaderText = "Ücret (TL)";
        }

        void Temizle()
        {
            seciliId = 0;
            txtHizmetAdi.Clear();
            txtSure.Clear();
            txtUcret.Clear();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            int sure;
            decimal ucret;

            if (!int.TryParse(txtSure.Text, out sure))
            {
                MessageBox.Show("Lütfen süreyi sayı olarak giriniz (Örn: 30).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtUcret.Text, out ucret))
            {
                MessageBox.Show("Lütfen ücreti geçerli bir sayı olarak giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hizmet h = new Hizmet();
            h.HizmetAdi = txtHizmetAdi.Text.Trim();
            h.SureDakika = sure;
            h.Ucret = ucret;

            string sonuc = hizmetService.Ekle(h);
            if (sonuc == "")
            {
                MessageBox.Show("Hizmet başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            int sure;
            decimal ucret;

            if (!int.TryParse(txtSure.Text, out sure))
            {
                MessageBox.Show("Lütfen süreyi sayı olarak giriniz (Örn: 30).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtUcret.Text, out ucret))
            {
                MessageBox.Show("Lütfen ücreti geçerli bir sayı olarak giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hizmet h = new Hizmet();
            h.Id = seciliId;
            h.HizmetAdi = txtHizmetAdi.Text.Trim();
            h.SureDakika = sure;
            h.Ucret = ucret;

            string sonuc = hizmetService.Guncelle(h);
            if (sonuc == "")
            {
                MessageBox.Show("Hizmet bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lütfen tablodan silinecek hizmeti seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili hizmeti silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                string sonuc = hizmetService.Sil(seciliId);
                if (sonuc == "")
                {
                    MessageBox.Show("Hizmet silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void dgvHizmetler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvHizmetler.Rows[e.RowIndex];
                seciliId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtHizmetAdi.Text = satir.Cells["HizmetAdi"].Value.ToString();
                txtSure.Text = satir.Cells["SureDakika"].Value.ToString();
                txtUcret.Text = satir.Cells["Ucret"].Value.ToString();
            }
        }
    }
}