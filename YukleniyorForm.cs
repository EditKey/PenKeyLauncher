using System;
using System.Windows.Forms;

namespace PenKeyLauncher
{
    public partial class YukleniyorForm : Form
    {
        public YukleniyorForm()
        {
            InitializeComponent();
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
