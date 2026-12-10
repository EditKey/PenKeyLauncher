namespace PenKeyLauncher
{
    partial class Form1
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

        #region Windows Form Designer üretilen kod

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.arkaplanopaklikguna = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.yan_panel = new Guna.UI2.WinForms.Guna2Panel();
            this.hesap_button = new Guna.UI2.WinForms.Guna2Button();
            this.ayarlar_button = new Guna.UI2.WinForms.Guna2Button();
            this.anasayfa_button = new Guna.UI2.WinForms.Guna2Button();
            this.uyg_kapatbutton = new Guna.UI2.WinForms.Guna2CircleButton();
            this.uyg_kucultbutton = new Guna.UI2.WinForms.Guna2CircleButton();
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.guna2DragControl2 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.guna2DragControl3 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.ayarlar_panel = new Guna.UI2.WinForms.Guna2Panel();
            this.ayarlar_baslik = new System.Windows.Forms.Label();
            this.ram_etiket = new System.Windows.Forms.Label();
            this.ram_secici = new Guna.UI2.WinForms.Guna2ComboBox();
            this.kullanici_etiket = new System.Windows.Forms.Label();
            this.kullanici_kutusu = new Guna.UI2.WinForms.Guna2TextBox();
            this.surum_etiket = new System.Windows.Forms.Label();
            this.varsayilan_secici = new Guna.UI2.WinForms.Guna2ComboBox();
            this.kaydet_button = new Guna.UI2.WinForms.Guna2Button();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.giris_kayit_panel = new Guna.UI2.WinForms.Guna2Panel();
            this.oyun_adi_etiket = new System.Windows.Forms.Label();
            this.oyun_adi_textbox = new Guna.UI2.WinForms.Guna2TextBox();
            this.Kayit_olma_button = new Guna.UI2.WinForms.Guna2Button();
            this.Giris_yapma_button = new Guna.UI2.WinForms.Guna2Button();
            this.Sifre_textbox = new Guna.UI2.WinForms.Guna2TextBox();
            this.Kullanici_sifre = new System.Windows.Forms.Label();
            this.Kullanici_textbox = new Guna.UI2.WinForms.Guna2TextBox();
            this.kullanici_adi_label = new System.Windows.Forms.Label();
            this.pankey_logo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.ana_panel = new Guna.UI2.WinForms.Guna2Panel();
            this.surum_secici = new Guna.UI2.WinForms.Guna2ComboBox();
            this.oyun_yuklenme = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            this.oyun_giris_button = new Guna.UI2.WinForms.Guna2ImageButton();
            this.hosgeldin_label = new System.Windows.Forms.Label();
            this.guna2DragControl4 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.yan_panel.SuspendLayout();
            this.ayarlar_panel.SuspendLayout();
            this.giris_kayit_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pankey_logo)).BeginInit();
            this.ana_panel.SuspendLayout();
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
            this.yan_panel.Controls.Add(this.hosgeldin_label);
            this.yan_panel.Controls.Add(this.hesap_button);
            this.yan_panel.Controls.Add(this.pankey_logo);
            this.yan_panel.Controls.Add(this.ayarlar_button);
            this.yan_panel.Controls.Add(this.anasayfa_button);
            this.yan_panel.CustomizableEdges.BottomLeft = false;
            this.yan_panel.CustomizableEdges.TopLeft = false;
            this.yan_panel.Dock = System.Windows.Forms.DockStyle.Left;
            this.yan_panel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.yan_panel.Location = new System.Drawing.Point(0, 0);
            this.yan_panel.Name = "yan_panel";
            this.yan_panel.Size = new System.Drawing.Size(209, 625);
            this.yan_panel.TabIndex = 6;
            this.yan_panel.UseTransparentBackground = true;
            // 
            // hesap_button
            // 
            this.hesap_button.BorderColor = System.Drawing.Color.Transparent;
            this.hesap_button.BorderRadius = 15;
            this.hesap_button.Cursor = System.Windows.Forms.Cursors.Hand;
            this.hesap_button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.hesap_button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.hesap_button.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.hesap_button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.hesap_button.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.hesap_button.ForeColor = System.Drawing.Color.White;
            this.hesap_button.Location = new System.Drawing.Point(15, 545);
            this.hesap_button.Name = "hesap_button";
            this.hesap_button.Size = new System.Drawing.Size(180, 45);
            this.hesap_button.TabIndex = 11;
            this.hesap_button.Text = "Hesap";
            this.hesap_button.Click += new System.EventHandler(this.hesap_button_Click);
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
            this.ayarlar_button.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel, ((byte)(162)));
            this.ayarlar_button.ForeColor = System.Drawing.Color.White;
            this.ayarlar_button.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.ayarlar_button.HoverState.ForeColor = System.Drawing.Color.White;
            this.ayarlar_button.Location = new System.Drawing.Point(13, 258);
            this.ayarlar_button.Name = "ayarlar_button";
            this.ayarlar_button.Size = new System.Drawing.Size(183, 42);
            this.ayarlar_button.TabIndex = 3;
            this.ayarlar_button.Text = "Ayarlar";
            this.ayarlar_button.UseTransparentBackground = true;
            this.ayarlar_button.Click += new System.EventHandler(this.ayarlar_button_Click);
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
            this.anasayfa_button.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.anasayfa_button.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.anasayfa_button.ForeColor = System.Drawing.Color.White;
            this.anasayfa_button.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.anasayfa_button.HoverState.ForeColor = System.Drawing.Color.White;
            this.anasayfa_button.Location = new System.Drawing.Point(13, 206);
            this.anasayfa_button.Name = "anasayfa_button";
            this.anasayfa_button.Size = new System.Drawing.Size(183, 42);
            this.anasayfa_button.TabIndex = 1;
            this.anasayfa_button.Text = "Ana Sayfa";
            this.anasayfa_button.UseTransparentBackground = true;
            this.anasayfa_button.Click += new System.EventHandler(this.anasayfa_button_Click);
            // 
            // uyg_kapatbutton
            // 
            this.uyg_kapatbutton.Animated = true;
            this.uyg_kapatbutton.BackColor = System.Drawing.Color.Transparent;
            this.uyg_kapatbutton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uyg_kapatbutton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.uyg_kapatbutton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.uyg_kapatbutton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.uyg_kapatbutton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.uyg_kapatbutton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(95)))), ((int)(((byte)(87)))));
            this.uyg_kapatbutton.Font = new System.Drawing.Font("Segoe UI", 67F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.uyg_kapatbutton.ForeColor = System.Drawing.Color.White;
            this.uyg_kapatbutton.Location = new System.Drawing.Point(1090, 16);
            this.uyg_kapatbutton.Name = "uyg_kapatbutton";
            this.uyg_kapatbutton.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.uyg_kapatbutton.Size = new System.Drawing.Size(18, 18);
            this.uyg_kapatbutton.TabIndex = 1;
            this.uyg_kapatbutton.Text = "x";
            this.uyg_kapatbutton.Click += new System.EventHandler(this.uyg_kapatbutton_Click);
            // 
            // uyg_kucultbutton
            // 
            this.uyg_kucultbutton.Animated = true;
            this.uyg_kucultbutton.BackColor = System.Drawing.Color.Transparent;
            this.uyg_kucultbutton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uyg_kucultbutton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.uyg_kucultbutton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.uyg_kucultbutton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.uyg_kucultbutton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.uyg_kucultbutton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(188)))), ((int)(((byte)(46)))));
            this.uyg_kucultbutton.Font = new System.Drawing.Font("Segoe UI", 67F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.uyg_kucultbutton.ForeColor = System.Drawing.Color.White;
            this.uyg_kucultbutton.Location = new System.Drawing.Point(1064, 16);
            this.uyg_kucultbutton.Name = "uyg_kucultbutton";
            this.uyg_kucultbutton.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.uyg_kucultbutton.Size = new System.Drawing.Size(18, 18);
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
            // ayarlar_panel
            // 
            this.ayarlar_panel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ayarlar_panel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.ayarlar_panel.Controls.Add(this.ayarlar_baslik);
            this.ayarlar_panel.Controls.Add(this.ram_etiket);
            this.ayarlar_panel.Controls.Add(this.ram_secici);
            this.ayarlar_panel.Controls.Add(this.kullanici_etiket);
            this.ayarlar_panel.Controls.Add(this.kullanici_kutusu);
            this.ayarlar_panel.Controls.Add(this.surum_etiket);
            this.ayarlar_panel.Controls.Add(this.varsayilan_secici);
            this.ayarlar_panel.Controls.Add(this.kaydet_button);
            this.ayarlar_panel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.ayarlar_panel.Location = new System.Drawing.Point(209, 0);
            this.ayarlar_panel.Name = "ayarlar_panel";
            this.ayarlar_panel.Size = new System.Drawing.Size(915, 625);
            this.ayarlar_panel.TabIndex = 2;
            this.ayarlar_panel.Visible = false;
            // 
            // ayarlar_baslik
            // 
            this.ayarlar_baslik.AutoSize = true;
            this.ayarlar_baslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.ayarlar_baslik.Font = new System.Drawing.Font("Segoe UI", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.ayarlar_baslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.ayarlar_baslik.Location = new System.Drawing.Point(60, 50);
            this.ayarlar_baslik.Name = "ayarlar_baslik";
            this.ayarlar_baslik.Size = new System.Drawing.Size(135, 46);
            this.ayarlar_baslik.TabIndex = 0;
            this.ayarlar_baslik.Text = "Ayarlar";
            // 
            // ram_etiket
            // 
            this.ram_etiket.AutoSize = true;
            this.ram_etiket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.ram_etiket.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.ram_etiket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.ram_etiket.Location = new System.Drawing.Point(60, 140);
            this.ram_etiket.Name = "ram_etiket";
            this.ram_etiket.Size = new System.Drawing.Size(54, 25);
            this.ram_etiket.TabIndex = 1;
            this.ram_etiket.Text = "RAM";
            // 
            // ram_secici
            // 
            this.ram_secici.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.ram_secici.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(202)))), ((int)(((byte)(249)))));
            this.ram_secici.BorderRadius = 20;
            this.ram_secici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ram_secici.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.ram_secici.DropDownHeight = 234;
            this.ram_secici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ram_secici.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.ram_secici.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.ram_secici.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.ram_secici.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.ram_secici.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ram_secici.IntegralHeight = false;
            this.ram_secici.ItemHeight = 39;
            this.ram_secici.Items.AddRange(new object[] {
            "2 GB",
            "4 GB",
            "6 GB",
            "8 GB",
            "12 GB",
            "16 GB"});
            this.ram_secici.ItemsAppearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.ram_secici.ItemsAppearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ram_secici.ItemsAppearance.SelectedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.ram_secici.ItemsAppearance.SelectedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ram_secici.Location = new System.Drawing.Point(60, 172);
            this.ram_secici.Name = "ram_secici";
            this.ram_secici.Size = new System.Drawing.Size(320, 45);
            this.ram_secici.TabIndex = 0;
            this.ram_secici.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ram_secici.SelectedIndexChanged += new System.EventHandler(this.ram_secici_SelectedIndexChanged);
            // 
            // kullanici_etiket
            // 
            this.kullanici_etiket.AutoSize = true;
            this.kullanici_etiket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.kullanici_etiket.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.kullanici_etiket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.kullanici_etiket.Location = new System.Drawing.Point(60, 240);
            this.kullanici_etiket.Name = "kullanici_etiket";
            this.kullanici_etiket.Size = new System.Drawing.Size(119, 25);
            this.kullanici_etiket.TabIndex = 2;
            this.kullanici_etiket.Text = "Kullanıcı Adı";
            // 
            // kullanici_kutusu
            // 
            this.kullanici_kutusu.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(202)))), ((int)(((byte)(249)))));
            this.kullanici_kutusu.BorderRadius = 20;
            this.kullanici_kutusu.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.kullanici_kutusu.DefaultText = "";
            this.kullanici_kutusu.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.kullanici_kutusu.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.kullanici_kutusu.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.kullanici_kutusu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.kullanici_kutusu.Location = new System.Drawing.Point(60, 272);
            this.kullanici_kutusu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.kullanici_kutusu.MaxLength = 16;
            this.kullanici_kutusu.Name = "kullanici_kutusu";
            this.kullanici_kutusu.PlaceholderText = "PenKey";
            this.kullanici_kutusu.SelectedText = "";
            this.kullanici_kutusu.Size = new System.Drawing.Size(320, 45);
            this.kullanici_kutusu.TabIndex = 1;
            this.kullanici_kutusu.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // surum_etiket
            // 
            this.surum_etiket.AutoSize = true;
            this.surum_etiket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.surum_etiket.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.surum_etiket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.surum_etiket.Location = new System.Drawing.Point(60, 340);
            this.surum_etiket.Name = "surum_etiket";
            this.surum_etiket.Size = new System.Drawing.Size(159, 25);
            this.surum_etiket.TabIndex = 3;
            this.surum_etiket.Text = "Varsayılan Sürüm";
            // 
            // varsayilan_secici
            // 
            this.varsayilan_secici.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.varsayilan_secici.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(202)))), ((int)(((byte)(249)))));
            this.varsayilan_secici.BorderRadius = 20;
            this.varsayilan_secici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.varsayilan_secici.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.varsayilan_secici.DropDownHeight = 234;
            this.varsayilan_secici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.varsayilan_secici.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.varsayilan_secici.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.varsayilan_secici.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.varsayilan_secici.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.varsayilan_secici.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.varsayilan_secici.IntegralHeight = false;
            this.varsayilan_secici.ItemHeight = 39;
            this.varsayilan_secici.ItemsAppearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.varsayilan_secici.ItemsAppearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.varsayilan_secici.ItemsAppearance.SelectedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.varsayilan_secici.ItemsAppearance.SelectedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.varsayilan_secici.Location = new System.Drawing.Point(60, 372);
            this.varsayilan_secici.Name = "varsayilan_secici";
            this.varsayilan_secici.Size = new System.Drawing.Size(320, 45);
            this.varsayilan_secici.TabIndex = 2;
            this.varsayilan_secici.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.varsayilan_secici.SelectedIndexChanged += new System.EventHandler(this.varsayilan_secici_SelectedIndexChanged);
            // 
            // kaydet_button
            // 
            this.kaydet_button.BorderRadius = 20;
            this.kaydet_button.Cursor = System.Windows.Forms.Cursors.Hand;
            this.kaydet_button.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.kaydet_button.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.kaydet_button.ForeColor = System.Drawing.Color.White;
            this.kaydet_button.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.kaydet_button.HoverState.ForeColor = System.Drawing.Color.White;
            this.kaydet_button.Location = new System.Drawing.Point(60, 460);
            this.kaydet_button.Name = "kaydet_button";
            this.kaydet_button.Size = new System.Drawing.Size(320, 45);
            this.kaydet_button.TabIndex = 3;
            this.kaydet_button.Text = "Kaydet";
            this.kaydet_button.Click += new System.EventHandler(this.kaydet_button_Click);
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // giris_kayit_panel
            // 
            this.giris_kayit_panel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.giris_kayit_panel.BackColor = System.Drawing.Color.Transparent;
            this.giris_kayit_panel.Controls.Add(this.oyun_adi_etiket);
            this.giris_kayit_panel.Controls.Add(this.oyun_adi_textbox);
            this.giris_kayit_panel.Controls.Add(this.Kayit_olma_button);
            this.giris_kayit_panel.Controls.Add(this.Giris_yapma_button);
            this.giris_kayit_panel.Controls.Add(this.Sifre_textbox);
            this.giris_kayit_panel.Controls.Add(this.Kullanici_sifre);
            this.giris_kayit_panel.Controls.Add(this.Kullanici_textbox);
            this.giris_kayit_panel.Controls.Add(this.kullanici_adi_label);
            this.giris_kayit_panel.Location = new System.Drawing.Point(209, 0);
            this.giris_kayit_panel.Name = "giris_kayit_panel";
            this.giris_kayit_panel.Size = new System.Drawing.Size(915, 625);
            this.giris_kayit_panel.TabIndex = 4;
            this.giris_kayit_panel.Visible = false;
            // 
            // oyun_adi_etiket
            // 
            this.oyun_adi_etiket.AutoSize = true;
            this.oyun_adi_etiket.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.oyun_adi_etiket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.oyun_adi_etiket.Location = new System.Drawing.Point(289, 98);
            this.oyun_adi_etiket.Name = "oyun_adi_etiket";
            this.oyun_adi_etiket.Size = new System.Drawing.Size(189, 25);
            this.oyun_adi_etiket.TabIndex = 0;
            this.oyun_adi_etiket.Text = "Oyun içi kullanıcı adı";
            this.oyun_adi_etiket.Visible = false;
            // 
            // oyun_adi_textbox
            // 
            this.oyun_adi_textbox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(202)))), ((int)(((byte)(249)))));
            this.oyun_adi_textbox.BorderRadius = 20;
            this.oyun_adi_textbox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.oyun_adi_textbox.DefaultText = "";
            this.oyun_adi_textbox.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.oyun_adi_textbox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.oyun_adi_textbox.Location = new System.Drawing.Point(289, 128);
            this.oyun_adi_textbox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.oyun_adi_textbox.MaxLength = 16;
            this.oyun_adi_textbox.Name = "oyun_adi_textbox";
            this.oyun_adi_textbox.PlaceholderText = "Oyun içi kullanıcı adınızı giriniz";
            this.oyun_adi_textbox.SelectedText = "";
            this.oyun_adi_textbox.Size = new System.Drawing.Size(320, 45);
            this.oyun_adi_textbox.TabIndex = 3;
            this.oyun_adi_textbox.Visible = false;
            this.oyun_adi_textbox.TextChanged += new System.EventHandler(this.oyun_adi_textbox_TextChanged);
            // 
            // Kayit_olma_button
            // 
            this.Kayit_olma_button.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(202)))), ((int)(((byte)(249)))));
            this.Kayit_olma_button.BorderRadius = 15;
            this.Kayit_olma_button.BorderThickness = 1;
            this.Kayit_olma_button.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Kayit_olma_button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Kayit_olma_button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Kayit_olma_button.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Kayit_olma_button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Kayit_olma_button.FillColor = System.Drawing.Color.White;
            this.Kayit_olma_button.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.Kayit_olma_button.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.Kayit_olma_button.Location = new System.Drawing.Point(289, 442);
            this.Kayit_olma_button.Name = "Kayit_olma_button";
            this.Kayit_olma_button.Size = new System.Drawing.Size(320, 45);
            this.Kayit_olma_button.TabIndex = 8;
            this.Kayit_olma_button.Text = "Kayıt Ol";
            this.Kayit_olma_button.Click += new System.EventHandler(this.Kayit_olma_button_Click);
            // 
            // Giris_yapma_button
            // 
            this.Giris_yapma_button.BorderColor = System.Drawing.Color.Transparent;
            this.Giris_yapma_button.BorderRadius = 15;
            this.Giris_yapma_button.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Giris_yapma_button.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Giris_yapma_button.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Giris_yapma_button.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Giris_yapma_button.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Giris_yapma_button.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.Giris_yapma_button.ForeColor = System.Drawing.Color.White;
            this.Giris_yapma_button.Location = new System.Drawing.Point(289, 385);
            this.Giris_yapma_button.Name = "Giris_yapma_button";
            this.Giris_yapma_button.Size = new System.Drawing.Size(320, 45);
            this.Giris_yapma_button.TabIndex = 7;
            this.Giris_yapma_button.Text = "Giriş Yap";
            this.Giris_yapma_button.Click += new System.EventHandler(this.Giris_yapma_button_Click);
            // 
            // Sifre_textbox
            // 
            this.Sifre_textbox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(202)))), ((int)(((byte)(249)))));
            this.Sifre_textbox.BorderRadius = 20;
            this.Sifre_textbox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Sifre_textbox.DefaultText = "";
            this.Sifre_textbox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Sifre_textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.Sifre_textbox.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Sifre_textbox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.Sifre_textbox.Location = new System.Drawing.Point(289, 312);
            this.Sifre_textbox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Sifre_textbox.MaxLength = 128;
            this.Sifre_textbox.Name = "Sifre_textbox";
            this.Sifre_textbox.PlaceholderText = "Şifrenizi Giriniz";
            this.Sifre_textbox.SelectedText = "";
            this.Sifre_textbox.Size = new System.Drawing.Size(320, 45);
            this.Sifre_textbox.TabIndex = 6;
            this.Sifre_textbox.UseSystemPasswordChar = true;
            // 
            // Kullanici_sifre
            // 
            this.Kullanici_sifre.AutoSize = true;
            this.Kullanici_sifre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.Kullanici_sifre.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Kullanici_sifre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.Kullanici_sifre.Location = new System.Drawing.Point(289, 282);
            this.Kullanici_sifre.Name = "Kullanici_sifre";
            this.Kullanici_sifre.Size = new System.Drawing.Size(51, 25);
            this.Kullanici_sifre.TabIndex = 5;
            this.Kullanici_sifre.Text = "Şifre";
            this.Kullanici_sifre.Click += new System.EventHandler(this.Kullanici_sifre_Click);
            // 
            // Kullanici_textbox
            // 
            this.Kullanici_textbox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(202)))), ((int)(((byte)(249)))));
            this.Kullanici_textbox.BorderRadius = 20;
            this.Kullanici_textbox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Kullanici_textbox.DefaultText = "";
            this.Kullanici_textbox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Kullanici_textbox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.Kullanici_textbox.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Kullanici_textbox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.Kullanici_textbox.Location = new System.Drawing.Point(289, 220);
            this.Kullanici_textbox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Kullanici_textbox.MaxLength = 254;
            this.Kullanici_textbox.Name = "Kullanici_textbox";
            this.Kullanici_textbox.PlaceholderText = "E-posta adresinizi giriniz";
            this.Kullanici_textbox.SelectedText = "";
            this.Kullanici_textbox.Size = new System.Drawing.Size(320, 45);
            this.Kullanici_textbox.TabIndex = 4;
            // 
            // kullanici_adi_label
            // 
            this.kullanici_adi_label.AutoSize = true;
            this.kullanici_adi_label.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.kullanici_adi_label.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.kullanici_adi_label.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.kullanici_adi_label.Location = new System.Drawing.Point(289, 190);
            this.kullanici_adi_label.Name = "kullanici_adi_label";
            this.kullanici_adi_label.Size = new System.Drawing.Size(76, 25);
            this.kullanici_adi_label.TabIndex = 3;
            this.kullanici_adi_label.Text = "E-posta";
            this.kullanici_adi_label.Click += new System.EventHandler(this.label2_Click);
            // 
            // pankey_logo
            // 
            this.pankey_logo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pankey_logo.FillColor = System.Drawing.Color.Transparent;
            this.pankey_logo.Image = ((System.Drawing.Image)(resources.GetObject("pankey_logo.Image")));
            this.pankey_logo.ImageRotate = 0F;
            this.pankey_logo.Location = new System.Drawing.Point(30, 28);
            this.pankey_logo.Name = "pankey_logo";
            this.pankey_logo.Size = new System.Drawing.Size(150, 150);
            this.pankey_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pankey_logo.TabIndex = 9;
            this.pankey_logo.TabStop = false;
            this.pankey_logo.UseTransparentBackground = true;
            // 
            // ana_panel
            // 
            this.ana_panel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ana_panel.BackColor = System.Drawing.Color.Transparent;
            this.ana_panel.Controls.Add(this.surum_secici);
            this.ana_panel.Controls.Add(this.oyun_yuklenme);
            this.ana_panel.Controls.Add(this.oyun_giris_button);
            this.ana_panel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ana_panel.Location = new System.Drawing.Point(209, 0);
            this.ana_panel.Name = "ana_panel";
            this.ana_panel.Size = new System.Drawing.Size(915, 625);
            this.ana_panel.TabIndex = 1;
            // 
            // surum_secici
            // 
            this.surum_secici.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.surum_secici.BackColor = System.Drawing.Color.Transparent;
            this.surum_secici.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(202)))), ((int)(((byte)(249)))));
            this.surum_secici.BorderRadius = 20;
            this.surum_secici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.surum_secici.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.surum_secici.DropDownHeight = 234;
            this.surum_secici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.surum_secici.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.surum_secici.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.surum_secici.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.surum_secici.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.surum_secici.ForeColor = System.Drawing.Color.White;
            this.surum_secici.IntegralHeight = false;
            this.surum_secici.ItemHeight = 39;
            this.surum_secici.ItemsAppearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(71)))), ((int)(((byte)(161)))));
            this.surum_secici.ItemsAppearance.ForeColor = System.Drawing.Color.White;
            this.surum_secici.ItemsAppearance.SelectedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.surum_secici.ItemsAppearance.SelectedForeColor = System.Drawing.Color.White;
            this.surum_secici.Location = new System.Drawing.Point(518, 472);
            this.surum_secici.Name = "surum_secici";
            this.surum_secici.Size = new System.Drawing.Size(292, 45);
            this.surum_secici.TabIndex = 0;
            this.surum_secici.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // oyun_yuklenme
            // 
            this.oyun_yuklenme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.oyun_yuklenme.BackColor = System.Drawing.Color.Transparent;
            this.oyun_yuklenme.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(202)))), ((int)(((byte)(249)))));
            this.oyun_yuklenme.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.oyun_yuklenme.ForeColor = System.Drawing.Color.White;
            this.oyun_yuklenme.Location = new System.Drawing.Point(826, 536);
            this.oyun_yuklenme.Minimum = 0;
            this.oyun_yuklenme.Name = "oyun_yuklenme";
            this.oyun_yuklenme.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.oyun_yuklenme.ProgressColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.oyun_yuklenme.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.oyun_yuklenme.Size = new System.Drawing.Size(61, 61);
            this.oyun_yuklenme.TabIndex = 7;
            this.oyun_yuklenme.Text = "guna2CircleProgressBar1";
            this.oyun_yuklenme.ValueChanged += new System.EventHandler(this.oyun_yuklenme_ValueChanged_1);
            // 
            // oyun_giris_button
            // 
            this.oyun_giris_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.oyun_giris_button.BackColor = System.Drawing.Color.Transparent;
            this.oyun_giris_button.CheckedState.ImageSize = new System.Drawing.Size(313, 99);
            this.oyun_giris_button.Cursor = System.Windows.Forms.Cursors.Hand;
            this.oyun_giris_button.HoverState.ImageSize = new System.Drawing.Size(313, 99);
            this.oyun_giris_button.Image = global::PenKeyLauncher.Properties.Resources.Mavi_Oyna_Butonu_Piktogramı;
            this.oyun_giris_button.ImageOffset = new System.Drawing.Point(0, 0);
            this.oyun_giris_button.ImageRotate = 0F;
            this.oyun_giris_button.ImageSize = new System.Drawing.Size(313, 99);
            this.oyun_giris_button.Location = new System.Drawing.Point(508, 517);
            this.oyun_giris_button.Name = "oyun_giris_button";
            this.oyun_giris_button.PressedState.ImageSize = new System.Drawing.Size(313, 99);
            this.oyun_giris_button.Size = new System.Drawing.Size(313, 99);
            this.oyun_giris_button.TabIndex = 6;
            this.oyun_giris_button.UseTransparentBackground = true;
            this.oyun_giris_button.Click += new System.EventHandler(this.oyun_giris_button_Click);
            // 
            // hosgeldin_label
            // 
            this.hosgeldin_label.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.hosgeldin_label.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.hosgeldin_label.ForeColor = System.Drawing.Color.White;
            this.hosgeldin_label.Location = new System.Drawing.Point(15, 486);
            this.hosgeldin_label.Name = "hosgeldin_label";
            this.hosgeldin_label.Size = new System.Drawing.Size(180, 45);
            this.hosgeldin_label.TabIndex = 12;
            this.hosgeldin_label.Text = "Hoş Geldin, Oyuncu";
            this.hosgeldin_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.hosgeldin_label.Visible = false;
            // 
            // guna2DragControl4
            // 
            this.guna2DragControl4.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl4.TargetControl = this.giris_kayit_panel;
            this.guna2DragControl4.TransparentWhileDrag = false;
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(1124, 625);
            this.Controls.Add(this.uyg_kucultbutton);
            this.Controls.Add(this.uyg_kapatbutton);
            this.Controls.Add(this.giris_kayit_panel);
            this.Controls.Add(this.yan_panel);
            this.Controls.Add(this.ayarlar_panel);
            this.Controls.Add(this.ana_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PenKey Launcher";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.yan_panel.ResumeLayout(false);
            this.ayarlar_panel.ResumeLayout(false);
            this.ayarlar_panel.PerformLayout();
            this.giris_kayit_panel.ResumeLayout(false);
            this.giris_kayit_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pankey_logo)).EndInit();
            this.ana_panel.ResumeLayout(false);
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
        private Guna.UI2.WinForms.Guna2Panel ayarlar_panel;
        private System.Windows.Forms.Label ayarlar_baslik;
        private System.Windows.Forms.Label ram_etiket;
        private Guna.UI2.WinForms.Guna2ComboBox ram_secici;
        private System.Windows.Forms.Label kullanici_etiket;
        private Guna.UI2.WinForms.Guna2TextBox kullanici_kutusu;
        private System.Windows.Forms.Label surum_etiket;
        private Guna.UI2.WinForms.Guna2ComboBox varsayilan_secici;
        private Guna.UI2.WinForms.Guna2Button kaydet_button;
        private Guna.UI2.WinForms.Guna2Button hesap_button;
        private Guna.UI2.WinForms.Guna2Panel giris_kayit_panel;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private System.Windows.Forms.Label oyun_adi_etiket;
        private Guna.UI2.WinForms.Guna2TextBox oyun_adi_textbox;
        private Guna.UI2.WinForms.Guna2TextBox Kullanici_textbox;
        private System.Windows.Forms.Label kullanici_adi_label;
        private Guna.UI2.WinForms.Guna2TextBox Sifre_textbox;
        private System.Windows.Forms.Label Kullanici_sifre;
        private Guna.UI2.WinForms.Guna2Button Giris_yapma_button;
        private Guna.UI2.WinForms.Guna2Button Kayit_olma_button;
        private System.Windows.Forms.Label hosgeldin_label;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl4;
    }
}