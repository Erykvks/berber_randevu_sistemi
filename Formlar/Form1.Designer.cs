namespace berber_randevu_sistemi.Formlar
{
    partial class Form1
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
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnRandevular = new System.Windows.Forms.Button();
            this.btnMusteriler = new System.Windows.Forms.Button();
            this.btnBerberler = new System.Windows.Forms.Button();
            this.btnHizmetler = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.pnlUst.SuspendLayout();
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
            this.pnlUst.Size = new System.Drawing.Size(800, 80);
            this.pnlUst.TabIndex = 0;
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblTarih.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblTarih.Location = new System.Drawing.Point(560, 30);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(180, 20);
            this.lblTarih.TabIndex = 1;
            this.lblTarih.Text = "14 Aralık 2026, Pazartesi";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(30, 22);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(365, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "BERBER RANDEVU SİSTEMİ";
            // 
            // btnRandevular
            // 
            this.btnRandevular.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnRandevular.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRandevular.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnRandevular.FlatAppearance.BorderSize = 2;
            this.btnRandevular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRandevular.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnRandevular.ForeColor = System.Drawing.Color.White;
            this.btnRandevular.Location = new System.Drawing.Point(130, 130);
            this.btnRandevular.Name = "btnRandevular";
            this.btnRandevular.Size = new System.Drawing.Size(240, 110);
            this.btnRandevular.TabIndex = 1;
            this.btnRandevular.Text = "RANDEVULAR";
            this.btnRandevular.UseVisualStyleBackColor = false;
            this.btnRandevular.Click += new System.EventHandler(this.btnRandevular_Click);
            // 
            // btnMusteriler
            // 
            this.btnMusteriler.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnMusteriler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMusteriler.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnMusteriler.FlatAppearance.BorderSize = 2;
            this.btnMusteriler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriler.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnMusteriler.ForeColor = System.Drawing.Color.White;
            this.btnMusteriler.Location = new System.Drawing.Point(430, 130);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Size = new System.Drawing.Size(240, 110);
            this.btnMusteriler.TabIndex = 2;
            this.btnMusteriler.Text = "MÜŞTERİLER";
            this.btnMusteriler.UseVisualStyleBackColor = false;
            this.btnMusteriler.Click += new System.EventHandler(this.btnMusteriler_Click);
            // 
            // btnBerberler
            // 
            this.btnBerberler.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnBerberler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBerberler.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnBerberler.FlatAppearance.BorderSize = 2;
            this.btnBerberler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBerberler.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnBerberler.ForeColor = System.Drawing.Color.White;
            this.btnBerberler.Location = new System.Drawing.Point(130, 270);
            this.btnBerberler.Name = "btnBerberler";
            this.btnBerberler.Size = new System.Drawing.Size(240, 110);
            this.btnBerberler.TabIndex = 3;
            this.btnBerberler.Text = "BERBERLER";
            this.btnBerberler.UseVisualStyleBackColor = false;
            this.btnBerberler.Click += new System.EventHandler(this.btnBerberler_Click);
            // 
            // btnHizmetler
            // 
            this.btnHizmetler.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnHizmetler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHizmetler.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnHizmetler.FlatAppearance.BorderSize = 2;
            this.btnHizmetler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHizmetler.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnHizmetler.ForeColor = System.Drawing.Color.White;
            this.btnHizmetler.Location = new System.Drawing.Point(430, 270);
            this.btnHizmetler.Name = "btnHizmetler";
            this.btnHizmetler.Size = new System.Drawing.Size(240, 110);
            this.btnHizmetler.TabIndex = 4;
            this.btnHizmetler.Text = "HİZMETLER";
            this.btnHizmetler.UseVisualStyleBackColor = false;
            this.btnHizmetler.Click += new System.EventHandler(this.btnHizmetler_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(550, 415);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(120, 38);
            this.btnCikis.TabIndex = 5;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(23, 32, 48);
            this.ClientSize = new System.Drawing.Size(800, 480);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnHizmetler);
            this.Controls.Add(this.btnBerberler);
            this.Controls.Add(this.btnMusteriler);
            this.Controls.Add(this.btnRandevular);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Berber Randevu Yönetim Sistemi - Ana Menü";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Button btnRandevular;
        private System.Windows.Forms.Button btnMusteriler;
        private System.Windows.Forms.Button btnBerberler;
        private System.Windows.Forms.Button btnHizmetler;
        private System.Windows.Forms.Button btnCikis;
    }
}