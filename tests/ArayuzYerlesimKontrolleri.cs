using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Translator.Kontroller
{
    internal static class ArayuzYerlesimKontrolleri
    {
        private static int gecen;

        [STAThread]
        private static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                foreach (float yaziOlcegi in new[] { 1F, 1.5F, 2F })
                    YerlesimiDene(yaziOlcegi);
                Console.WriteLine("YERLESIM KONTROLLERI BASARILI: " + gecen);
            }
            catch (Exception hata)
            {
                Console.WriteLine("BASARISIZ: " + hata);
                Environment.ExitCode = 1;
            }
        }

        // Pencere ekranda acilmaz; yalnizca kontrol agaci ve olculer incelenir.
        // Buyuk yazi + sabit alan, tasarimcinin yuksek DPI davranisini zorlar.
        private static void YerlesimiDene(float yaziOlcegi)
        {
            using (var form = new Form1())
            {
                form.AutoScaleMode = AutoScaleMode.None;
                var kontroller = new List<Control>();
                Topla(form, kontroller);
                var fontlar = new Dictionary<Control, Font>();
                foreach (Control kontrol in kontroller)
                    fontlar[kontrol] = kontrol.Font;
                form.SuspendLayout();
                foreach (Control kontrol in kontroller)
                {
                    Font temel = fontlar[kontrol];
                    kontrol.Font = new Font(temel.FontFamily, temel.SizeInPoints * yaziOlcegi, temel.Style);
                }
                form.ClientSize = new Size(1000, 700);
                form.ResumeLayout(true);
                var kullanilmayan = form.Handle;
                for (int i = 0; i < 3; i++) Yerlesim(form);

                foreach (string ad in new[] { "lblBaslik", "lblAciklama", "lblKaynakMetin", "lblSonuc", "lblKaynakDil", "lblHedefDil", "lblDurum", "lblDilBilgisi" })
                {
                    Control kontrol = Bul(form, ad);
                    Dogrula(kontrol.Height >= kontrol.GetPreferredSize(new Size(kontrol.Width, 0)).Height, ad + " yazi yuksekligi / " + yaziOlcegi);
                }
                foreach (string ad in new[] { "kaynakKart", "sonucKart", "cmbKaynakDil", "cmbHedefDil", "txtKaynakMetin", "txtSonuc", "btnCevir", "btnTemizle", "btnKopyala" })
                {
                    Control kontrol = Bul(form, ad);
                    Dogrula(kontrol.Parent.ClientRectangle.Contains(kontrol.Bounds), ad + " alana sigiyor / " + yaziOlcegi);
                }
                Dogrula(Bul(form, "txtKaynakMetin").Height >= 64, "Kaynak metin alani / " + yaziOlcegi);
                Dogrula(Bul(form, "txtSonuc").Height >= 64, "Sonuc metin alani / " + yaziOlcegi);
                Dogrula(((ComboBox)Bul(form, "cmbKaynakDil")).Items.Count == 5
                    && ((ComboBox)Bul(form, "cmbHedefDil")).Items.Count == 5, "Bes dil yuklendi");
                Dogrula(((RichTextBox)Bul(form, "txtSonuc")).ReadOnly, "Sonuc salt okunur");

                Bul(form, "btnCevir").Text = "Çevriliyor…";
                for (int i = 0; i < 3; i++) Yerlesim(form);
                foreach (string ad in new[] { "btnCevir", "btnTemizle", "btnKopyala" })
                {
                    Control dugme = Bul(form, ad);
                    Dogrula(dugme.Parent.ClientRectangle.Contains(dugme.Bounds), ad + " islem sirasinda sigiyor / " + yaziOlcegi);
                    Dogrula(dugme.Height >= dugme.Font.Height + dugme.Padding.Vertical, ad + " dugme yazisi sigiyor");
                }
            }
        }

        private static void Topla(Control kontrol, List<Control> sonuc)
        {
            sonuc.Add(kontrol);
            foreach (Control alt in kontrol.Controls) Topla(alt, sonuc);
        }

        private static void Yerlesim(Control kontrol)
        {
            kontrol.PerformLayout();
            foreach (Control alt in kontrol.Controls) Yerlesim(alt);
        }

        private static Control Bul(Control form, string ad)
        {
            Control[] sonuc = form.Controls.Find(ad, true);
            if (sonuc.Length != 1) throw new Exception("Kontrol bulunamadi: " + ad);
            return sonuc[0];
        }

        private static void Dogrula(bool kosul, string ad)
        {
            if (!kosul) throw new Exception(ad);
            gecen++;
        }
    }
}
