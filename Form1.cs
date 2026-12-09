using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.Installers;
using CmlLib.Core.ProcessBuilder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PenKeyLauncher
{
    public partial class Form1 : Form
    {
        private readonly MinecraftPath oyunYolu = new MinecraftPath(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".penkey"));

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizeBox = false;

            this.MinimumSize = this.Size;
            this.MaximumSize = this.Size;

            var ayarlar = Properties.Settings.Default;
            ram_secici.SelectedItem = ayarlar.Ram + " GB";
            kullanici_kutusu.Text = ayarlar.KullaniciAdi;

            try
            {
                var surumler = await new MinecraftLauncher(oyunYolu).GetAllVersionsAsync();

                foreach (var surum in surumler)
                {
                    if (surum.Type == "release")
                    {
                        surum_secici.Items.Add(surum.Name);
                        varsayilan_secici.Items.Add(surum.Name);
                    }
                }

                var sira = surum_secici.Items.IndexOf(ayarlar.VarsayilanSurum);
                surum_secici.SelectedIndex = sira < 0 ? 0 : sira;
                varsayilan_secici.SelectedIndex = surum_secici.SelectedIndex;
            }
            catch (Exception)
            {
                MessageBox.Show("İnternet yok. Lütfen uygulamayı tekrar açın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Exit();
            }
        }

        private void SayfaSec(bool ayarlarAcik)
        {
            ayarlar_panel.Visible = ayarlarAcik;
            anasayfa_button.FillColor = ayarlarAcik ? Color.Transparent : Color.FromArgb(33, 150, 243);
            ayarlar_button.FillColor = ayarlarAcik ? Color.FromArgb(33, 150, 243) : Color.Transparent;
        }

        private void anasayfa_button_Click(object sender, EventArgs e)
        {
            giris_kayit_panel.Visible = false;
            SayfaSec(false);
        }

        private void ayarlar_button_Click(object sender, EventArgs e)
        {
            giris_kayit_panel.Visible = false;
            SayfaSec(true);
        }

        private void kaydet_button_Click(object sender, EventArgs e)
        {
            var kullaniciAdi = kullanici_kutusu.Text.Trim();
            if (kullaniciAdi.Length == 0)
            {
                kullaniciAdi = "PenKey";
            }

            if (!Regex.IsMatch(kullaniciAdi, "^[A-Za-z0-9_]{3,16}$"))
            {
                MessageBox.Show("Kullanıcı adı 3-16 karakter olmalı ve sadece harf, rakam ve alt çizgi içermeli.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            kullanici_kutusu.Text = kullaniciAdi;

            var ayarlar = Properties.Settings.Default;
            ayarlar.Ram = int.Parse(ram_secici.Text.Replace(" GB", ""));
            ayarlar.KullaniciAdi = kullaniciAdi;
            ayarlar.VarsayilanSurum = varsayilan_secici.Text;
            ayarlar.Save();

            MessageBox.Show("Ayarlar kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

        private void uyg_kapatbutton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {

        }

        private void uyg_kucultbutton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void KontrolleriKilitle(bool kilitli)
        {
            oyun_giris_button.Enabled = !kilitli;
            surum_secici.Enabled = !kilitli;
            anasayfa_button.Enabled = !kilitli;
            ayarlar_button.Enabled = !kilitli;
        }

        private async void oyun_giris_button_Click(object sender, EventArgs e)
        {
            var ayarlar = Properties.Settings.Default;
            KontrolleriKilitle(true);

            try
            {
                var ilerleme = new Progress<InstallerProgressChangedEventArgs>(durum =>
                {
                    if (durum.TotalTasks > 0)
                    {
                        oyun_yuklenme.Value = durum.ProgressedTasks * 100 / durum.TotalTasks;
                    }
                });

                var secenekler = new MLaunchOption
                {
                    MaximumRamMb = ayarlar.Ram * 1024,
                    Session = MSession.CreateOfflineSession(ayarlar.KullaniciAdi)
                };

                var oyun = await new MinecraftLauncher(oyunYolu).InstallAndBuildProcessAsync(surum_secici.Text, secenekler, ilerleme, null);
                oyun.Start();
                Application.Exit();
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                oyun_yuklenme.Value = 0;
                KontrolleriKilitle(false); 
            }
        }

        private void oyun_yuklenme_ValueChanged(object sender, EventArgs e)
        {

        }

        private void oyun_yuklenme_ValueChanged_1(object sender, EventArgs e)
        {

        }

        private void ram_secici_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void varsayilan_secici_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void hesap_button_Click(object sender, EventArgs e)
        {
            giris_kayit_panel.Visible = true;
            anasayfa_button.FillColor = Color.Transparent;
            ayarlar_button.FillColor = Color.Transparent;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Kullanici_sifre_Click(object sender, EventArgs e)
        {

        }
    }
}
