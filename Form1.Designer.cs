namespace PenKeyLauncher
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.arkaplanopaklikguna = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.uyg_kapatbutton = new Guna.UI2.WinForms.Guna2CircleButton();
            this.uyg_kucultbutton = new Guna.UI2.WinForms.Guna2CircleButton();
            this.SuspendLayout();
            // 
            // arkaplanopaklikguna
            // 
            this.arkaplanopaklikguna.AnimateWindow = true;
            this.arkaplanopaklikguna.AnimationInterval = 300;
            this.arkaplanopaklikguna.AnimationType = Guna.UI2.WinForms.Guna2BorderlessForm.AnimateWindowType.AW_CENTER;
            this.arkaplanopaklikguna.ContainerControl = this;
            this.arkaplanopaklikguna.DockIndicatorTransparencyValue = 1D;
            this.arkaplanopaklikguna.DragStartTransparencyValue = 1D;
            this.arkaplanopaklikguna.ResizeForm = false;
            this.arkaplanopaklikguna.TransparentWhileDrag = true;
            // 
            // uyg_kapatbutton
            // 
            this.uyg_kapatbutton.Animated = true;
            this.uyg_kapatbutton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.uyg_kapatbutton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.uyg_kapatbutton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.uyg_kapatbutton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.uyg_kapatbutton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(95)))), ((int)(((byte)(87)))));
            this.uyg_kapatbutton.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.uyg_kapatbutton.ForeColor = System.Drawing.Color.White;
            this.uyg_kapatbutton.Location = new System.Drawing.Point(1635, 18);
            this.uyg_kapatbutton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uyg_kapatbutton.Name = "uyg_kapatbutton";
            this.uyg_kapatbutton.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.uyg_kapatbutton.Size = new System.Drawing.Size(27, 28);
            this.uyg_kapatbutton.TabIndex = 1;
            this.uyg_kapatbutton.Text = "x";
            this.uyg_kapatbutton.Click += new System.EventHandler(this.uyg_kapatbutton_Click);
            // 
            // uyg_kucultbutton
            // 
            this.uyg_kucultbutton.Animated = true;
            this.uyg_kucultbutton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.uyg_kucultbutton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.uyg_kucultbutton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.uyg_kucultbutton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.uyg_kucultbutton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(188)))), ((int)(((byte)(46)))));
            this.uyg_kucultbutton.Font = new System.Drawing.Font("Segoe UI", 50F);
            this.uyg_kucultbutton.ForeColor = System.Drawing.Color.White;
            this.uyg_kucultbutton.Location = new System.Drawing.Point(1598, 18);
            this.uyg_kucultbutton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uyg_kucultbutton.Name = "uyg_kucultbutton";
            this.uyg_kucultbutton.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.uyg_kucultbutton.Size = new System.Drawing.Size(27, 28);
            this.uyg_kucultbutton.TabIndex = 3;
            this.uyg_kucultbutton.Text = "-";
            this.uyg_kucultbutton.Click += new System.EventHandler(this.uyg_kucultbutton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1686, 962);
            this.Controls.Add(this.uyg_kucultbutton);
            this.Controls.Add(this.uyg_kapatbutton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "PenKey Launcher";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm arkaplanopaklikguna;
        private Guna.UI2.WinForms.Guna2CircleButton uyg_kapatbutton;
        private Guna.UI2.WinForms.Guna2CircleButton uyg_kucultbutton;
    }
}

