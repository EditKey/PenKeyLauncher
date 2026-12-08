using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PenKeyLauncher
{
    public partial class YukleniyorForm : Form
    {
        public YukleniyorForm()
        {
            InitializeComponent();

            
            logo.Image = (Image)new ComponentResourceManager(typeof(Form1)).GetObject("pankey_logo.Image");
        }

        private void YukleniyorForm_Load(object sender, EventArgs e)
        {
            zamanlayici.Start();
        }

        private void zamanlayici_Tick(object sender, EventArgs e)
        {
            if (cubuk.Value < 100)
            {
                cubuk.Value += 1;
                return;
            }

            zamanlayici.Stop();
            Close();
        }
    }
}
