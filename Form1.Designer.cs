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
            this.yan_panel = new Guna.UI2.WinForms.Guna2Panel();
            this.ayarlar_button = new Guna.UI2.WinForms.Guna2Button();
            this.anasayfa_button = new Guna.UI2.WinForms.Guna2Button();
            this.ana_panel = new Guna.UI2.WinForms.Guna2Panel();
            this.pankey_logo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.oyun_yuklenme = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            this.oyun_giris_button = new Guna.UI2.WinForms.Guna2ImageButton();
            this.uyg_kapatbutton = new Guna.UI2.WinForms.Guna2CircleButton();
            this.uyg_kucultbutton = new Guna.UI2.WinForms.Guna2CircleButton();
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.guna2DragControl2 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.guna2DragControl3 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.surum_secici = new Guna.UI2.WinForms.Guna2ComboBox();
            this.yan_panel.SuspendLayout();
            this.ana_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pankey_logo)).BeginInit();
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
            // yan_panel
            // 
            this.yan_panel.BackColor = System.Drawing.Color.Transparent;
            this.yan_panel.BorderRadius = 35;
            this.yan_panel.Controls.Add(this.ayarlar_button);
            this.yan_panel.Controls.Add(this.anasayfa_button);
            this.yan_panel.CustomizableEdges.BottomLeft = false;
            this.yan_panel.CustomizableEdges.TopLeft = false;
            this.yan_panel.Dock = System.Windows.Forms.DockStyle.Left;
            this.yan_panel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(42)))), ((int)(((byte)(112)))));
            this.yan_panel.Location = new System.Drawing.Point(0, 0);
            this.yan_panel.Name = "yan_panel";
            this.yan_panel.Size = new System.Drawing.Size(314, 962);
            this.yan_panel.TabIndex = 6;
            this.yan_panel.UseTransparentBackground = true;
            // 
            // ayarlar_button
            // 
            this.ayarlar_button.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ayarlar_button.BorderRadius = 15;
            this.ayarlar_button.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ayarlar_button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ayarlar_button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ayarlar_button.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ayarlar_button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ayarlar_button.FillColor = System.Drawing.Color.Transparent;
            this.ayarlar_button.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ayarlar_button.ForeColor = System.Drawing.Color.White;
            this.ayarlar_button.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(53)))), ((int)(((byte)(140)))));
            this.ayarlar_button.HoverState.ForeColor = System.Drawing.Color.White;
            this.ayarlar_button.Location = new System.Drawing.Point(20, 220);
            this.ayarlar_button.Name = "ayarlar_button";
            this.ayarlar_button.Size = new System.Drawing.Size(274, 65);
            this.ayarlar_button.TabIndex = 3;
            this.ayarlar_button.Text = "Ayarlar";
            this.ayarlar_button.UseTransparentBackground = true;
            // 
            // anasayfa_button
            // 
            this.anasayfa_button.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.anasayfa_button.BorderRadius = 15;
            this.anasayfa_button.Cursor = System.Windows.Forms.Cursors.Hand;
            this.anasayfa_button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.anasayfa_button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.anasayfa_button.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.anasayfa_button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.anasayfa_button.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(139)))), ((int)(((byte)(255)))));
            this.anasayfa_button.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.anasayfa_button.ForeColor = System.Drawing.Color.White;
            this.anasayfa_button.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(119)))), ((int)(((byte)(230)))));
            this.anasayfa_button.HoverState.ForeColor = System.Drawing.Color.White;
            this.anasayfa_button.Location = new System.Drawing.Point(20, 140);
            this.anasayfa_button.Name = "anasayfa_button";
            this.anasayfa_button.Size = new System.Drawing.Size(274, 65);
            this.anasayfa_button.TabIndex = 1;
            this.anasayfa_button.Text = "Ana Sayfa";
            this.anasayfa_button.UseTransparentBackground = true;
            // 
            // ana_panel
            // 
            this.ana_panel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ana_panel.BackColor = System.Drawing.Color.Transparent;
            this.ana_panel.Controls.Add(this.surum_secici);
            this.ana_panel.Controls.Add(this.pankey_logo);
            this.ana_panel.Controls.Add(this.oyun_yuklenme);
            this.ana_panel.Controls.Add(this.oyun_giris_button);
            this.ana_panel.Location = new System.Drawing.Point(314, 0);
            this.ana_panel.Name = "ana_panel";
            this.ana_panel.Size = new System.Drawing.Size(1372, 962);
            this.ana_panel.TabIndex = 7;
            // 
            // pankey_logo
            // 
            this.pankey_logo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pankey_logo.FillColor = System.Drawing.Color.Transparent;
            this.pankey_logo.Image = ((System.Drawing.Image)(resources.GetObject("pankey_logo.Image")));
            this.pankey_logo.ImageRotate = 0F;
            this.pankey_logo.Location = new System.Drawing.Point(496, 110);
            this.pankey_logo.Name = "pankey_logo";
            this.pankey_logo.Size = new System.Drawing.Size(380, 380);
            this.pankey_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pankey_logo.TabIndex = 9;
            this.pankey_logo.TabStop = false;
            this.pankey_logo.UseTransparentBackground = true;
            // 
            // oyun_yuklenme
            // 
            this.oyun_yuklenme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.oyun_yuklenme.BackColor = System.Drawing.Color.Transparent;
            this.oyun_yuklenme.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(210)))), ((int)(((byte)(222)))));
            this.oyun_yuklenme.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.oyun_yuklenme.ForeColor = System.Drawing.Color.White;
            this.oyun_yuklenme.Location = new System.Drawing.Point(1237, 818);
            this.oyun_yuklenme.Minimum = 0;
            this.oyun_yuklenme.Name = "oyun_yuklenme";
            this.oyun_yuklenme.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(139)))), ((int)(((byte)(255)))));
            this.oyun_yuklenme.ProgressColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(139)))), ((int)(((byte)(255)))));
            this.oyun_yuklenme.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.oyun_yuklenme.Size = new System.Drawing.Size(123, 123);
            this.oyun_yuklenme.TabIndex = 7;
            this.oyun_yuklenme.Text = "guna2CircleProgressBar1";
            this.oyun_yuklenme.ValueChanged += new System.EventHandler(this.oyun_yuklenme_ValueChanged_1);
            // 
            // oyun_giris_button
            // 
            this.oyun_giris_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.oyun_giris_button.BackColor = System.Drawing.Color.Transparent;
            this.oyun_giris_button.CheckedState.ImageSize = new System.Drawing.Size(492, 156);
            this.oyun_giris_button.Cursor = System.Windows.Forms.Cursors.Hand;
            this.oyun_giris_button.HoverState.ImageSize = new System.Drawing.Size(492, 156);
            this.oyun_giris_button.Image = ((System.Drawing.Image)(resources.GetObject("oyun_giris_button.Image")));
            this.oyun_giris_button.ImageOffset = new System.Drawing.Point(0, 0);
            this.oyun_giris_button.ImageRotate = 0F;
            this.oyun_giris_button.ImageSize = new System.Drawing.Size(492, 156);
            this.oyun_giris_button.Location = new System.Drawing.Point(762, 827);
            this.oyun_giris_button.Name = "oyun_giris_button";
            this.oyun_giris_button.PressedState.ImageSize = new System.Drawing.Size(492, 156);
            this.oyun_giris_button.Size = new System.Drawing.Size(469, 105);
            this.oyun_giris_button.TabIndex = 6;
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
            // guna2DragControl1
            // 
            this.guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl1.TargetControl = this.ana_panel;
            this.guna2DragControl1.TransparentWhileDrag = false;
            // 
            // guna2DragControl2
            // 
            this.guna2DragControl2.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl2.TargetControl = this.yan_panel;
            this.guna2DragControl2.TransparentWhileDrag = false;
            // 
            // guna2DragControl3
            // 
            this.guna2DragControl3.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl3.TargetControl = this.pankey_logo;
            this.guna2DragControl3.TransparentWhileDrag = false;
            // 
            // surum_secici
            // 
            this.surum_secici.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.surum_secici.BackColor = System.Drawing.Color.Transparent;
            this.surum_secici.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            this.surum_secici.BorderRadius = 20;
            this.surum_secici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.surum_secici.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.surum_secici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.surum_secici.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(53)))), ((int)(((byte)(140)))));
            this.surum_secici.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.surum_secici.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.surum_secici.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.surum_secici.ForeColor = System.Drawing.Color.White;
            this.surum_secici.ItemHeight = 39;
            this.surum_secici.Items.AddRange(new object[] {
            "Minecraft 26.4",
            "Minecraft 1.21.11",
            "Minecraft 1.20.6",
            "Minecraft 1.19.4",
            "Minecraft 1.18.2",
            "Minecraft 1.17.1",
            "Minecraft 1.16.4",
            "Minecraft 1.12.2",
            "Minecraft 1.8.9"});
            this.surum_secici.ItemsAppearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(53)))), ((int)(((byte)(140)))));
            this.surum_secici.ItemsAppearance.ForeColor = System.Drawing.Color.White;
            this.surum_secici.ItemsAppearance.SelectedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(139)))), ((int)(((byte)(255)))));
            this.surum_secici.ItemsAppearance.SelectedForeColor = System.Drawing.Color.White;
            this.surum_secici.Location = new System.Drawing.Point(762, 776);
            this.surum_secici.Name = "surum_secici";
            this.surum_secici.Size = new System.Drawing.Size(469, 45);
            this.surum_secici.TabIndex = 11;
            this.surum_secici.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(236)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(1686, 962);
            this.Controls.Add(this.uyg_kucultbutton);
            this.Controls.Add(this.uyg_kapatbutton);
            this.Controls.Add(this.yan_panel);
            this.Controls.Add(this.ana_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "PenKey Launcher";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.yan_panel.ResumeLayout(false);
            this.ana_panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pankey_logo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm arkaplanopaklikguna;
        private Guna.UI2.WinForms.Guna2Panel yan_panel;
        private Guna.UI2.WinForms.Guna2Panel ana_panel;
        private Guna.UI2.WinForms.Guna2CircleProgressBar oyun_yuklenme;
        private Guna.UI2.WinForms.Guna2ImageButton oyun_giris_button;
        private Guna.UI2.WinForms.Guna2CircleButton uyg_kucultbutton;
        private Guna.UI2.WinForms.Guna2CircleButton uyg_kapatbutton;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl2;
        private Guna.UI2.WinForms.Guna2PictureBox pankey_logo;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl3;
        private Guna.UI2.WinForms.Guna2Button anasayfa_button;
        private Guna.UI2.WinForms.Guna2Button ayarlar_button;
        private Guna.UI2.WinForms.Guna2ComboBox surum_secici;
    }
}

