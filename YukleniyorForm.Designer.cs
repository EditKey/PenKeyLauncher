namespace PenKeyLauncher
{
    partial class YukleniyorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cubuk = new Guna.UI2.WinForms.Guna2ProgressBar();
            this.zamanlayici = new System.Windows.Forms.Timer(this.components);
            this.logo = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            // 
            // cubuk
            // 
            this.cubuk.BorderRadius = 7;
            this.cubuk.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.cubuk.Location = new System.Drawing.Point(412, 440);
            this.cubuk.Name = "cubuk";
            this.cubuk.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(139)))), ((int)(((byte)(255)))));
            this.cubuk.ProgressColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(139)))), ((int)(((byte)(255)))));
            this.cubuk.Size = new System.Drawing.Size(300, 14);
            this.cubuk.TabIndex = 1;
            this.cubuk.Text = "cubuk";
            this.cubuk.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            // 
            // zamanlayici
            // 
            this.zamanlayici.Interval = 30;
            this.zamanlayici.Tick += new System.EventHandler(this.zamanlayici_Tick);
            // 
            // logo
            // 
            this.logo.BackColor = System.Drawing.Color.Transparent;
            this.logo.ErrorImage = global::PenKeyLauncher.Properties.Resources.PenKeyLogo;
            this.logo.Image = global::PenKeyLauncher.Properties.Resources.PenKeyLogo;
            this.logo.ImageRotate = 0F;
            this.logo.Location = new System.Drawing.Point(436, 150);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(253, 247);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 0;
            this.logo.TabStop = false;
            // 
            // YukleniyorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(1124, 625);
            this.Controls.Add(this.logo);
            this.Controls.Add(this.cubuk);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "YukleniyorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PenKey Launcher";
            this.Load += new System.EventHandler(this.YukleniyorForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2PictureBox logo;
        private Guna.UI2.WinForms.Guna2ProgressBar cubuk;
        private System.Windows.Forms.Timer zamanlayici;
    }
}
