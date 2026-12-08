using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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

        private void Form1_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizeBox = false;

            this.MinimumSize = this.Size;
            this.MaximumSize = this.Size;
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
