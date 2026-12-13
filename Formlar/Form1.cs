using System;
using System.Windows.Forms;

namespace berber_randevu_sistemi.Formlar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd");
        }

        private void btnRandevular_Click(object sender, EventArgs e)
        {
            RandevuForm frm = new RandevuForm();
            frm.ShowDialog();
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            MusteriForm frm = new MusteriForm();
            frm.ShowDialog();
        }

        private void btnBerberler_Click(object sender, EventArgs e)
        {
            BerberForm frm = new BerberForm();
            frm.ShowDialog();
        }

        private void btnHizmetler_Click(object sender, EventArgs e)
        {
            HizmetForm frm = new HizmetForm();
            frm.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}