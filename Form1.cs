using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YYU_Kafeterya_Menu
{
    public partial class Form1 : Form
    {
        double toplamTutar = 0;
        List<double> urunFiyatlari = new List<double>();

        string[] kategoriAdlari = { "ana yemekler", "tatlılar", "sıcak içecekler", "soğuk içecekler" };
        string[] urunAdlari =
        {
            "tavuk pilav", "küfte", "köri soslu tavuklu makarna",
            "güllaç (ıslak peçete)", "baklava", "limonlu cheesecake",
            "kaçamayan çay", "türk kahvesi", "türk kahvesi dışındaki herhangi bir kahve",
            "su", "sarı kula", "narata mandalinata"
        };
        double[] urunBirimFiyatlari =
        {
            251, 239, 500,
            40, 9999, 222,
            1, 2, 3,
            10, 20, 30
        };

        CheckBox[] urunKutulari = new CheckBox[12];
        NumericUpDown[] adetKutulari = new NumericUpDown[12];
        ComboBox cmbMasaNo;
        ListBox lstSiparis;
        Label lblToplamTutar;
        Button btnEkle;
        Button btnSeciliSil;
        Button btnTemizle;
        Button btnSiparisVer;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "TANER HOCANIN ONYÜZBİNMİLYON YILDIZLI YERİ";
            this.Size = new Size(920, 580);
            this.StartPosition = FormStartPosition.CenterScreen;

            for (int k = 0; k < kategoriAdlari.Length; k++)
            {
                GroupBox grp = new GroupBox();
                grp.Text = kategoriAdlari[k];
                grp.Size = new Size(240, 195);

                int sutun = k % 2;
                int satir = k / 2;
                grp.Location = new Point(20 + sutun * 260, 20 + satir * 215);

                for (int u = 0; u < 3; u++)
                {
                    int index = k * 3 + u;

                    CheckBox chk = new CheckBox();
                    chk.Text = urunAdlari[index] + " - " + urunBirimFiyatlari[index] + " lira";
                    chk.Location = new Point(12, 30 + u * 45);
                    chk.Size = new Size(165, 30);
                    urunKutulari[index] = chk;

                    NumericUpDown num = new NumericUpDown();
                    num.Minimum = 1;
                    num.Maximum = 50;
                    num.Value = 1;
                    num.Location = new Point(180, 33 + u * 45);
                    num.Size = new Size(48, 25);
                    adetKutulari[index] = num;

                    grp.Controls.Add(chk);
                    grp.Controls.Add(num);
                }

                this.Controls.Add(grp);
            }

            Label lblMasa = new Label();
            lblMasa.Text = "MASA SEÇİNİZ:";
            lblMasa.Location = new Point(560, 25);
            lblMasa.Size = new Size(100, 25);
            this.Controls.Add(lblMasa);

            cmbMasaNo = new ComboBox();
            cmbMasaNo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasaNo.Location = new Point(660, 22);
            cmbMasaNo.Size = new Size(210, 28);
            for (int i = 1; i <= 10; i++)
            {
                cmbMasaNo.Items.Add("MASA " + i);
            }
            cmbMasaNo.SelectedIndex = 0;
            this.Controls.Add(cmbMasaNo);

            lstSiparis = new ListBox();
            lstSiparis.Location = new Point(560, 60);
            lstSiparis.Size = new Size(310, 230);
            this.Controls.Add(lstSiparis);

            lblToplamTutar = new Label();
            lblToplamTutar.Text = "toplam: 0 lira";
            lblToplamTutar.Font = new Font(this.Font.FontFamily, 12, FontStyle.Bold);
            lblToplamTutar.Location = new Point(560, 300);
            lblToplamTutar.Size = new Size(310, 30);
            this.Controls.Add(lblToplamTutar);

            btnEkle = new Button();
            btnEkle.Text = "sepete ekle";
            btnEkle.Location = new Point(560, 340);
            btnEkle.Size = new Size(310, 38);
            btnEkle.Click += BtnEkle_Click;
            this.Controls.Add(btnEkle);

            btnSeciliSil = new Button();
            btnSeciliSil.Text = "ürünü çıkar";
            btnSeciliSil.Location = new Point(560, 386);
            btnSeciliSil.Size = new Size(310, 38);
            btnSeciliSil.Click += BtnSeciliSil_Click;
            this.Controls.Add(btnSeciliSil);

            btnTemizle = new Button();
            btnTemizle.Text = "temizle";
            btnTemizle.Location = new Point(560, 432);
            btnTemizle.Size = new Size(150, 38);
            btnTemizle.Click += BtnTemizle_Click;
            this.Controls.Add(btnTemizle);

            btnSiparisVer = new Button();
            btnSiparisVer.Text = "siparişi onayla";
            btnSiparisVer.Location = new Point(720, 432);
            btnSiparisVer.Size = new Size(150, 38);
            btnSiparisVer.Click += BtnSiparisVer_Click;
            this.Controls.Add(btnSiparisVer);
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            bool urunSecildiMi = false;

            for (int i = 0; i < urunKutulari.Length; i++)
            {
                if (urunKutulari[i].Checked)
                {
                    int adet = (int)adetKutulari[i].Value;
                    double araToplam = urunBirimFiyatlari[i] * adet;

                    lstSiparis.Items.Add(adet + "x " + urunAdlari[i] + " - " + araToplam + " lira");
                    urunFiyatlari.Add(araToplam);

                    toplamTutar += araToplam;
                    lblToplamTutar.Text = "toplam: " + toplamTutar + " lira";

                    urunKutulari[i].Checked = false;
                    adetKutulari[i].Value = 1;
                    urunSecildiMi = true;
                }
            }

            if (!urunSecildiMi)
            {
                MessageBox.Show("menüden en az bir ürün seçiniz", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSeciliSil_Click(object sender, EventArgs e)
        {
            int seciliIndex = lstSiparis.SelectedIndex;

            if (seciliIndex != -1)
            {
                toplamTutar -= urunFiyatlari[seciliIndex];
                lblToplamTutar.Text = "toplam: " + toplamTutar + " lira";

                lstSiparis.Items.RemoveAt(seciliIndex);
                urunFiyatlari.RemoveAt(seciliIndex);
            }
            else
            {
                MessageBox.Show("listeden çıkarmak istediğiniz ürünü seçiniz", "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            lstSiparis.Items.Clear();
            urunFiyatlari.Clear();
            toplamTutar = 0;
            lblToplamTutar.Text = "toplam: 0 lira";
        }

        private void BtnSiparisVer_Click(object sender, EventArgs e)
        {
            if (lstSiparis.Items.Count == 0)
            {
                MessageBox.Show("önce ürün ekleyin.", "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string seciliMasa = cmbMasaNo.SelectedItem.ToString();
            MessageBox.Show(seciliMasa + " için siparişiniz alınmıştır.\nTOPLAM: " + toplamTutar + " lira",
                            "sipariş onayı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            BtnTemizle_Click(sender, e);
        }
    }
}
