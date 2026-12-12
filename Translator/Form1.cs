using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

namespace Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi servis = new CeviriServisi();
        private readonly CancellationTokenSource kapanisIptali = new CancellationTokenSource();
        private readonly Dictionary<string, string> diller = new Dictionary<string, string>
        {
            { "Türkçe", "tr" }, { "İngilizce", "en" }, { "Almanca", "de" },
            { "Fransızca", "fr" }, { "İspanyolca", "es" }
        };
        private bool ceviriliyor;
        private bool kapaniyor;

        public Form1()
        {
            InitializeComponent();
            cmbKaynakDil.Items.Clear();
            cmbHedefDil.Items.Clear();
            foreach (string ad in new[] { "Türkçe", "İngilizce", "Almanca", "Fransızca", "İspanyolca" })
            {
                cmbKaynakDil.Items.Add(ad);
                cmbHedefDil.Items.Add(ad);
            }
            cmbKaynakDil.SelectedIndex = 0;
            cmbHedefDil.SelectedIndex = 1;
            txtSonuc.ReadOnly = true;
            btnCevir.Click += Cevir_Click;
            btnTemizle.Click += Temizle_Click;
            btnKopyala.Click += Kopyala_Click;
            txtKaynakMetin.TextChanged += GirdiDegisti;
            cmbKaynakDil.SelectedIndexChanged += GirdiDegisti;
            cmbHedefDil.SelectedIndexChanged += GirdiDegisti;
            lblDurum.Text = "Durum: Hazır";
            DugmeleriGuncelle();
        }

        private async void Cevir_Click(object sender, EventArgs e)
        {
            if (ceviriliyor) return;
            if (cmbKaynakDil.SelectedItem == null || cmbHedefDil.SelectedItem == null)
            {
                UyariGoster("Kaynak ve hedef dili seç.");
                return;
            }
            ceviriliyor = true;
            txtSonuc.Clear();
            lblDurum.Text = "Durum: Çeviri yapılıyor…";
            DugmeleriGuncelle();
            try
            {
                string sonuc = await servis.CevirAsync(txtKaynakMetin.Text,
                    diller[cmbKaynakDil.SelectedItem.ToString()],
                    diller[cmbHedefDil.SelectedItem.ToString()], kapanisIptali.Token);
                if (kapaniyor || IsDisposed) return;
                txtSonuc.Text = sonuc;
                lblDurum.Text = "Durum: Çeviri tamamlandı.";
            }
            catch (OperationCanceledException)
            {
                if (!kapaniyor && !IsDisposed) lblDurum.Text = "Durum: İşlem iptal edildi.";
            }
            catch (CeviriHatasi hata)
            {
                if (!kapaniyor && !IsDisposed) UyariGoster(hata.Message);
            }
            catch (Exception)
            {
                if (!kapaniyor && !IsDisposed)
                    UyariGoster("Çeviri tamamlanamadı. Daha sonra yeniden dene.");
            }
            finally
            {
                ceviriliyor = false;
                if (!kapaniyor && !IsDisposed) DugmeleriGuncelle();
            }
        }

        private void GirdiDegisti(object sender, EventArgs e)
        {
            if (ceviriliyor) return;
            txtSonuc.Clear();
            lblDurum.Text = "Durum: Hazır";
            DugmeleriGuncelle();
        }

        private void Temizle_Click(object sender, EventArgs e)
        {
            txtKaynakMetin.Clear();
            txtSonuc.Clear();
            lblDurum.Text = "Durum: Hazır";
            DugmeleriGuncelle();
            txtKaynakMetin.Focus();
        }

        private void Kopyala_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSonuc.Text)) return;
            try
            {
                Clipboard.SetText(txtSonuc.Text);
                lblDurum.Text = "Durum: Çeviri panoya kopyalandı.";
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                UyariGoster("Panoya erişilemedi. Biraz sonra tekrar dene.");
            }
        }

        private void DugmeleriGuncelle()
        {
            btnCevir.Enabled = !ceviriliyor;
            btnCevir.Text = ceviriliyor ? "Çevriliyor…" : "Çevir";
            btnTemizle.Enabled = !ceviriliyor;
            btnKopyala.Enabled = !ceviriliyor && !string.IsNullOrWhiteSpace(txtSonuc.Text);
            txtKaynakMetin.Enabled = !ceviriliyor;
            cmbKaynakDil.Enabled = !ceviriliyor;
            cmbHedefDil.Enabled = !ceviriliyor;
        }

        private void UyariGoster(string mesaj)
        {
            lblDurum.Text = "Durum: İşlem tamamlanamadı.";
            MessageBox.Show(this, mesaj, "Çeviri", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel)
            {
                kapaniyor = true;
                kapanisIptali.Cancel();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            kapanisIptali.Dispose();
            base.OnFormClosed(e);
        }
    }
}
