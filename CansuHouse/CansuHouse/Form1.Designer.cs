using System;
using System.Windows.Forms;

namespace CansuHouse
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSaat = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnGaraj = new System.Windows.Forms.Button();
            this.btnBahce = new System.Windows.Forms.Button();
            this.btnHobiOdasi = new System.Windows.Forms.Button();
            this.btnYatakOdasi = new System.Windows.Forms.Button();
            this.btnMutfak = new System.Windows.Forms.Button();
            this.btnSalon = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlMutfakEkrani = new System.Windows.Forms.Panel();
            this.btnMutfakIsik = new System.Windows.Forms.Button();
            this.lblMutfakSicaklik = new System.Windows.Forms.Label();
            this.btnGazVanasi = new System.Windows.Forms.Button();
            this.btnAlarmTest = new System.Windows.Forms.Button();
            this.pnlHobiOdasiEkrani = new System.Windows.Forms.Panel();
            this.lblHobiOdasiSicaklik = new System.Windows.Forms.Label();
            this.btnOyunModu = new System.Windows.Forms.Button();
            this.btnAntrenmanModu = new System.Windows.Forms.Button();
            this.pnlBahceEkrani = new System.Windows.Forms.Panel();
            this.btnBahceAydinlatma = new System.Windows.Forms.Button();
            this.chkYagmur = new System.Windows.Forms.CheckBox();
            this.btnSulama = new System.Windows.Forms.Button();
            this.pnlGarajEkrani = new System.Windows.Forms.Panel();
            this.btnSarj = new System.Windows.Forms.Button();
            this.lblSarjYuzdesi = new System.Windows.Forms.Label();
            this.prgSarj = new System.Windows.Forms.ProgressBar();
            this.btnHavalandirma = new System.Windows.Forms.Button();
            this.btnGarajKapi = new System.Windows.Forms.Button();
            this.pnlYatakOdasiEkrani = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblIsikSeviyesi = new System.Windows.Forms.Label();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.lblYatakOdasiSicaklik = new System.Windows.Forms.Label();
            this.btnUykuModu = new System.Windows.Forms.Button();
            this.pnlSalonEkrani = new System.Windows.Forms.Panel();
            this.btnAnaSalter = new System.Windows.Forms.Button();
            this.lblSalonSicaklik = new System.Windows.Forms.Label();
            this.btnSalonIsik = new System.Windows.Forms.Button();
            this.tmrSicaklik = new System.Windows.Forms.Timer(this.components);
            this.tmrSaat = new System.Windows.Forms.Timer(this.components);
            this.pbSalonIsik = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pbMutfakIsik = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlMutfakEkrani.SuspendLayout();
            this.pnlHobiOdasiEkrani.SuspendLayout();
            this.pnlBahceEkrani.SuspendLayout();
            this.pnlGarajEkrani.SuspendLayout();
            this.pnlYatakOdasiEkrani.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            this.pnlSalonEkrani.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSalonIsik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMutfakIsik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.CornflowerBlue;
            this.pnlHeader.Controls.Add(this.lblSaat);
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(984, 70);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            // 
            // lblSaat
            // 
            this.lblSaat.AutoSize = true;
            this.lblSaat.BackColor = System.Drawing.Color.Blue;
            this.lblSaat.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSaat.ForeColor = System.Drawing.Color.White;
            this.lblSaat.Location = new System.Drawing.Point(697, 21);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(200, 25);
            this.lblSaat.TabIndex = 1;
            this.lblSaat.Text = "Saat Yükleniyor...";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(253, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(386, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "CANSU-HOUSE AKILLI EV SİSTEMİ";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.GreenYellow;
            this.pnlSidebar.Controls.Add(this.btnGaraj);
            this.pnlSidebar.Controls.Add(this.btnBahce);
            this.pnlSidebar.Controls.Add(this.btnHobiOdasi);
            this.pnlSidebar.Controls.Add(this.btnYatakOdasi);
            this.pnlSidebar.Controls.Add(this.btnMutfak);
            this.pnlSidebar.Controls.Add(this.btnSalon);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 70);
            this.pnlSidebar.MaximumSize = new System.Drawing.Size(200, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(200, 491);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnGaraj
            // 
            this.btnGaraj.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnGaraj.FlatAppearance.BorderSize = 0;
            this.btnGaraj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGaraj.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGaraj.ForeColor = System.Drawing.Color.Black;
            this.btnGaraj.Location = new System.Drawing.Point(0, 115);
            this.btnGaraj.MaximumSize = new System.Drawing.Size(0, 50);
            this.btnGaraj.Name = "btnGaraj";
            this.btnGaraj.Size = new System.Drawing.Size(200, 23);
            this.btnGaraj.TabIndex = 5;
            this.btnGaraj.Text = "Garaj";
            this.btnGaraj.UseVisualStyleBackColor = true;
            this.btnGaraj.Click += new System.EventHandler(this.btnGaraj_Click);
            // 
            // btnBahce
            // 
            this.btnBahce.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBahce.FlatAppearance.BorderSize = 0;
            this.btnBahce.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBahce.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBahce.ForeColor = System.Drawing.Color.Black;
            this.btnBahce.Location = new System.Drawing.Point(0, 92);
            this.btnBahce.MaximumSize = new System.Drawing.Size(0, 50);
            this.btnBahce.Name = "btnBahce";
            this.btnBahce.Size = new System.Drawing.Size(200, 23);
            this.btnBahce.TabIndex = 4;
            this.btnBahce.Text = "Bahçe";
            this.btnBahce.UseVisualStyleBackColor = true;
            this.btnBahce.Click += new System.EventHandler(this.btnBahce_Click);
            // 
            // btnHobiOdasi
            // 
            this.btnHobiOdasi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHobiOdasi.FlatAppearance.BorderSize = 0;
            this.btnHobiOdasi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHobiOdasi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHobiOdasi.ForeColor = System.Drawing.Color.Black;
            this.btnHobiOdasi.Location = new System.Drawing.Point(0, 69);
            this.btnHobiOdasi.MaximumSize = new System.Drawing.Size(0, 50);
            this.btnHobiOdasi.Name = "btnHobiOdasi";
            this.btnHobiOdasi.Size = new System.Drawing.Size(200, 23);
            this.btnHobiOdasi.TabIndex = 3;
            this.btnHobiOdasi.Text = "Hobi Odası";
            this.btnHobiOdasi.UseVisualStyleBackColor = true;
            this.btnHobiOdasi.Click += new System.EventHandler(this.btnHobiOdasi_Click);
            // 
            // btnYatakOdasi
            // 
            this.btnYatakOdasi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnYatakOdasi.FlatAppearance.BorderSize = 0;
            this.btnYatakOdasi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYatakOdasi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYatakOdasi.ForeColor = System.Drawing.Color.Black;
            this.btnYatakOdasi.Location = new System.Drawing.Point(0, 46);
            this.btnYatakOdasi.MaximumSize = new System.Drawing.Size(0, 50);
            this.btnYatakOdasi.Name = "btnYatakOdasi";
            this.btnYatakOdasi.Size = new System.Drawing.Size(200, 23);
            this.btnYatakOdasi.TabIndex = 2;
            this.btnYatakOdasi.Text = "Yatak Odası";
            this.btnYatakOdasi.UseVisualStyleBackColor = true;
            this.btnYatakOdasi.Click += new System.EventHandler(this.btnYatakOdasi_Click);
            // 
            // btnMutfak
            // 
            this.btnMutfak.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMutfak.FlatAppearance.BorderSize = 0;
            this.btnMutfak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMutfak.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMutfak.ForeColor = System.Drawing.Color.Black;
            this.btnMutfak.Location = new System.Drawing.Point(0, 23);
            this.btnMutfak.MaximumSize = new System.Drawing.Size(0, 50);
            this.btnMutfak.Name = "btnMutfak";
            this.btnMutfak.Size = new System.Drawing.Size(200, 23);
            this.btnMutfak.TabIndex = 1;
            this.btnMutfak.Text = "Mutfak";
            this.btnMutfak.UseVisualStyleBackColor = true;
            this.btnMutfak.Click += new System.EventHandler(this.btnMutfak_Click);
            // 
            // btnSalon
            // 
            this.btnSalon.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSalon.FlatAppearance.BorderSize = 0;
            this.btnSalon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalon.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSalon.ForeColor = System.Drawing.Color.Black;
            this.btnSalon.Location = new System.Drawing.Point(0, 0);
            this.btnSalon.MaximumSize = new System.Drawing.Size(0, 50);
            this.btnSalon.Name = "btnSalon";
            this.btnSalon.Size = new System.Drawing.Size(200, 23);
            this.btnSalon.TabIndex = 0;
            this.btnSalon.Text = "Salon";
            this.btnSalon.UseVisualStyleBackColor = true;
            this.btnSalon.Click += new System.EventHandler(this.btnSalon_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Cornsilk;
            this.pnlMain.Controls.Add(this.pnlSalonEkrani);
            this.pnlMain.Controls.Add(this.pnlMutfakEkrani);
            this.pnlMain.Controls.Add(this.pnlYatakOdasiEkrani);
            this.pnlMain.Controls.Add(this.pnlHobiOdasiEkrani);
            this.pnlMain.Controls.Add(this.pnlBahceEkrani);
            this.pnlMain.Controls.Add(this.pnlGarajEkrani);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(200, 70);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(784, 491);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlMutfakEkrani
            // 
            this.pnlMutfakEkrani.BackColor = System.Drawing.Color.Cornsilk;
            this.pnlMutfakEkrani.Controls.Add(this.pbMutfakIsik);
            this.pnlMutfakEkrani.Controls.Add(this.btnMutfakIsik);
            this.pnlMutfakEkrani.Controls.Add(this.lblMutfakSicaklik);
            this.pnlMutfakEkrani.Controls.Add(this.btnGazVanasi);
            this.pnlMutfakEkrani.Controls.Add(this.btnAlarmTest);
            this.pnlMutfakEkrani.Controls.Add(this.pictureBox2);
            this.pnlMutfakEkrani.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMutfakEkrani.Location = new System.Drawing.Point(0, 0);
            this.pnlMutfakEkrani.Name = "pnlMutfakEkrani";
            this.pnlMutfakEkrani.Size = new System.Drawing.Size(784, 491);
            this.pnlMutfakEkrani.TabIndex = 1;
            // 
            // btnMutfakIsik
            // 
            this.btnMutfakIsik.BackColor = System.Drawing.Color.Silver;
            this.btnMutfakIsik.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMutfakIsik.ForeColor = System.Drawing.Color.Black;
            this.btnMutfakIsik.Location = new System.Drawing.Point(0, 213);
            this.btnMutfakIsik.Name = "btnMutfakIsik";
            this.btnMutfakIsik.Size = new System.Drawing.Size(98, 75);
            this.btnMutfakIsik.TabIndex = 4;
            this.btnMutfakIsik.Text = "Mutfak Işığı: KAPALI";
            this.btnMutfakIsik.UseVisualStyleBackColor = false;
            this.btnMutfakIsik.Click += new System.EventHandler(this.btnMutfakIsik_Click);
            // 
            // lblMutfakSicaklik
            // 
            this.lblMutfakSicaklik.AutoSize = true;
            this.lblMutfakSicaklik.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMutfakSicaklik.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblMutfakSicaklik.Location = new System.Drawing.Point(688, 0);
            this.lblMutfakSicaklik.Name = "lblMutfakSicaklik";
            this.lblMutfakSicaklik.Size = new System.Drawing.Size(96, 29);
            this.lblMutfakSicaklik.TabIndex = 3;
            this.lblMutfakSicaklik.Text = "22.0 °C";
            // 
            // btnGazVanasi
            // 
            this.btnGazVanasi.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnGazVanasi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGazVanasi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGazVanasi.ForeColor = System.Drawing.Color.White;
            this.btnGazVanasi.Location = new System.Drawing.Point(0, 280);
            this.btnGazVanasi.Name = "btnGazVanasi";
            this.btnGazVanasi.Size = new System.Drawing.Size(98, 71);
            this.btnGazVanasi.TabIndex = 1;
            this.btnGazVanasi.Text = "Doğalgaz Vanası: AÇIK";
            this.btnGazVanasi.UseVisualStyleBackColor = false;
            this.btnGazVanasi.Click += new System.EventHandler(this.btnGazVanasi_Click);
            // 
            // btnAlarmTest
            // 
            this.btnAlarmTest.BackColor = System.Drawing.Color.Red;
            this.btnAlarmTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlarmTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAlarmTest.ForeColor = System.Drawing.Color.White;
            this.btnAlarmTest.Location = new System.Drawing.Point(0, 347);
            this.btnAlarmTest.Name = "btnAlarmTest";
            this.btnAlarmTest.Size = new System.Drawing.Size(98, 65);
            this.btnAlarmTest.TabIndex = 2;
            this.btnAlarmTest.Text = "Gaz Kaçağı Testi";
            this.btnAlarmTest.UseVisualStyleBackColor = false;
            this.btnAlarmTest.Click += new System.EventHandler(this.btnAlarmTest_Click);
            // 
            // pnlHobiOdasiEkrani
            // 
            this.pnlHobiOdasiEkrani.Controls.Add(this.lblHobiOdasiSicaklik);
            this.pnlHobiOdasiEkrani.Controls.Add(this.btnOyunModu);
            this.pnlHobiOdasiEkrani.Controls.Add(this.btnAntrenmanModu);
            this.pnlHobiOdasiEkrani.Controls.Add(this.pictureBox4);
            this.pnlHobiOdasiEkrani.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHobiOdasiEkrani.Location = new System.Drawing.Point(0, 0);
            this.pnlHobiOdasiEkrani.Name = "pnlHobiOdasiEkrani";
            this.pnlHobiOdasiEkrani.Size = new System.Drawing.Size(784, 491);
            this.pnlHobiOdasiEkrani.TabIndex = 3;
            this.pnlHobiOdasiEkrani.Click += new System.EventHandler(this.pnlHobiOdasiEkrani_Click);
            // 
            // lblHobiOdasiSicaklik
            // 
            this.lblHobiOdasiSicaklik.AutoSize = true;
            this.lblHobiOdasiSicaklik.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHobiOdasiSicaklik.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblHobiOdasiSicaklik.Location = new System.Drawing.Point(688, 0);
            this.lblHobiOdasiSicaklik.Name = "lblHobiOdasiSicaklik";
            this.lblHobiOdasiSicaklik.Size = new System.Drawing.Size(96, 29);
            this.lblHobiOdasiSicaklik.TabIndex = 5;
            this.lblHobiOdasiSicaklik.Text = "22.0 °C";
            // 
            // btnOyunModu
            // 
            this.btnOyunModu.BackColor = System.Drawing.Color.Purple;
            this.btnOyunModu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOyunModu.ForeColor = System.Drawing.Color.White;
            this.btnOyunModu.Location = new System.Drawing.Point(343, 213);
            this.btnOyunModu.Name = "btnOyunModu";
            this.btnOyunModu.Size = new System.Drawing.Size(107, 47);
            this.btnOyunModu.TabIndex = 2;
            this.btnOyunModu.Text = "Bilgisayar Kullanımı";
            this.btnOyunModu.UseVisualStyleBackColor = false;
            this.btnOyunModu.Click += new System.EventHandler(this.btnOyunModu_Click);
            // 
            // btnAntrenmanModu
            // 
            this.btnAntrenmanModu.BackColor = System.Drawing.Color.DarkOrange;
            this.btnAntrenmanModu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAntrenmanModu.ForeColor = System.Drawing.Color.White;
            this.btnAntrenmanModu.Location = new System.Drawing.Point(0, 141);
            this.btnAntrenmanModu.Name = "btnAntrenmanModu";
            this.btnAntrenmanModu.Size = new System.Drawing.Size(112, 66);
            this.btnAntrenmanModu.TabIndex = 1;
            this.btnAntrenmanModu.Text = " Antrenman Modu";
            this.btnAntrenmanModu.UseVisualStyleBackColor = false;
            this.btnAntrenmanModu.Click += new System.EventHandler(this.btnAntrenmanModu_Click);
            // 
            // pnlBahceEkrani
            // 
            this.pnlBahceEkrani.Controls.Add(this.btnBahceAydinlatma);
            this.pnlBahceEkrani.Controls.Add(this.chkYagmur);
            this.pnlBahceEkrani.Controls.Add(this.btnSulama);
            this.pnlBahceEkrani.Controls.Add(this.pictureBox5);
            this.pnlBahceEkrani.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBahceEkrani.Location = new System.Drawing.Point(0, 0);
            this.pnlBahceEkrani.Name = "pnlBahceEkrani";
            this.pnlBahceEkrani.Size = new System.Drawing.Size(784, 491);
            this.pnlBahceEkrani.TabIndex = 4;
            // 
            // btnBahceAydinlatma
            // 
            this.btnBahceAydinlatma.BackColor = System.Drawing.Color.Green;
            this.btnBahceAydinlatma.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBahceAydinlatma.ForeColor = System.Drawing.Color.White;
            this.btnBahceAydinlatma.Location = new System.Drawing.Point(0, 78);
            this.btnBahceAydinlatma.Name = "btnBahceAydinlatma";
            this.btnBahceAydinlatma.Size = new System.Drawing.Size(128, 62);
            this.btnBahceAydinlatma.TabIndex = 3;
            this.btnBahceAydinlatma.Text = "Bahçe Işıkları: Kapalı";
            this.btnBahceAydinlatma.UseVisualStyleBackColor = false;
            this.btnBahceAydinlatma.Click += new System.EventHandler(this.btnBahceAydinlatma_Click);
            // 
            // chkYagmur
            // 
            this.chkYagmur.AutoSize = true;
            this.chkYagmur.Location = new System.Drawing.Point(134, 78);
            this.chkYagmur.Name = "chkYagmur";
            this.chkYagmur.Size = new System.Drawing.Size(100, 17);
            this.chkYagmur.TabIndex = 2;
            this.chkYagmur.Text = "Yağmur Yağıyor";
            this.chkYagmur.UseVisualStyleBackColor = true;
            this.chkYagmur.CheckedChanged += new System.EventHandler(this.chkYagmur_CheckedChanged);
            // 
            // btnSulama
            // 
            this.btnSulama.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnSulama.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSulama.ForeColor = System.Drawing.Color.White;
            this.btnSulama.Location = new System.Drawing.Point(-2, 0);
            this.btnSulama.Name = "btnSulama";
            this.btnSulama.Size = new System.Drawing.Size(200, 80);
            this.btnSulama.TabIndex = 1;
            this.btnSulama.Text = "Çim Sulama Sistemi: Kapalı";
            this.btnSulama.UseVisualStyleBackColor = false;
            this.btnSulama.Click += new System.EventHandler(this.btnSulama_Click);
            // 
            // pnlGarajEkrani
            // 
            this.pnlGarajEkrani.Controls.Add(this.btnSarj);
            this.pnlGarajEkrani.Controls.Add(this.lblSarjYuzdesi);
            this.pnlGarajEkrani.Controls.Add(this.prgSarj);
            this.pnlGarajEkrani.Controls.Add(this.btnHavalandirma);
            this.pnlGarajEkrani.Controls.Add(this.btnGarajKapi);
            this.pnlGarajEkrani.Controls.Add(this.pictureBox6);
            this.pnlGarajEkrani.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGarajEkrani.Location = new System.Drawing.Point(0, 0);
            this.pnlGarajEkrani.Name = "pnlGarajEkrani";
            this.pnlGarajEkrani.Size = new System.Drawing.Size(784, 491);
            this.pnlGarajEkrani.TabIndex = 5;
            // 
            // btnSarj
            // 
            this.btnSarj.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSarj.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSarj.ForeColor = System.Drawing.Color.White;
            this.btnSarj.Location = new System.Drawing.Point(614, 347);
            this.btnSarj.Name = "btnSarj";
            this.btnSarj.Size = new System.Drawing.Size(170, 50);
            this.btnSarj.TabIndex = 5;
            this.btnSarj.Text = "Araç Sarjı";
            this.btnSarj.UseVisualStyleBackColor = false;
            this.btnSarj.Click += new System.EventHandler(this.btnSarj_Click);
            // 
            // lblSarjYuzdesi
            // 
            this.lblSarjYuzdesi.AutoSize = true;
            this.lblSarjYuzdesi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSarjYuzdesi.Location = new System.Drawing.Point(574, 375);
            this.lblSarjYuzdesi.Name = "lblSarjYuzdesi";
            this.lblSarjYuzdesi.Size = new System.Drawing.Size(34, 20);
            this.lblSarjYuzdesi.TabIndex = 4;
            this.lblSarjYuzdesi.Text = "%0";
            // 
            // prgSarj
            // 
            this.prgSarj.Location = new System.Drawing.Point(484, 398);
            this.prgSarj.Name = "prgSarj";
            this.prgSarj.Size = new System.Drawing.Size(300, 30);
            this.prgSarj.TabIndex = 3;
            // 
            // btnHavalandirma
            // 
            this.btnHavalandirma.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnHavalandirma.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHavalandirma.ForeColor = System.Drawing.Color.White;
            this.btnHavalandirma.Location = new System.Drawing.Point(286, 201);
            this.btnHavalandirma.Name = "btnHavalandirma";
            this.btnHavalandirma.Size = new System.Drawing.Size(153, 49);
            this.btnHavalandirma.TabIndex = 2;
            this.btnHavalandirma.Text = "Havalandırma: Kapalı";
            this.btnHavalandirma.UseVisualStyleBackColor = false;
            this.btnHavalandirma.Click += new System.EventHandler(this.btnHavalandirma_Click);
            // 
            // btnGarajKapi
            // 
            this.btnGarajKapi.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnGarajKapi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGarajKapi.ForeColor = System.Drawing.Color.White;
            this.btnGarajKapi.Location = new System.Drawing.Point(165, 246);
            this.btnGarajKapi.Name = "btnGarajKapi";
            this.btnGarajKapi.Size = new System.Drawing.Size(103, 69);
            this.btnGarajKapi.TabIndex = 1;
            this.btnGarajKapi.Text = "Garaj Kapısı: KAPALI";
            this.btnGarajKapi.UseVisualStyleBackColor = false;
            this.btnGarajKapi.Click += new System.EventHandler(this.btnGarajKapi_Click);
            // 
            // pnlYatakOdasiEkrani
            // 
            this.pnlYatakOdasiEkrani.Controls.Add(this.label9);
            this.pnlYatakOdasiEkrani.Controls.Add(this.label3);
            this.pnlYatakOdasiEkrani.Controls.Add(this.lblIsikSeviyesi);
            this.pnlYatakOdasiEkrani.Controls.Add(this.trackBar1);
            this.pnlYatakOdasiEkrani.Controls.Add(this.lblYatakOdasiSicaklik);
            this.pnlYatakOdasiEkrani.Controls.Add(this.btnUykuModu);
            this.pnlYatakOdasiEkrani.Controls.Add(this.pictureBox3);
            this.pnlYatakOdasiEkrani.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlYatakOdasiEkrani.Location = new System.Drawing.Point(0, 0);
            this.pnlYatakOdasiEkrani.Name = "pnlYatakOdasiEkrani";
            this.pnlYatakOdasiEkrani.Size = new System.Drawing.Size(784, 491);
            this.pnlYatakOdasiEkrani.TabIndex = 2;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(502, 416);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(19, 13);
            this.label9.TabIndex = 8;
            this.label9.Text = "🌑";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(678, 416);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(19, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "💡";
            // 
            // lblIsikSeviyesi
            // 
            this.lblIsikSeviyesi.AutoSize = true;
            this.lblIsikSeviyesi.Location = new System.Drawing.Point(559, 382);
            this.lblIsikSeviyesi.Name = "lblIsikSeviyesi";
            this.lblIsikSeviyesi.Size = new System.Drawing.Size(85, 13);
            this.lblIsikSeviyesi.TabIndex = 6;
            this.lblIsikSeviyesi.Text = "Işık Seviyesi: %0";
            // 
            // trackBar1
            // 
            this.trackBar1.Location = new System.Drawing.Point(527, 398);
            this.trackBar1.Maximum = 100;
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(150, 45);
            this.trackBar1.TabIndex = 5;
            this.trackBar1.TickFrequency = 10;
            this.trackBar1.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // lblYatakOdasiSicaklik
            // 
            this.lblYatakOdasiSicaklik.AutoSize = true;
            this.lblYatakOdasiSicaklik.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYatakOdasiSicaklik.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblYatakOdasiSicaklik.Location = new System.Drawing.Point(688, 0);
            this.lblYatakOdasiSicaklik.Name = "lblYatakOdasiSicaklik";
            this.lblYatakOdasiSicaklik.Size = new System.Drawing.Size(96, 29);
            this.lblYatakOdasiSicaklik.TabIndex = 4;
            this.lblYatakOdasiSicaklik.Text = "22.0 °C";
            this.lblYatakOdasiSicaklik.Click += new System.EventHandler(this.lblYatakOdasiSicaklik_Click);
            // 
            // btnUykuModu
            // 
            this.btnUykuModu.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnUykuModu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUykuModu.ForeColor = System.Drawing.Color.White;
            this.btnUykuModu.Location = new System.Drawing.Point(477, 46);
            this.btnUykuModu.Name = "btnUykuModu";
            this.btnUykuModu.Size = new System.Drawing.Size(118, 60);
            this.btnUykuModu.TabIndex = 1;
            this.btnUykuModu.Text = "Gece Modu";
            this.btnUykuModu.UseVisualStyleBackColor = false;
            this.btnUykuModu.Click += new System.EventHandler(this.btnUykuModu_Click);
            // 
            // pnlSalonEkrani
            // 
            this.pnlSalonEkrani.Controls.Add(this.pbSalonIsik);
            this.pnlSalonEkrani.Controls.Add(this.btnAnaSalter);
            this.pnlSalonEkrani.Controls.Add(this.lblSalonSicaklik);
            this.pnlSalonEkrani.Controls.Add(this.btnSalonIsik);
            this.pnlSalonEkrani.Controls.Add(this.pictureBox1);
            this.pnlSalonEkrani.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSalonEkrani.Location = new System.Drawing.Point(0, 0);
            this.pnlSalonEkrani.Name = "pnlSalonEkrani";
            this.pnlSalonEkrani.Size = new System.Drawing.Size(784, 491);
            this.pnlSalonEkrani.TabIndex = 0;
            // 
            // btnAnaSalter
            // 
            this.btnAnaSalter.BackColor = System.Drawing.Color.DarkGray;
            this.btnAnaSalter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAnaSalter.ForeColor = System.Drawing.Color.Black;
            this.btnAnaSalter.Location = new System.Drawing.Point(693, 69);
            this.btnAnaSalter.Name = "btnAnaSalter";
            this.btnAnaSalter.Size = new System.Drawing.Size(91, 50);
            this.btnAnaSalter.TabIndex = 3;
            this.btnAnaSalter.Text = "Ana Şalter";
            this.btnAnaSalter.UseVisualStyleBackColor = false;
            this.btnAnaSalter.Click += new System.EventHandler(this.btnAnaSalter_Click);
            // 
            // lblSalonSicaklik
            // 
            this.lblSalonSicaklik.AutoSize = true;
            this.lblSalonSicaklik.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSalonSicaklik.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSalonSicaklik.Location = new System.Drawing.Point(688, 0);
            this.lblSalonSicaklik.Name = "lblSalonSicaklik";
            this.lblSalonSicaklik.Size = new System.Drawing.Size(96, 29);
            this.lblSalonSicaklik.TabIndex = 2;
            this.lblSalonSicaklik.Text = "22.0 °C";
            // 
            // btnSalonIsik
            // 
            this.btnSalonIsik.BackColor = System.Drawing.Color.DarkGray;
            this.btnSalonIsik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalonIsik.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSalonIsik.Location = new System.Drawing.Point(693, 171);
            this.btnSalonIsik.Name = "btnSalonIsik";
            this.btnSalonIsik.Size = new System.Drawing.Size(88, 80);
            this.btnSalonIsik.TabIndex = 1;
            this.btnSalonIsik.Text = "Salon Işığı: KAPALI";
            this.btnSalonIsik.UseVisualStyleBackColor = false;
            this.btnSalonIsik.Click += new System.EventHandler(this.btnSalonIsik_Click);
            // 
            // tmrSicaklik
            // 
            this.tmrSicaklik.Enabled = true;
            this.tmrSicaklik.Interval = 3000;
            this.tmrSicaklik.Tick += new System.EventHandler(this.tmrSicaklik_Tick);
            // 
            // tmrSaat
            // 
            this.tmrSaat.Enabled = true;
            this.tmrSaat.Interval = 1000;
            this.tmrSaat.Tick += new System.EventHandler(this.tmrSaat_Tick);
            // 
            // pbSalonIsik
            // 
            this.pbSalonIsik.Image = global::CansuHouse.Properties.Resources.lamba_kapali;
            this.pbSalonIsik.Location = new System.Drawing.Point(693, 115);
            this.pbSalonIsik.Name = "pbSalonIsik";
            this.pbSalonIsik.Size = new System.Drawing.Size(91, 57);
            this.pbSalonIsik.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbSalonIsik.TabIndex = 4;
            this.pbSalonIsik.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::CansuHouse.Properties.Resources.salon_du;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(784, 491);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox3.Image = global::CansuHouse.Properties.Resources.yatak_odası;
            this.pictureBox3.Location = new System.Drawing.Point(0, 0);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(784, 491);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 9;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox6.Image = global::CansuHouse.Properties.Resources.garaj;
            this.pictureBox6.Location = new System.Drawing.Point(0, 0);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(784, 491);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 6;
            this.pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox5.Image = global::CansuHouse.Properties.Resources.bahçe;
            this.pictureBox5.Location = new System.Drawing.Point(0, 0);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(784, 491);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 6;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox4.Image = global::CansuHouse.Properties.Resources.hobi_odası;
            this.pictureBox4.Location = new System.Drawing.Point(0, 0);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(784, 491);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 6;
            this.pictureBox4.TabStop = false;
            // 
            // pbMutfakIsik
            // 
            this.pbMutfakIsik.Image = global::CansuHouse.Properties.Resources.lamba_kapali;
            this.pbMutfakIsik.Location = new System.Drawing.Point(-2, 144);
            this.pbMutfakIsik.Name = "pbMutfakIsik";
            this.pbMutfakIsik.Size = new System.Drawing.Size(100, 71);
            this.pbMutfakIsik.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbMutfakIsik.TabIndex = 5;
            this.pbMutfakIsik.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.Image = global::CansuHouse.Properties.Resources.mutfak;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(784, 491);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cansu-House Akıllı Ev Sistemi";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlMutfakEkrani.ResumeLayout(false);
            this.pnlMutfakEkrani.PerformLayout();
            this.pnlHobiOdasiEkrani.ResumeLayout(false);
            this.pnlHobiOdasiEkrani.PerformLayout();
            this.pnlBahceEkrani.ResumeLayout(false);
            this.pnlBahceEkrani.PerformLayout();
            this.pnlGarajEkrani.ResumeLayout(false);
            this.pnlGarajEkrani.PerformLayout();
            this.pnlYatakOdasiEkrani.ResumeLayout(false);
            this.pnlYatakOdasiEkrani.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            this.pnlSalonEkrani.ResumeLayout(false);
            this.pnlSalonEkrani.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSalonIsik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMutfakIsik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnGaraj;
        private System.Windows.Forms.Button btnBahce;
        private System.Windows.Forms.Button btnHobiOdasi;
        private System.Windows.Forms.Button btnYatakOdasi;
        private System.Windows.Forms.Button btnMutfak;
        private System.Windows.Forms.Button btnSalon;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlSalonEkrani;
        private System.Windows.Forms.Panel pnlMutfakEkrani;
        private System.Windows.Forms.Panel pnlYatakOdasiEkrani;
        private System.Windows.Forms.Panel pnlHobiOdasiEkrani;
        private System.Windows.Forms.Panel pnlBahceEkrani;
        private System.Windows.Forms.Panel pnlGarajEkrani;
        private System.Windows.Forms.Label lblSalonSicaklik;
        private System.Windows.Forms.Button btnSalonIsik;
        private System.Windows.Forms.Timer tmrSicaklik;
        private System.Windows.Forms.Button btnAlarmTest;
        private System.Windows.Forms.Button btnGazVanasi;
        private System.Windows.Forms.Button btnUykuModu;
        private System.Windows.Forms.Button btnOyunModu;
        private System.Windows.Forms.Button btnAntrenmanModu;
        private System.Windows.Forms.Button btnSulama;
        private System.Windows.Forms.Button btnGarajKapi;
        private System.Windows.Forms.Label lblMutfakSicaklik;
        private System.Windows.Forms.Label lblHobiOdasiSicaklik;
        private System.Windows.Forms.Label lblYatakOdasiSicaklik;
        private System.Windows.Forms.Button btnMutfakIsik;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.Timer tmrSaat;
        private System.Windows.Forms.Label lblIsikSeviyesi;
        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.CheckBox chkYagmur;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAnaSalter;
        private System.Windows.Forms.Button btnBahceAydinlatma;
        private System.Windows.Forms.Button btnHavalandirma;
        private System.Windows.Forms.Button btnSarj;
        private System.Windows.Forms.Label lblSarjYuzdesi;
        private System.Windows.Forms.ProgressBar prgSarj;
        private System.Windows.Forms.PictureBox pbSalonIsik;
        private System.Windows.Forms.PictureBox pbMutfakIsik;

        private void lblYatakOdasiSicaklik_Click(object sender, EventArgs e) { }
        private void pnlHobiOdasiEkrani_Click(object sender, EventArgs e) { }
        private void pnlHeader_Paint(object sender, PaintEventArgs e) { }

        private PictureBox pictureBox1;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
    }

}

