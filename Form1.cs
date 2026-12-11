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
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PenKeyLauncher
{
    public partial class Form1 : Form
    {
        // supabase için kullandığımız alan
        private const string supabaseAdresi = "https://vcjkftdivrirtoppbcry.supabase.co";
        private const string supabaseAnahtari = "sb_publishable_532fZCVpsW62TOnfHsTAqg_U32AFW_C";
        private readonly HttpClient baglanti = new HttpClient();
        private string erisimAnahtari;
        private bool kayitEkrani;
        private readonly MinecraftPath oyunYolu = new MinecraftPath(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".penkey"));

        public Form1()
        {
            InitializeComponent();
            SayfaSec(false);
            baglanti.DefaultRequestHeaders.Add("apikey", supabaseAnahtari);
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
                MessageBox.Show("İnternet yok. Lütfen internete bağlanın ve uygulamayı tekrar açın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Exit();
            }
        }

        private void SayfaSec(bool ayarlarAcik)
        {
            if(string.IsNullOrEmpty(erisimAnahtari))
            {
                giris_kayit_panel.Visible = true;
                ana_panel.Visible = false;
                ayarlar_panel.Visible = false;
                anasayfa_button.FillColor = Color.Transparent;
                ayarlar_button.FillColor = Color.Transparent;
                return;
            }

            giris_kayit_panel.Visible = false;
            ana_panel.Visible = !ayarlarAcik;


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
            if(string.IsNullOrEmpty(erisimAnahtari))
            {
                SayfaSec(false);
                return;
            }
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

        private async void Giris_yapma_button_Click(object sender, EventArgs e)
        {
            if (kayitEkrani)
            {
                KayitEkraniniGoster(false);
                return;
            }
            if (erisimAnahtari == null)
            {
                await HesapIslemi(false);
                return;
            }

            try
            {
                var istek = new HttpRequestMessage(HttpMethod.Post, supabaseAdresi + "/auth/v1/logout");
                istek.Headers.Add("Authorization", "Bearer " + erisimAnahtari);
                var cevap = await baglanti.SendAsync(istek);
                if (!cevap.IsSuccessStatusCode)
                {
                    MessageBox.Show("Çıkış yapılamadı.");
                    return;
                }
                erisimAnahtari = null;
                Kullanici_textbox.Clear();
                HesapEkraniniGuncelle(false);
            }
            catch
            {
                MessageBox.Show("İnternet bağlantınızı kontrol edin.");
            }
        }

        private async void Kayit_olma_button_Click(object sender, EventArgs e)
        {
            if (!kayitEkrani)
            {
                KayitEkraniniGoster(true);
                return;
            }
            await HesapIslemi(true);
        }

      private void KayitEkraniniGoster(bool goster)
        {
            kayitEkrani = goster;
            oyun_adi_etiket.Visible = goster;
            oyun_adi_textbox.Visible = goster;
            Giris_yapma_button.Text = goster ? "Girişe Dön" : "Giriş Yap";
        }

        private async Task HesapIslemi(bool kayit)
        {
            string eposta = Kullanici_textbox.Text.Trim();
            string sifre = Sifre_textbox.Text;
            string oyunAdi = oyun_adi_textbox.Text.Trim();
            if (kayit && !Regex.IsMatch(oyunAdi, "^[A-Za-z0-9_]{3,16}$"))
            {
                MessageBox.Show("Oyun adı 3-16 karakter olmalı; harf, rakam veya alt çizgi kullanın.");
                return;
            }
            string adres = supabaseAdresi + (kayit ? "/auth/v1/signup" : "/auth/v1/token?grant_type=password");

            try
            {
                string json = JsonConvert.SerializeObject(new { email = eposta, password = sifre, data = new { oyun_adi = oyunAdi } });
                var veri = new StringContent(json, Encoding.UTF8, "application/json");
                var cevap = await baglanti.PostAsync(adres, veri);
                string cevapMetni = await cevap.Content.ReadAsStringAsync();

                if (!cevap.IsSuccessStatusCode)
                {
                    var hata = JObject.Parse(cevapMetni);
                    string kod = (string)hata["error_code"] ?? (string)hata["code"];
                    if (kod == "email_address_not_authorized")
                        MessageBox.Show("Supabase yalnızca proje ekibindeki adreslere doğrulama e-postası gönderebiliyor. Diğer adresler için özel SMTP kurulmalı.");
                    else if (kod == "email_not_confirmed")
                        MessageBox.Show("Giriş yapmadan önce e-posta adresinizi doğrulayın.");
                    else if (kod == "invalid_credentials")
                        MessageBox.Show("Hesap bulunamadı veya şifre yanlış. Önce kayıt olduğunuzdan emin olun.");
                    else
                        MessageBox.Show((string)hata["msg"] ?? (string)hata["message"] ?? (string)hata["error_description"] ?? "İşlem başarısız.");
                    return;
                }

                var sonuc = JObject.Parse(cevapMetni);
                erisimAnahtari = (string)sonuc["access_token"];
                if (string.IsNullOrEmpty(erisimAnahtari))
                {
                    erisimAnahtari = null;
                    MessageBox.Show(kayit ? "Kayıt yapıldı, ancak oturum açılamadı. Supabase ayarlarını kontrol edin." : "Giriş yapılamadı.");
                    return;
                }
                string kayitliOyunAdi = (string)sonuc["user"]?["user_metadata"]?["oyun_adi"];
                if (!string.IsNullOrEmpty(kayitliOyunAdi))
                {
                    Properties.Settings.Default.KullaniciAdi = kayitliOyunAdi;
                    Properties.Settings.Default.Save();
                    kullanici_kutusu.Text = kayitliOyunAdi;
                }
                Sifre_textbox.Clear();
                KayitEkraniniGoster(false);
                HesapEkraniniGuncelle(true, kayitliOyunAdi);
            }
            catch
            {
                MessageBox.Show("Bağlantı kurulamadı. İnternetinizi kontrol edin.");
            }
        }

        private void HesapEkraniniGuncelle(bool girisYapildi, string kullaniciAdi = null )
        {
            kullanici_adi_label.Text = girisYapildi ? "Hesabınız" : "E-posta";
            Kullanici_textbox.ReadOnly = girisYapildi;
            Kullanici_sifre.Visible = !girisYapildi;
            Sifre_textbox.Visible = !girisYapildi;
            Kayit_olma_button.Visible = !girisYapildi;
            Giris_yapma_button.Text = girisYapildi ? "Çıkış Yap" : "Giriş Yap";

            hosgeldin_label.Text = girisYapildi ? $"Hoş geldin, {kullaniciAdi}" : "Giriş yapın veya kayıt olun.";
            hosgeldin_label.Visible = girisYapildi;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Kullanici_sifre_Click(object sender, EventArgs e)
        {

        }

        private void oyun_adi_textbox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
