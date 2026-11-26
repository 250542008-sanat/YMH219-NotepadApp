using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NTp_NotepadeApp
{
    public partial class Form1 : Form
    {
        // Arayüz elemanlarý
        private ListBox lstNotlar = null!;
        private Label lblNotSayisi = null!;
        private TextBox txtBaslik = null!;
        private ComboBox cmbKategori = null!;
        private RichTextBox rtbIcerik = null!;
        private Label lblTarihler = null!;
        private Button btnYeni = null!;
        private Button btnKaydet = null!;
        private Button btnSil = null!;
        private Label lblDurum = null!;

        // Veri koleksiyonu
        private List<Not> notlar = new List<Not>();
        private Not? seciliNot = null;

        public Form1()
        {
            InitializeComponent();
            ArayuzuKur();
            ListeyiGuncelle();
        }

        private void ArayuzuKur()
        {
            this.Text = "YMH219 - Not Defteri Uygulamasý";
            this.ClientSize = new Size(880, 560);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Sol Panel: Not Listesi
            Label lblListeBaslik = new Label()
            {
                Text = "Notlarým",
                Location = new Point(15, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
            };

            lstNotlar = new ListBox()
            {
                Location = new Point(15, 42),
                Size = new Size(285, 455),
                Font = new Font("Segoe UI", 9.5f)
            };
            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;

            lblNotSayisi = new Label()
            {
                Text = "Toplam not: 0",
                Location = new Point(15, 505),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            // Sað Panel: Not Düzenleme Alaný
            Label lblBaslik = new Label()
            {
                Text = "Baþlýk:",
                Location = new Point(320, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            txtBaslik = new TextBox()
            {
                Location = new Point(320, 40),
                Size = new Size(370, 27),
                Font = new Font("Segoe UI", 10f),
                PlaceholderText = "Not baþlýðýný girin..."
            };

            Label lblKategori = new Label()
            {
                Text = "Kategori:",
                Location = new Point(705, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            cmbKategori = new ComboBox()
            {
                Location = new Point(705, 40),
                Size = new Size(160, 27),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbKategori.Items.AddRange(new object[] { "Genel", "Ders", "Proje", "Kiþisel", "Önemli" });
            cmbKategori.SelectedIndex = 0;

            Label lblIcerik = new Label()
            {
                Text = "Ýçerik:",
                Location = new Point(320, 78),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            rtbIcerik = new RichTextBox()
            {
                Location = new Point(320, 100),
                Size = new Size(545, 330),
                Font = new Font("Segoe UI", 10f)
            };

            lblTarihler = new Label()
            {
                Text = "Oluþturma: -  |  Son Düzenleme: -",
                Location = new Point(320, 438),
                AutoSize = true,
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 8.5f)
            };

            // Ýþlem Butonlarý
            btnYeni = new Button() { Text = "Yeni Not", Location = new Point(320, 465), Size = new Size(125, 34) };
            btnYeni.Click += BtnYeni_Click;

            btnKaydet = new Button() { Text = "Ekle / Güncelle", Location = new Point(455, 465), Size = new Size(145, 34) };
            btnKaydet.Click += BtnKaydet_Click;

            btnSil = new Button() { Text = "Seçili Notu Sil", Location = new Point(610, 465), Size = new Size(135, 34) };
            btnSil.Click += BtnSil_Click;

            // Alt Durum Çubuðu
            lblDurum = new Label()
            {
                Text = "Durum: Hazýr",
                Location = new Point(15, 530),
                AutoSize = true,
                ForeColor = Color.DarkBlue,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            this.Controls.AddRange(new Control[]
            {
                lblListeBaslik, lstNotlar, lblNotSayisi,
                lblBaslik, txtBaslik, lblKategori, cmbKategori,
                lblIcerik, rtbIcerik, lblTarihler,
                btnYeni, btnKaydet, btnSil, lblDurum
            });
        }

        private void ListeyiGuncelle()
        {
            Not? aktif = seciliNot;
            lstNotlar.SelectedIndexChanged -= LstNotlar_SelectedIndexChanged;
            lstNotlar.Items.Clear();

            foreach (Not n in notlar.OrderByDescending(x => x.DuzenlemeTarihi))
            {
                lstNotlar.Items.Add(n);
            }

            if (aktif != null && lstNotlar.Items.Contains(aktif))
            {
                lstNotlar.SelectedItem = aktif;
            }

            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
            lblNotSayisi.Text = $"Toplam not: {notlar.Count}";
        }

        private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secilen)
            {
                seciliNot = secilen;
                txtBaslik.Text = secilen.Baslik;
                cmbKategori.SelectedItem = cmbKategori.Items.Contains(secilen.Kategori) ? secilen.Kategori : "Genel";
                rtbIcerik.Text = secilen.Icerik;
                lblTarihler.Text = $"Oluþturma: {secilen.OlusturmaTarihi:dd.MM.yyyy HH:mm}  |  Son Düzenleme: {secilen.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
                DurumGuncelle($"Durum: '{secilen.Baslik}' seçildi.", Color.DarkBlue);
            }
        }

        private void BtnYeni_Click(object? sender, EventArgs e)
        {
            FormuTemizle();
            txtBaslik.Focus();
            DurumGuncelle("Durum: Yeni not oluþturmaya hazýr.", Color.DarkBlue);
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            string icerik = rtbIcerik.Text.Trim();
            string kategori = cmbKategori.SelectedItem?.ToString() ?? "Genel";

            if (string.IsNullOrEmpty(baslik))
            {
                MessageBox.Show("Lütfen not için bir baþlýk girin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return;
            }

            if (seciliNot == null)
            {
                Not yeniNot = new Not
                {
                    Baslik = baslik,
                    Icerik = icerik,
                    Kategori = kategori,
                    OlusturmaTarihi = DateTime.Now,
                    DuzenlemeTarihi = DateTime.Now
                };
                notlar.Add(yeniNot);
                seciliNot = yeniNot;
                DurumGuncelle($"Durum: '{baslik}' eklendi.", Color.DarkGreen);
            }
            else
            {
                seciliNot.Baslik = baslik;
                seciliNot.Icerik = icerik;
                seciliNot.Kategori = kategori;
                seciliNot.DuzenlemeTarihi = DateTime.Now;
                DurumGuncelle($"Durum: '{baslik}' güncellendi.", Color.DarkGreen);
            }

            lblTarihler.Text = $"Oluþturma: {seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm}  |  Son Düzenleme: {seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            ListeyiGuncelle();
        }

        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                $"'{seciliNot.Baslik}' baþlýklý notu silmek istediðinize emin misiniz?",
                "Silme Onayý",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay == DialogResult.Yes)
            {
                string silinenAd = seciliNot.Baslik;
                notlar.Remove(seciliNot);
                FormuTemizle();
                ListeyiGuncelle();
                DurumGuncelle($"Durum: '{silinenAd}' silindi.", Color.DarkOrange);
            }
        }

        private void FormuTemizle()
        {
            seciliNot = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            cmbKategori.SelectedIndex = 0;
            rtbIcerik.Clear();
            lblTarihler.Text = "Oluþturma: -  |  Son Düzenleme: -";
        }

        private void DurumGuncelle(string mesaj, Color renk)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = renk;
        }
    }
}