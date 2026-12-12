namespace Translator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblKaynakDil = new System.Windows.Forms.Label();
            this.lblHedefDil = new System.Windows.Forms.Label();
            this.cmbKaynakDil = new System.Windows.Forms.ComboBox();
            this.cmbHedefDil = new System.Windows.Forms.ComboBox();
            this.lblKaynakMetin = new System.Windows.Forms.Label();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.txtKaynakMetin = new System.Windows.Forms.TextBox();
            this.txtSonuc = new System.Windows.Forms.TextBox();
            this.kaynakDugmeleri = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCevir = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.sonucDugmeleri = new System.Windows.Forms.FlowLayoutPanel();
            this.btnKopyala = new System.Windows.Forms.Button();
            this.lblDurum = new System.Windows.Forms.Label();
            this.layout.SuspendLayout();
            this.kaynakDugmeleri.SuspendLayout();
            this.sonucDugmeleri.SuspendLayout();
            this.SuspendLayout();
            // layout
            this.layout.ColumnCount = 2;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layout.Controls.Add(this.lblBaslik, 0, 0);
            this.layout.Controls.Add(this.lblKaynakDil, 0, 1);
            this.layout.Controls.Add(this.lblHedefDil, 1, 1);
            this.layout.Controls.Add(this.cmbKaynakDil, 0, 2);
            this.layout.Controls.Add(this.cmbHedefDil, 1, 2);
            this.layout.Controls.Add(this.lblKaynakMetin, 0, 3);
            this.layout.Controls.Add(this.lblSonuc, 1, 3);
            this.layout.Controls.Add(this.txtKaynakMetin, 0, 4);
            this.layout.Controls.Add(this.txtSonuc, 1, 4);
            this.layout.Controls.Add(this.kaynakDugmeleri, 0, 5);
            this.layout.Controls.Add(this.sonucDugmeleri, 1, 5);
            this.layout.Controls.Add(this.lblDurum, 0, 6);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(24);
            this.layout.RowCount = 7;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.layout.SetColumnSpan(this.lblBaslik, 2);
            this.layout.SetColumnSpan(this.lblDurum, 2);
            this.layout.Size = new System.Drawing.Size(1000, 650);
            this.layout.TabIndex = 0;
            // lblBaslik
            this.lblBaslik.AutoEllipsis = true;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.Indigo;
            this.lblBaslik.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Melike’nin Kelime Atölyesi";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblKaynakDil
            this.lblKaynakDil.AutoSize = true;
            this.lblKaynakDil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKaynakDil.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblKaynakDil.Name = "lblKaynakDil";
            this.lblKaynakDil.Text = "Kaynak dil";
            this.lblKaynakDil.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblHedefDil
            this.lblHedefDil.AutoSize = true;
            this.lblHedefDil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHedefDil.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblHedefDil.Name = "lblHedefDil";
            this.lblHedefDil.Text = "Hedef dil";
            this.lblHedefDil.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cmbKaynakDil
            this.cmbKaynakDil.AccessibleName = "Kaynak dil";
            this.cmbKaynakDil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbKaynakDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKaynakDil.FormattingEnabled = true;
            this.cmbKaynakDil.Margin = new System.Windows.Forms.Padding(0, 0, 12, 8);
            this.cmbKaynakDil.Name = "cmbKaynakDil";
            this.cmbKaynakDil.TabIndex = 0;
            // cmbHedefDil
            this.cmbHedefDil.AccessibleName = "Hedef dil";
            this.cmbHedefDil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbHedefDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHedefDil.FormattingEnabled = true;
            this.cmbHedefDil.Margin = new System.Windows.Forms.Padding(12, 0, 0, 8);
            this.cmbHedefDil.Name = "cmbHedefDil";
            this.cmbHedefDil.TabIndex = 1;
            // lblKaynakMetin
            this.lblKaynakMetin.AutoSize = true;
            this.lblKaynakMetin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKaynakMetin.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblKaynakMetin.Name = "lblKaynakMetin";
            this.lblKaynakMetin.Text = "Çevrilecek metin";
            this.lblKaynakMetin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblSonuc
            this.lblSonuc.AutoSize = true;
            this.lblSonuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSonuc.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Text = "Çeviri sonucu";
            this.lblSonuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // txtKaynakMetin
            this.txtKaynakMetin.AcceptsReturn = true;
            this.txtKaynakMetin.AccessibleName = "Çevrilecek metin";
            this.txtKaynakMetin.BackColor = System.Drawing.Color.White;
            this.txtKaynakMetin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtKaynakMetin.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKaynakMetin.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.txtKaynakMetin.Multiline = true;
            this.txtKaynakMetin.Name = "txtKaynakMetin";
            this.txtKaynakMetin.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtKaynakMetin.TabIndex = 2;
            // txtSonuc
            this.txtSonuc.AccessibleName = "Çeviri sonucu";
            this.txtSonuc.BackColor = System.Drawing.Color.White;
            this.txtSonuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSonuc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSonuc.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.txtSonuc.Multiline = true;
            this.txtSonuc.Name = "txtSonuc";
            this.txtSonuc.ReadOnly = true;
            this.txtSonuc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSonuc.TabIndex = 3;
            // kaynakDugmeleri
            this.kaynakDugmeleri.Controls.Add(this.btnCevir);
            this.kaynakDugmeleri.Controls.Add(this.btnTemizle);
            this.kaynakDugmeleri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kaynakDugmeleri.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.kaynakDugmeleri.Name = "kaynakDugmeleri";
            this.kaynakDugmeleri.TabIndex = 4;
            this.kaynakDugmeleri.WrapContents = false;
            // btnCevir
            this.btnCevir.BackColor = System.Drawing.Color.MediumPurple;
            this.btnCevir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCevir.ForeColor = System.Drawing.Color.White;
            this.btnCevir.Margin = new System.Windows.Forms.Padding(0, 16, 12, 16);
            this.btnCevir.Name = "btnCevir";
            this.btnCevir.Size = new System.Drawing.Size(180, 44);
            this.btnCevir.TabIndex = 0;
            this.btnCevir.Text = "Çevir";
            this.btnCevir.UseVisualStyleBackColor = false;
            // btnTemizle
            this.btnTemizle.BackColor = System.Drawing.Color.MediumPurple;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Margin = new System.Windows.Forms.Padding(0, 16, 0, 16);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(180, 44);
            this.btnTemizle.TabIndex = 1;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            // sonucDugmeleri
            this.sonucDugmeleri.Controls.Add(this.btnKopyala);
            this.sonucDugmeleri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sonucDugmeleri.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.sonucDugmeleri.Name = "sonucDugmeleri";
            this.sonucDugmeleri.TabIndex = 5;
            // btnKopyala
            this.btnKopyala.BackColor = System.Drawing.Color.MediumPurple;
            this.btnKopyala.Enabled = false;
            this.btnKopyala.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKopyala.ForeColor = System.Drawing.Color.White;
            this.btnKopyala.Margin = new System.Windows.Forms.Padding(0, 16, 0, 16);
            this.btnKopyala.Name = "btnKopyala";
            this.btnKopyala.Size = new System.Drawing.Size(220, 44);
            this.btnKopyala.TabIndex = 0;
            this.btnKopyala.Text = "Sonucu Kopyala";
            this.btnKopyala.UseVisualStyleBackColor = false;
            // lblDurum
            this.lblDurum.AutoEllipsis = true;
            this.lblDurum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDurum.ForeColor = System.Drawing.Color.Indigo;
            this.lblDurum.Margin = new System.Windows.Forms.Padding(0);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Text = "Durum: Hazır";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Melike’nin Kelime Atölyesi";
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.kaynakDugmeleri.ResumeLayout(false);
            this.sonucDugmeleri.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKaynakDil;
        private System.Windows.Forms.Label lblHedefDil;
        private System.Windows.Forms.ComboBox cmbKaynakDil;
        private System.Windows.Forms.ComboBox cmbHedefDil;
        private System.Windows.Forms.Label lblKaynakMetin;
        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.TextBox txtKaynakMetin;
        private System.Windows.Forms.TextBox txtSonuc;
        private System.Windows.Forms.FlowLayoutPanel kaynakDugmeleri;
        private System.Windows.Forms.Button btnCevir;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.FlowLayoutPanel sonucDugmeleri;
        private System.Windows.Forms.Button btnKopyala;
        private System.Windows.Forms.Label lblDurum;
    }
}
