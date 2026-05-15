using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CansuHouse
{
    public partial class Form1 : Form
    {
        bool antrenmanModuAktif = false;
        bool oyunModuAktif = false;
        bool elektrikVar = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSalon_Click(object sender, EventArgs e)
        {
            pnlSalonEkrani.BringToFront();
        }

        private void btnMutfak_Click(object sender, EventArgs e)
        {
            pnlMutfakEkrani.BringToFront();
        }

        private void btnYatakOdasi_Click(object sender, EventArgs e)
        {
            pnlYatakOdasiEkrani.BringToFront();
        }

        private void btnHobiOdasi_Click(object sender, EventArgs e)
        {
            pnlHobiOdasiEkrani.BringToFront();
        }

        private void btnBahce_Click(object sender, EventArgs e)
        {
            pnlBahceEkrani.BringToFront();
        }

        private void btnGaraj_Click(object sender, EventArgs e)
        {
            pnlGarajEkrani.BringToFront();
        }

        private void btnSalonIsik_Click(object sender, EventArgs e)
        {
            if (elektrikVar == false)
            {
                MessageBox.Show("Şalter kapalı, evde elektrik yok.", "Sistem Uyarısı", MessageBoxButtons.OK);
                return;
            }

            System.Media.SoundPlayer tikSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\tik.wav");
            tikSesi.Play();

            if (btnSalonIsik.Text.Contains("KAPALI"))
            {
                btnSalonIsik.Text = "Salon Işığı: AÇIK";
                btnSalonIsik.BackColor = Color.Gold;
                pbSalonIsik.Image = Properties.Resources.lamba_acik;
            }
            else
            {
                btnSalonIsik.Text = "Salon Işığı: KAPALI";
                btnSalonIsik.BackColor = Color.Gray;
                pbSalonIsik.Image = Properties.Resources.lamba_kapali;
            }
        }

        private void btnMutfakIsik_Click(object sender, EventArgs e)
        {
            if (elektrikVar == false)
            {
                MessageBox.Show("Şalter kapalı, evde elektrik yok.", "Sistem Uyarısı", MessageBoxButtons.OK);
                return;
            }

            System.Media.SoundPlayer tikSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\tik.wav");
            tikSesi.Play();

            if (btnMutfakIsik.Text.Contains("KAPALI"))
            {
                btnMutfakIsik.Text = "Mutfak Işığı: AÇIK";
                btnMutfakIsik.BackColor = Color.Gold;
                pbMutfakIsik.Image = Properties.Resources.lamba_acik;
            }
            else
            {
                btnMutfakIsik.Text = "Mutfak Işığı: KAPALI";
                btnMutfakIsik.BackColor = Color.Gray;
                pbMutfakIsik.Image = Properties.Resources.lamba_kapali;
            }
        }

        private void btnAlarmTest_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer alarmSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\alarm.wav");
            alarmSesi.Play();

            btnGazVanasi.Text = "Doğalgaz Vanası: KAPALI";
            btnGazVanasi.BackColor = Color.OrangeRed;

            MessageBox.Show("Gaz kaçağı algılandı! Vanalar otomatik olarak kapatıldı.", "Cansu-House Güvenlik Sistemi", MessageBoxButtons.OK);
        }

        private void btnAntrenmanModu_Click(object sender, EventArgs e)
        {
            if (oyunModuAktif == true)
            {
                MessageBox.Show("Şu an Oyun Modu aktif! Lütfen önce onu kapatın.", "Sistem Çakışması", MessageBoxButtons.OK);
                return;
            }

            System.Media.SoundPlayer antrenmanSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\antrenman.wav");
            antrenmanSesi.Play();

            if (antrenmanModuAktif == false)
            {
                antrenmanModuAktif = true;
                btnAntrenmanModu.BackColor = Color.OrangeRed;
                btnAntrenmanModu.Text = "Antrenman Modu: AKTİF";
                lblHobiOdasiSicaklik.Text = "18,0 °C";
            }
            else
            {
                antrenmanModuAktif = false;
                btnAntrenmanModu.BackColor = Color.DarkOrange;
                btnAntrenmanModu.Text = "Antrenman Modu";
            }
        }

        private void btnOyunModu_Click(object sender, EventArgs e)
        {
            if (antrenmanModuAktif == true)
            {
                MessageBox.Show("Şu an Antrenman Modu aktif! Lütfen önce onu kapatın.", "Sistem Çakışması", MessageBoxButtons.OK);
                return;
            }

            System.Media.SoundPlayer pcSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\bilgisayar.wav");
            pcSesi.Play();

            if (oyunModuAktif == false)
            {
                oyunModuAktif = true;
                btnOyunModu.BackColor = Color.DeepPink;
                btnOyunModu.Text = "Oyun Modu: AKTİF";
            }
            else
            {
                oyunModuAktif = false;
                btnOyunModu.BackColor = Color.Purple;
                btnOyunModu.Text = "Oyun Modu";
            }
        }

        private void btnSulama_Click(object sender, EventArgs e)
        {
            if (chkYagmur.Checked == true)
            {
                MessageBox.Show("Hava yağmurlu olduğu için sulama başlatılamaz!", "Sistem Engellendi", MessageBoxButtons.OK);
                return;
            }

            System.Media.SoundPlayer suSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\sulama.wav");
            suSesi.Play();

            if (btnSulama.Text.Contains("KAPALI"))
            {
                btnSulama.Text = "Çim Sulama Sistemi: AÇIK";
                btnSulama.BackColor = Color.DodgerBlue;
            }
            else
            {
                btnSulama.Text = "Çim Sulama Sistemi: KAPALI";
                btnSulama.BackColor = Color.SaddleBrown;
            }
        }

        private void btnHavalandirma_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer fanSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\havalandirma.wav");
            fanSesi.Play();

            if (btnHavalandirma.Text.Contains("KAPALI"))
            {
                btnHavalandirma.Text = "Havalandırma: AÇIK";
                btnHavalandirma.BackColor = Color.DarkTurquoise;
            }
            else
            {
                btnHavalandirma.Text = "Havalandırma: KAPALI";
                btnHavalandirma.BackColor = Color.Gray;
            }
        }

        private void btnSarj_Click(object sender, EventArgs e)
        {
            if (prgSarj.Value < 100)
            {
                System.Media.SoundPlayer sarjSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\sarj.wav");
                sarjSesi.Play();

                prgSarj.Value += 25;
                lblSarjYuzdesi.Text = "%" + prgSarj.Value.ToString();

                if (prgSarj.Value == 100)
                {
                    MessageBox.Show("Araç bataryası tamamen doldu.", "Garaj Enerji Sistemi", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Araç zaten tamamen şarjlı durumda.", "Garaj Enerji Sistemi", MessageBoxButtons.OK);
            }
        }

        private void btnUykuModu_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer modSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\mod.wav");
            modSesi.Play();

            if (btnUykuModu.Text == "Uyku Modu")
            {
                btnUykuModu.Text = "Uyku Modu: AKTİF";
                btnUykuModu.BackColor = Color.Indigo;
                MessageBox.Show("Ev ışıkları kapatıldı, kapılar kilitlendi.", "Uyku Modu", MessageBoxButtons.OK);
            }
            else
            {
                btnUykuModu.Text = "Uyku Modu";
                btnUykuModu.BackColor = Color.DarkSlateBlue;
            }
        }

        private void btnAnaSalter_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer salterSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\salter.wav");
            salterSesi.Play();

            if (elektrikVar == true)
            {
                elektrikVar = false;
                btnAnaSalter.Text = "Ana Şalter: KAPALI";
                btnAnaSalter.BackColor = Color.Gray;

                btnSalonIsik.Text = "Salon Işığı: KAPALI";
                btnSalonIsik.BackColor = Color.Gray;
                if (pbSalonIsik.Image != null) pbSalonIsik.Image = Properties.Resources.lamba_kapali;

                btnMutfakIsik.Text = "Mutfak Işığı: KAPALI";
                btnMutfakIsik.BackColor = Color.Gray;
                if (pbMutfakIsik.Image != null) pbMutfakIsik.Image = Properties.Resources.lamba_kapali;

                MessageBox.Show("Ana şalter indirildi, evin elektriği kesildi.", "Güvenlik", MessageBoxButtons.OK);
            }
            else
            {
                elektrikVar = true;
                btnAnaSalter.Text = " Ana Şalter: AÇIK";
                btnAnaSalter.BackColor = Color.MediumSeaGreen;
                MessageBox.Show("Elektrik akımı tekrar sağlandı.", "Güvenlik", MessageBoxButtons.OK);
            }
        }

        private void tmrSicaklik_Tick(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int tamKisim = rnd.Next(21, 24);
            int ondalikKisim = rnd.Next(0, 10);

            lblSalonSicaklik.Text = tamKisim.ToString() + "," + ondalikKisim.ToString() + " °C";
            lblMutfakSicaklik.Text = (tamKisim + 1).ToString() + "," + ondalikKisim.ToString() + " °C";
            lblYatakOdasiSicaklik.Text = (tamKisim - 1).ToString() + "," + ondalikKisim.ToString() + " °C";

            if (antrenmanModuAktif == false)
            {
                lblHobiOdasiSicaklik.Text = tamKisim.ToString() + "," + ondalikKisim.ToString() + " °C";
            }
        }

        private void btnGazVanasi_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer tikSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\tik.wav");
            tikSesi.Play();

            if (btnGazVanasi.Text.Contains("AÇIK"))
            {
                btnGazVanasi.Text = "Doğalgaz Vanası: KAPALI";
                btnGazVanasi.BackColor = Color.OrangeRed;
            }
            else
            {
                btnGazVanasi.Text = "Doğalgaz Vanası: AÇIK";
                btnGazVanasi.BackColor = Color.MediumSeaGreen;
            }
        }

        private void tmrSaat_Tick(object sender, EventArgs e)
        {
            lblSaat.Text = DateTime.Now.ToString("dd MMMM yyyy - HH:mm:ss");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Cansu-House kapatılsın mı?", "Sistem Çıkışı", MessageBoxButtons.YesNo);
            if (cevap == DialogResult.No) e.Cancel = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Başlangıç metinleri
            btnUykuModu.Text = "Uyku Modu";
            btnOyunModu.Text = "Oyun Modu";
            btnSulama.Text = "Çim Sulama Sistemi: KAPALI";
            btnMutfakIsik.Text = "Mutfak Işığı: KAPALI";
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            lblIsikSeviyesi.Text = "Işık Seviyesi: %" + trackBar1.Value.ToString();
        }

        private void chkYagmur_CheckedChanged(object sender, EventArgs e)
        {
            if (chkYagmur.Checked == true)
            {
                if (btnSulama.Text.Contains("AÇIK"))
                {
                    btnSulama.Text = "Çim Sulama Sistemi: KAPALI";
                    btnSulama.BackColor = Color.SaddleBrown;
                    MessageBox.Show("Yağmur nedeniyle sulama durduruldu.", "Akıllı Sensör", MessageBoxButtons.OK);
                }
            }
        }

        private void btnBahceAydinlatma_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer tikSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\tik.wav");
            tikSesi.Play();

            if (btnBahceAydinlatma.Text.Contains("AÇIK"))
            {
                btnBahceAydinlatma.Text = " Bahçe Işıkları: KAPALI";
                btnBahceAydinlatma.BackColor = Color.DarkSlateGray;
            }
            else
            {
                btnBahceAydinlatma.Text = " Bahçe Işıkları: AÇIK";
                btnBahceAydinlatma.BackColor = Color.Gold;
            }
        }

        private void btnGarajKapi_Click(object sender, EventArgs e)
        {
            System.Media.SoundPlayer motorSesi = new System.Media.SoundPlayer(Application.StartupPath + "\\motor.wav");
            motorSesi.Play();

            if (btnGarajKapi.Text.Contains("KAPALI"))
            {
                btnGarajKapi.Text = "Garaj Kapısı: AÇIK";
                btnGarajKapi.BackColor = Color.SeaGreen;
                MessageBox.Show("Garaj kapısı açılıyor, bekleyiniz.", "Garaj Sistemi", MessageBoxButtons.OK);
            }
            else
            {
                btnGarajKapi.Text = "Garaj Kapısı: KAPALI";
                btnGarajKapi.BackColor = Color.DarkSlateGray;
                MessageBox.Show("Garaj kapısı kapatıldı.", "Garaj Sistemi", MessageBoxButtons.OK);
            }
        }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click_1(object sender, EventArgs e) { }
    }
}