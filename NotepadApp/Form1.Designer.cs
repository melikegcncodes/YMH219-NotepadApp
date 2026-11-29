namespace NotepadApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblNotlar = new System.Windows.Forms.Label();
            this.lblNotBasligi = new System.Windows.Forms.Label();
            this.lblIcerik = new System.Windows.Forms.Label();
            this.lblTarihler = new System.Windows.Forms.Label();
            this.lstNotlar = new System.Windows.Forms.ListBox();
            this.txtBaslik = new System.Windows.Forms.TextBox();
            this.txtIcerik = new System.Windows.Forms.TextBox();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnYukle = new System.Windows.Forms.Button();
            this.btnTxtAktar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNotlar
            // 
            this.lblNotlar.AutoSize = true;
            this.lblNotlar.Location = new System.Drawing.Point(20, 20);
            this.lblNotlar.Name = "lblNotlar";
            this.lblNotlar.Size = new System.Drawing.Size(91, 25);
            this.lblNotlar.TabIndex = 0;
            this.lblNotlar.Text = "Notlarım";
            // 
            // lblNotBasligi
            // 
            this.lblNotBasligi.AutoSize = true;
            this.lblNotBasligi.Location = new System.Drawing.Point(400, 20);
            this.lblNotBasligi.Name = "lblNotBasligi";
            this.lblNotBasligi.Size = new System.Drawing.Size(70, 25);
            this.lblNotBasligi.TabIndex = 1;
            this.lblNotBasligi.Text = "Başlık";
            // 
            // lblIcerik
            // 
            this.lblIcerik.AutoSize = true;
            this.lblIcerik.Location = new System.Drawing.Point(400, 110);
            this.lblIcerik.Name = "lblIcerik";
            this.lblIcerik.Size = new System.Drawing.Size(63, 25);
            this.lblIcerik.TabIndex = 2;
            this.lblIcerik.Text = "İçerik";
            // 
            // lblTarihler
            // 
            this.lblTarihler.AutoSize = true;
            this.lblTarihler.Location = new System.Drawing.Point(400, 640);
            this.lblTarihler.Name = "lblTarihler";
            this.lblTarihler.Size = new System.Drawing.Size(266, 25);
            this.lblTarihler.TabIndex = 3;
            this.lblTarihler.Text = "Oluşturma —  Düzenleme —";
            // 
            // lstNotlar
            // 
            this.lstNotlar.FormattingEnabled = true;
            this.lstNotlar.ItemHeight = 25;
            this.lstNotlar.Location = new System.Drawing.Point(20, 55);
            this.lstNotlar.Name = "lstNotlar";
            this.lstNotlar.Size = new System.Drawing.Size(350, 629);
            this.lstNotlar.TabIndex = 4;
            // 
            // txtBaslik
            // 
            this.txtBaslik.Location = new System.Drawing.Point(400, 55);
            this.txtBaslik.Name = "txtBaslik";
            this.txtBaslik.Size = new System.Drawing.Size(940, 31);
            this.txtBaslik.TabIndex = 5;
            // 
            // txtIcerik
            // 
            this.txtIcerik.Location = new System.Drawing.Point(400, 145);
            this.txtIcerik.Multiline = true;
            this.txtIcerik.Name = "txtIcerik";
            this.txtIcerik.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtIcerik.Size = new System.Drawing.Size(940, 480);
            this.txtIcerik.TabIndex = 6;
            // 
            // btnYeni
            // 
            this.btnYeni.BackColor = System.Drawing.Color.SteelBlue;
            this.btnYeni.ForeColor = System.Drawing.Color.White;
            this.btnYeni.Location = new System.Drawing.Point(20, 715);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(240, 50);
            this.btnYeni.TabIndex = 8;
            this.btnYeni.Text = "Yeni Not";
            this.btnYeni.UseVisualStyleBackColor = false;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.SteelBlue;
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(295, 715);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(240, 50);
            this.btnKaydet.TabIndex = 9;
            this.btnKaydet.Text = "Notu Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(570, 715);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(240, 50);
            this.btnSil.TabIndex = 10;
            this.btnSil.Text = "Notu Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            // 
            // btnYukle
            // 
            this.btnYukle.BackColor = System.Drawing.Color.SteelBlue;
            this.btnYukle.ForeColor = System.Drawing.Color.White;
            this.btnYukle.Location = new System.Drawing.Point(845, 715);
            this.btnYukle.Name = "btnYukle";
            this.btnYukle.Size = new System.Drawing.Size(240, 50);
            this.btnYukle.TabIndex = 11;
            this.btnYukle.Text = "Dosyadan Yükle";
            this.btnYukle.UseVisualStyleBackColor = false;
            // 
            // btnTxtAktar
            // 
            this.btnTxtAktar.BackColor = System.Drawing.Color.SteelBlue;
            this.btnTxtAktar.ForeColor = System.Drawing.Color.White;
            this.btnTxtAktar.Location = new System.Drawing.Point(1120, 715);
            this.btnTxtAktar.Name = "btnTxtAktar";
            this.btnTxtAktar.Size = new System.Drawing.Size(240, 50);
            this.btnTxtAktar.TabIndex = 12;
            this.btnTxtAktar.Text = "TXT Olarak Kaydet";
            this.btnTxtAktar.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(1379, 798);
            this.Controls.Add(this.btnTxtAktar);
            this.Controls.Add(this.btnYukle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnYeni);
            this.Controls.Add(this.txtIcerik);
            this.Controls.Add(this.txtBaslik);
            this.Controls.Add(this.lstNotlar);
            this.Controls.Add(this.lblTarihler);
            this.Controls.Add(this.lblIcerik);
            this.Controls.Add(this.lblNotBasligi);
            this.Controls.Add(this.lblNotlar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Melike’nin Not Defteri";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNotlar;
        private System.Windows.Forms.Label lblNotBasligi;
        private System.Windows.Forms.Label lblIcerik;
        private System.Windows.Forms.Label lblTarihler;
        private System.Windows.Forms.ListBox lstNotlar;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.TextBox txtIcerik;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnYukle;
        private System.Windows.Forms.Button btnTxtAktar;
    }
}

