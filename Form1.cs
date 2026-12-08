using CmlLib.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PenKeyLauncher
{
    public partial class Form1 : Form
    {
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

            try
            {
                var yol = new MinecraftPath(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".penkey"));
                var surumler = await new MinecraftLauncher(yol).GetAllVersionsAsync();

                foreach (var surum in surumler)
                {
                    if (surum.Type == "release")
                    {
                        surum_secici.Items.Add(surum.Name);
                    }
                }

                surum_secici.SelectedIndex = 0;
            }
            catch (Exception)
            {
                MessageBox.Show("İnternet yok. Lütfen uygulamayı tekrar açın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Exit();
            }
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

        private void oyun_giris_button_Click(object sender, EventArgs e)
        {

        }

        private void oyun_yuklenme_ValueChanged(object sender, EventArgs e)
        {

        }

        private void oyun_yuklenme_ValueChanged_1(object sender, EventArgs e)
        {

        }
    }
}
