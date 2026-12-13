using System;
using System.Windows.Forms;
using berber_randevu_sistemi.Model;
using berber_randevu_sistemi.Service;

namespace berber_randevu_sistemi.Formlar
{
    public partial class BerberForm : Form
    {
        BerberService berberService = new BerberService();
        int seciliId = 0;

        public BerberForm()
        {
            InitializeComponent();
        }

        private void BerberForm_Load(object sender, EventArgs e)
        {
            lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd");
            Listele();
        }

        void Listele()
        {
            dgvBerberler.DataSource = berberService.TumunuGetir();

            if (dgvBerberler.Columns["AdSoyad"] != null) dgvBerberler.Columns["AdSoyad"].HeaderText = "Berber Adı Soyadı";
            if (dgvBerberler.Columns["Aktif"] != null) dgvBerberler.Columns["Aktif"].HeaderText = "Aktif Mi";
        }

        void Temizle()
        {
            seciliId = 0;
            txtAdSoyad.Clear();
            chkAktif.Checked = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Berber b = new Berber();
            b.AdSoyad = txtAdSoyad.Text.Trim();
            b.Aktif = chkAktif.Checked;

            string sonuc = berberService.Ekle(b);
            if (sonuc == "")
            {
                MessageBox.Show("Berber başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            Berber b = new Berber();
            b.Id = seciliId;
            b.AdSoyad = txtAdSoyad.Text.Trim();
            b.Aktif = chkAktif.Checked;

            string sonuc = berberService.Guncelle(b);
            if (sonuc == "")
            {
                MessageBox.Show("Berber bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lütfen tablodan silinecek berberi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili berberi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                string sonuc = berberService.Sil(seciliId);
                if (sonuc == "")
                {
                    MessageBox.Show("Berber silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void dgvBerberler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvBerberler.Rows[e.RowIndex];
                seciliId = Convert.ToInt32(satir.Cells["Id"].Value);
                txtAdSoyad.Text = satir.Cells["AdSoyad"].Value.ToString();
                chkAktif.Checked = Convert.ToBoolean(satir.Cells["Aktif"].Value);
            }
        }
    }
}