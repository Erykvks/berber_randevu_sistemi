namespace berber_randevu_sistemi.Formlar
{
    partial class RandevuForm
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
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.txtSaat = new System.Windows.Forms.TextBox();
            this.lblSaat = new System.Windows.Forms.Label();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.lblTarihSec = new System.Windows.Forms.Label();
            this.cmbHizmet = new System.Windows.Forms.ComboBox();
            this.lblHizmet = new System.Windows.Forms.Label();
            this.cmbBerber = new System.Windows.Forms.ComboBox();
            this.lblBerber = new System.Windows.Forms.Label();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.lblMusteri = new System.Windows.Forms.Label();
            this.grpListe = new System.Windows.Forms.GroupBox();
            this.cmbDurumFiltre = new System.Windows.Forms.ComboBox();
            this.lblFiltre = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.dgvRandevular = new System.Windows.Forms.DataGridView();
            this.pnlUst.SuspendLayout();
            this.grpBilgiler.SuspendLayout();
            this.grpListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).BeginInit();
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
            this.lblBaslik.Size = new System.Drawing.Size(375, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "✂ RANDEVU YÖNETİM PANELİ";
            // 
            // grpBilgiler
            // 
            this.grpBilgiler.Controls.Add(this.btnSil);
            this.grpBilgiler.Controls.Add(this.btnGuncelle);
            this.grpBilgiler.Controls.Add(this.btnKaydet);
            this.grpBilgiler.Controls.Add(this.cmbDurum);
            this.grpBilgiler.Controls.Add(this.lblDurum);
            this.grpBilgiler.Controls.Add(this.txtSaat);
            this.grpBilgiler.Controls.Add(this.lblSaat);
            this.grpBilgiler.Controls.Add(this.dtpTarih);
            this.grpBilgiler.Controls.Add(this.lblTarihSec);
            this.grpBilgiler.Controls.Add(this.cmbHizmet);
            this.grpBilgiler.Controls.Add(this.lblHizmet);
            this.grpBilgiler.Controls.Add(this.cmbBerber);
            this.grpBilgiler.Controls.Add(this.lblBerber);
            this.grpBilgiler.Controls.Add(this.cmbMusteri);
            this.grpBilgiler.Controls.Add(this.lblMusteri);
            this.grpBilgiler.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpBilgiler.ForeColor = System.Drawing.Color.White;
            this.grpBilgiler.Location = new System.Drawing.Point(25, 95);
            this.grpBilgiler.Name = "grpBilgiler";
            this.grpBilgiler.Size = new System.Drawing.Size(380, 475);
            this.grpBilgiler.TabIndex = 1;
            this.grpBilgiler.TabStop = false;
            this.grpBilgiler.Text = "Randevu Bilgileri";
            // 
            // lblMusteri
            // 
            this.lblMusteri.AutoSize = true;
            this.lblMusteri.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblMusteri.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblMusteri.Location = new System.Drawing.Point(20, 45);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.Size = new System.Drawing.Size(96, 19);
            this.lblMusteri.TabIndex = 0;
            this.lblMusteri.Text = "Müşteri Seçin:";
            // 
            // cmbMusteri
            // 
            this.cmbMusteri.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMusteri.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMusteri.ForeColor = System.Drawing.Color.White;
            this.cmbMusteri.FormattingEnabled = true;
            this.cmbMusteri.Location = new System.Drawing.Point(135, 42);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(220, 25);
            this.cmbMusteri.TabIndex = 1;
            // 
            // lblBerber
            // 
            this.lblBerber.AutoSize = true;
            this.lblBerber.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblBerber.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblBerber.Location = new System.Drawing.Point(20, 100);
            this.lblBerber.Name = "lblBerber";
            this.lblBerber.Size = new System.Drawing.Size(90, 19);
            this.lblBerber.TabIndex = 2;
            this.lblBerber.Text = "Berber Seçin:";
            // 
            // cmbBerber
            // 
            this.cmbBerber.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cmbBerber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBerber.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbBerber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbBerber.ForeColor = System.Drawing.Color.White;
            this.cmbBerber.FormattingEnabled = true;
            this.cmbBerber.Location = new System.Drawing.Point(135, 97);
            this.cmbBerber.Name = "cmbBerber";
            this.cmbBerber.Size = new System.Drawing.Size(220, 25);
            this.cmbBerber.TabIndex = 3;
            // 
            // lblHizmet
            // 
            this.lblHizmet.AutoSize = true;
            this.lblHizmet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblHizmet.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblHizmet.Location = new System.Drawing.Point(20, 155);
            this.lblHizmet.Name = "lblHizmet";
            this.lblHizmet.Size = new System.Drawing.Size(92, 19);
            this.lblHizmet.TabIndex = 4;
            this.lblHizmet.Text = "Hizmet Seçin:";
            // 
            // cmbHizmet
            // 
            this.cmbHizmet.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cmbHizmet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHizmet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbHizmet.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbHizmet.ForeColor = System.Drawing.Color.White;
            this.cmbHizmet.FormattingEnabled = true;
            this.cmbHizmet.Location = new System.Drawing.Point(135, 152);
            this.cmbHizmet.Name = "cmbHizmet";
            this.cmbHizmet.Size = new System.Drawing.Size(220, 25);
            this.cmbHizmet.TabIndex = 5;
            // 
            // lblTarihSec
            // 
            this.lblTarihSec.AutoSize = true;
            this.lblTarihSec.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblTarihSec.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblTarihSec.Location = new System.Drawing.Point(20, 210);
            this.lblTarihSec.Name = "lblTarihSec";
            this.lblTarihSec.Size = new System.Drawing.Size(79, 19);
            this.lblTarihSec.TabIndex = 6;
            this.lblTarihSec.Text = "Tarih Seçin:";
            // 
            // dtpTarih
            // 
            this.dtpTarih.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(135, 207);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(220, 25);
            this.dtpTarih.TabIndex = 7;
            // 
            // lblSaat
            // 
            this.lblSaat.AutoSize = true;
            this.lblSaat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblSaat.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblSaat.Location = new System.Drawing.Point(20, 265);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(76, 19);
            this.lblSaat.TabIndex = 8;
            this.lblSaat.Text = "Saat Seçin:";
            // 
            // txtSaat
            // 
            this.txtSaat.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtSaat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSaat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSaat.ForeColor = System.Drawing.Color.White;
            this.txtSaat.Location = new System.Drawing.Point(135, 262);
            this.txtSaat.Name = "txtSaat";
            this.txtSaat.Size = new System.Drawing.Size(220, 25);
            this.txtSaat.TabIndex = 9;
            this.txtSaat.Text = "14:30";
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblDurum.Location = new System.Drawing.Point(20, 320);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(53, 19);
            this.lblDurum.TabIndex = 10;
            this.lblDurum.Text = "Durum:";
            // 
            // cmbDurum
            // 
            this.cmbDurum.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDurum.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDurum.ForeColor = System.Drawing.Color.White;
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Items.AddRange(new object[] { "Bekliyor", "Tamamlandı", "İptal Edildi" });
            this.cmbDurum.Location = new System.Drawing.Point(135, 317);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(220, 25);
            this.cmbDurum.TabIndex = 11;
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
            this.btnKaydet.TabIndex = 12;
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
            this.btnGuncelle.TabIndex = 13;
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
            this.btnSil.TabIndex = 14;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // grpListe
            // 
            this.grpListe.Controls.Add(this.cmbDurumFiltre);
            this.grpListe.Controls.Add(this.lblFiltre);
            this.grpListe.Controls.Add(this.txtAra);
            this.grpListe.Controls.Add(this.lblAra);
            this.grpListe.Controls.Add(this.btnTemizle);
            this.grpListe.Controls.Add(this.dgvRandevular);
            this.grpListe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpListe.ForeColor = System.Drawing.Color.White;
            this.grpListe.Location = new System.Drawing.Point(425, 95);
            this.grpListe.Name = "grpListe";
            this.grpListe.Size = new System.Drawing.Size(670, 475);
            this.grpListe.TabIndex = 2;
            this.grpListe.TabStop = false;
            this.grpListe.Text = "Mevcut Randevular";
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblAra.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblAra.Location = new System.Drawing.Point(18, 36);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(113, 17);
            this.lblAra.TabIndex = 2;
            this.lblAra.Text = "Müşteri / Berber:";
            // 
            // txtAra
            // 
            this.txtAra.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAra.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAra.ForeColor = System.Drawing.Color.White;
            this.txtAra.Location = new System.Drawing.Point(135, 33);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(230, 24);
            this.txtAra.TabIndex = 3;
            this.txtAra.TextChanged += new System.EventHandler(this.Filtrele);
            // 
            // lblFiltre
            // 
            this.lblFiltre.AutoSize = true;
            this.lblFiltre.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblFiltre.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblFiltre.Location = new System.Drawing.Point(395, 36);
            this.lblFiltre.Name = "lblFiltre";
            this.lblFiltre.Size = new System.Drawing.Size(87, 17);
            this.lblFiltre.TabIndex = 4;
            this.lblFiltre.Text = "Durum Filtre:";
            // 
            // cmbDurumFiltre
            // 
            this.cmbDurumFiltre.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cmbDurumFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurumFiltre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDurumFiltre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDurumFiltre.ForeColor = System.Drawing.Color.White;
            this.cmbDurumFiltre.FormattingEnabled = true;
            this.cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Bekliyor", "Tamamlandı", "İptal Edildi" });
            this.cmbDurumFiltre.Location = new System.Drawing.Point(487, 33);
            this.cmbDurumFiltre.Name = "cmbDurumFiltre";
            this.cmbDurumFiltre.Size = new System.Drawing.Size(165, 24);
            this.cmbDurumFiltre.TabIndex = 5;
            this.cmbDurumFiltre.SelectedIndexChanged += new System.EventHandler(this.Filtrele);
            // 
            // dgvRandevular
            // 
            this.dgvRandevular.AllowUserToAddRows = false;
            this.dgvRandevular.AllowUserToDeleteRows = false;
            this.dgvRandevular.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRandevular.BackgroundColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.dgvRandevular.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRandevular.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRandevular.ColumnHeadersHeight = 35;
            this.dgvRandevular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRandevular.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRandevular.EnableHeadersVisualStyles = false;
            this.dgvRandevular.GridColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.dgvRandevular.Location = new System.Drawing.Point(18, 70);
            this.dgvRandevular.MultiSelect = false;
            this.dgvRandevular.Name = "dgvRandevular";
            this.dgvRandevular.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRandevular.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRandevular.RowHeadersWidth = 30;
            this.dgvRandevular.RowTemplate.Height = 28;
            this.dgvRandevular.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRandevular.Size = new System.Drawing.Size(634, 335);
            this.dgvRandevular.TabIndex = 0;
            this.dgvRandevular.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRandevular_CellClick);
            this.dgvRandevular.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvRandevular_CellFormatting);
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
            // RandevuForm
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
            this.Name = "RandevuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Berber Randevu Yönetim Sistemi - Randevu İşlemleri";
            this.Load += new System.EventHandler(this.RandevuForm_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.grpBilgiler.ResumeLayout(false);
            this.grpBilgiler.PerformLayout();
            this.grpListe.ResumeLayout(false);
            this.grpListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRandevular)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.GroupBox grpBilgiler;
        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.Label lblBerber;
        private System.Windows.Forms.ComboBox cmbBerber;
        private System.Windows.Forms.Label lblHizmet;
        private System.Windows.Forms.ComboBox cmbHizmet;
        private System.Windows.Forms.Label lblTarihSec;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.TextBox txtSaat;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.GroupBox grpListe;
        private System.Windows.Forms.DataGridView dgvRandevular;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblFiltre;
        private System.Windows.Forms.ComboBox cmbDurumFiltre;
    }
}