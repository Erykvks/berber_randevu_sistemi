namespace berber_randevu_sistemi.Formlar
{
    partial class HizmetForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpBilgiler = new System.Windows.Forms.GroupBox();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.txtUcret = new System.Windows.Forms.TextBox();
            this.lblUcret = new System.Windows.Forms.Label();
            this.txtSure = new System.Windows.Forms.TextBox();
            this.lblSure = new System.Windows.Forms.Label();
            this.txtHizmetAdi = new System.Windows.Forms.TextBox();
            this.lblHizmetAdi = new System.Windows.Forms.Label();
            this.grpListe = new System.Windows.Forms.GroupBox();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.dgvHizmetler = new System.Windows.Forms.DataGridView();
            this.pnlUst.SuspendLayout();
            this.grpBilgiler.SuspendLayout();
            this.grpListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHizmetler)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlUst.Controls.Add(this.lblTarih);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1120, 75);
            this.pnlUst.TabIndex = 0;
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblTarih.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblTarih.Location = new System.Drawing.Point(860, 26);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(210, 21);
            this.lblTarih.TabIndex = 1;
            this.lblTarih.Text = "14 Aralık 2026, Pazartesi";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(25, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(360, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "✂ HİZMET YÖNETİM PANELİ";
            // 
            // grpBilgiler
            // 
            this.grpBilgiler.Controls.Add(this.btnSil);
            this.grpBilgiler.Controls.Add(this.btnGuncelle);
            this.grpBilgiler.Controls.Add(this.btnKaydet);
            this.grpBilgiler.Controls.Add(this.txtUcret);
            this.grpBilgiler.Controls.Add(this.lblUcret);
            this.grpBilgiler.Controls.Add(this.txtSure);
            this.grpBilgiler.Controls.Add(this.lblSure);
            this.grpBilgiler.Controls.Add(this.txtHizmetAdi);
            this.grpBilgiler.Controls.Add(this.lblHizmetAdi);
            this.grpBilgiler.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpBilgiler.ForeColor = System.Drawing.Color.White;
            this.grpBilgiler.Location = new System.Drawing.Point(25, 95);
            this.grpBilgiler.Name = "grpBilgiler";
            this.grpBilgiler.Size = new System.Drawing.Size(380, 475);
            this.grpBilgiler.TabIndex = 1;
            this.grpBilgiler.TabStop = false;
            this.grpBilgiler.Text = "Hizmet Bilgileri";
            // 
            // lblHizmetAdi
            // 
            this.lblHizmetAdi.AutoSize = true;
            this.lblHizmetAdi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblHizmetAdi.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblHizmetAdi.Location = new System.Drawing.Point(20, 60);
            this.lblHizmetAdi.Name = "lblHizmetAdi";
            this.lblHizmetAdi.Size = new System.Drawing.Size(80, 19);
            this.lblHizmetAdi.TabIndex = 0;
            this.lblHizmetAdi.Text = "Hizmet Adı:";
            // 
            // txtHizmetAdi
            // 
            this.txtHizmetAdi.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtHizmetAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHizmetAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtHizmetAdi.ForeColor = System.Drawing.Color.White;
            this.txtHizmetAdi.Location = new System.Drawing.Point(130, 57);
            this.txtHizmetAdi.Name = "txtHizmetAdi";
            this.txtHizmetAdi.Size = new System.Drawing.Size(225, 25);
            this.txtHizmetAdi.TabIndex = 1;
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblSure.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblSure.Location = new System.Drawing.Point(20, 130);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(75, 19);
            this.lblSure.TabIndex = 2;
            this.lblSure.Text = "Süre (Dk):";
            // 
            // txtSure
            // 
            this.txtSure.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtSure.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSure.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSure.ForeColor = System.Drawing.Color.White;
            this.txtSure.Location = new System.Drawing.Point(130, 127);
            this.txtSure.Name = "txtSure";
            this.txtSure.Size = new System.Drawing.Size(225, 25);
            this.txtSure.TabIndex = 3;
            // 
            // lblUcret
            // 
            this.lblUcret.AutoSize = true;
            this.lblUcret.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblUcret.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblUcret.Location = new System.Drawing.Point(20, 200);
            this.lblUcret.Name = "lblUcret";
            this.lblUcret.Size = new System.Drawing.Size(73, 19);
            this.lblUcret.TabIndex = 4;
            this.lblUcret.Text = "Ücret (TL):";
            // 
            // txtUcret
            // 
            this.txtUcret.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtUcret.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUcret.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUcret.ForeColor = System.Drawing.Color.White;
            this.txtUcret.Location = new System.Drawing.Point(130, 197);
            this.txtUcret.Name = "txtUcret";
            this.txtUcret.Size = new System.Drawing.Size(225, 25);
            this.txtUcret.TabIndex = 5;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(20, 395);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 45);
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(137, 395);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(105, 45);
            this.btnGuncelle.TabIndex = 7;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(254, 395);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(101, 45);
            this.btnSil.TabIndex = 8;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // grpListe
            // 
            this.grpListe.Controls.Add(this.btnTemizle);
            this.grpListe.Controls.Add(this.dgvHizmetler);
            this.grpListe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpListe.ForeColor = System.Drawing.Color.White;
            this.grpListe.Location = new System.Drawing.Point(425, 95);
            this.grpListe.Name = "grpListe";
            this.grpListe.Size = new System.Drawing.Size(670, 475);
            this.grpListe.TabIndex = 2;
            this.grpListe.TabStop = false;
            this.grpListe.Text = "Mevcut Hizmetler";
            // 
            // dgvHizmetler
            // 
            this.dgvHizmetler.AllowUserToAddRows = false;
            this.dgvHizmetler.AllowUserToDeleteRows = false;
            this.dgvHizmetler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHizmetler.BackgroundColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.dgvHizmetler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvHizmetler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvHizmetler.ColumnHeadersHeight = 35;
            this.dgvHizmetler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvHizmetler.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvHizmetler.EnableHeadersVisualStyles = false;
            this.dgvHizmetler.GridColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.dgvHizmetler.Location = new System.Drawing.Point(18, 35);
            this.dgvHizmetler.MultiSelect = false;
            this.dgvHizmetler.Name = "dgvHizmetler";
            this.dgvHizmetler.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvHizmetler.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvHizmetler.RowHeadersWidth = 30;
            this.dgvHizmetler.RowTemplate.Height = 28;
            this.dgvHizmetler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHizmetler.Size = new System.Drawing.Size(634, 370);
            this.dgvHizmetler.TabIndex = 0;
            this.dgvHizmetler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHizmetler_CellClick);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(542, 418);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(110, 38);
            this.btnTemizle.TabIndex = 1;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // HizmetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(23, 32, 48);
            this.ClientSize = new System.Drawing.Size(1120, 595);
            this.Controls.Add(this.grpListe);
            this.Controls.Add(this.grpBilgiler);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "HizmetForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Berber Randevu Yönetim Sistemi - Hizmet İşlemleri";
            this.Load += new System.EventHandler(this.HizmetForm_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.grpBilgiler.ResumeLayout(false);
            this.grpBilgiler.PerformLayout();
            this.grpListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHizmetler)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.GroupBox grpBilgiler;
        private System.Windows.Forms.Label lblHizmetAdi;
        private System.Windows.Forms.TextBox txtHizmetAdi;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.TextBox txtSure;
        private System.Windows.Forms.Label lblUcret;
        private System.Windows.Forms.TextBox txtUcret;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.GroupBox grpListe;
        private System.Windows.Forms.DataGridView dgvHizmetler;
        private System.Windows.Forms.Button btnTemizle;
    }
}