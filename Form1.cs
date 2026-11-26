
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NTp_NotepadeApp
{
    public partial class Form1 : Form
    {
        // Arayüz elemanlarý
        private MenuStrip menuStrip = null!;
        private TextBox txtArama = null!;
        private ComboBox cmbKategoriFiltre = null!;
        private ListBox lstNotlar = null!;
        private Label lblNotSayisi = null!;
        private TextBox txtBaslik = null!;
        private ComboBox cmbKategori = null!;
        private RichTextBox rtbIcerik = null!;
        private Label lblTarihler = null!;
        private Button btnYeni = null!;
        private Button btnKaydet = null!;
        private Button btnSil = null!;
        private Button btnDisaAktar = null!;
        private Label lblDurum = null!;

        // Veri ve dosya yönetimi
        private readonly NotDeposu depo = new NotDeposu();
        private List<Not> notlar = new List<Not>();
        private Not? seciliNot = null;

        public Form1()
        {
            InitializeComponent();
            ArayuzuKur();
            this.Load += Form1_Load;
        }

        private void ArayuzuKur()
        {
            this.Text = "YMH219 - Not Defteri Uygulamasý";
            this.ClientSize = new Size(900, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Üst Menü
            menuStrip = new MenuStrip();
            ToolStripMenuItem mnuDosya = new ToolStripMenuItem("Dosya");

            ToolStripMenuItem mnuJsonKaydet = new ToolStripMenuItem("JSON Olarak Kaydet", null, (s, e) => NotlariDiskeKaydet(true))
            {
                ShortcutKeys = Keys.Control | Keys.S
            };
            ToolStripMenuItem mnuJsonYukle = new ToolStripMenuItem("JSON Dosyasýndan Yeniden Yükle", null, (s, e) => NotlariDisktenYukle(true));
            ToolStripMenuItem mnuTxtAktar = new ToolStripMenuItem("Seçili Notu .txt Olarak Dýþa Aktar", null, BtnDisaAktar_Click);
            ToolStripMenuItem mnuCikis = new ToolStripMenuItem("Çýkýþ", null, (s, e) => this.Close());

            mnuDosya.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuJsonKaydet, mnuJsonYukle, new ToolStripSeparator(), mnuTxtAktar, new ToolStripSeparator(), mnuCikis
            });
            menuStrip.Items.Add(mnuDosya);
            this.MainMenuStrip = menuStrip;

            // Sol Panel: Arama, Filtre ve Not Listesi
            Label lblListeBaslik = new Label()
            {
                Text = "Notlarým",
                Location = new Point(15, 36),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
            };

            txtArama = new TextBox()
            {
                Location = new Point(15, 62),
                Size = new Size(295, 25),
                Font = new Font("Segoe UI", 9.5f),
                PlaceholderText = "Baþlýk veya içerikte ara..."
            };
            txtArama.TextChanged += (s, e) => ListeyiGuncelle();

            cmbKategoriFiltre = new ComboBox()
            {
                Location = new Point(15, 93),
                Size = new Size(295, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbKategoriFiltre.Items.AddRange(new object[] { "Tümü", "Genel", "Ders", "Proje", "Kiþisel", "Önemli" });
            cmbKategoriFiltre.SelectedIndex = 0;
            cmbKategoriFiltre.SelectedIndexChanged += (s, e) => ListeyiGuncelle();

            lstNotlar = new ListBox()
            {
                Location = new Point(15, 126),
                Size = new Size(295, 405),
                Font = new Font("Segoe UI", 9.5f)
            };
            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;

            lblNotSayisi = new Label()
            {
                Text = "Toplam not: 0",
                Location = new Point(15, 538),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            // Sað Panel: Not Düzenleme Alaný
            Label lblBaslik = new Label()
            {
                Text = "Baþlýk:",
                Location = new Point(330, 36),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            txtBaslik = new TextBox()
            {
                Location = new Point(330, 60),
                Size = new Size(380, 27),
                Font = new Font("Segoe UI", 10f),
                PlaceholderText = "Not baþlýðýný girin..."
            };

            Label lblKategori = new Label()
            {
                Text = "Kategori:",
                Location = new Point(725, 36),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            cmbKategori = new ComboBox()
            {
                Location = new Point(725, 60),
                Size = new Size(160, 27),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbKategori.Items.AddRange(new object[] { "Genel", "Ders", "Proje", "Kiþisel", "Önemli" });
            cmbKategori.SelectedIndex = 0;

            Label lblIcerik = new Label()
            {
                Text = "Ýçerik:",
                Location = new Point(330, 96),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            rtbIcerik = new RichTextBox()
            {
                Location = new Point(330, 120),
                Size = new Size(555, 345),
                Font = new Font("Segoe UI", 10f)
            };

            lblTarihler = new Label()
            {
                Text = "Oluþturma: -  |  Son Düzenleme: -",
                Location = new Point(330, 472),
                AutoSize = true,
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 8.5f)
            };

            // Ýþlem Butonlarý
            btnYeni = new Button() { Text = "Yeni Not", Location = new Point(330, 497), Size = new Size(115, 34) };
            btnYeni.Click += BtnYeni_Click;

            btnKaydet = new Button() { Text = "Ekle / Güncelle", Location = new Point(455, 497), Size = new Size(140, 34) };
            btnKaydet.Click += BtnKaydet_Click;

            btnSil = new Button() { Text = "Seçili Notu Sil", Location = new Point(605, 497), Size = new Size(130, 34) };
            btnSil.Click += BtnSil_Click;

            btnDisaAktar = new Button() { Text = ".txt Dýþa Aktar", Location = new Point(745, 497), Size = new Size(140, 34) };
            btnDisaAktar.Click += BtnDisaAktar_Click;

            // Alt Durum Çubuðu
            lblDurum = new Label()
            {
                Text = "Durum: Hazýr",
                Location = new Point(15, 566),
                AutoSize = true,
                ForeColor = Color.DarkBlue,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            this.Controls.AddRange(new Control[]
            {
                menuStrip,
                lblListeBaslik, txtArama, cmbKategoriFiltre, lstNotlar, lblNotSayisi,
                lblBaslik, txtBaslik, lblKategori, cmbKategori,
                lblIcerik, rtbIcerik, lblTarihler,
                btnYeni, btnKaydet, btnSil, btnDisaAktar, lblDurum
            });
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            NotlariDisktenYukle(false);
        }

        private void NotlariDisktenYukle(bool kullaniciIstegi)
        {
            notlar = depo.Yukle(out string? uyariMesaji, out bool dosyaBozukMu);
            FormuTemizle();
            ListeyiGuncelle();

            if (dosyaBozukMu && !string.IsNullOrEmpty(uyariMesaji))
            {
                DurumGuncelle("Uyarý: " + uyariMesaji, Color.DarkRed);
                MessageBox.Show(uyariMesaji, "Dosya Hatasý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (!string.IsNullOrEmpty(uyariMesaji))
            {
                DurumGuncelle("Durum: " + uyariMesaji, Color.DarkOrange);
                if (kullaniciIstegi)
                {
                    MessageBox.Show(uyariMesaji, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                DurumGuncelle($"Durum: {notlar.Count} not JSON dosyasýndan yüklendi.", Color.DarkGreen);
            }
        }

        private bool NotlariDiskeKaydet(bool bildirimGoster)
        {
            try
            {
                depo.Kaydet(notlar);
                if (bildirimGoster)
                {
                    DurumGuncelle("Durum: Tüm notlar JSON dosyasýna kaydedildi.", Color.DarkGreen);
                    MessageBox.Show($"Notlar baþarýyla kaydedildi:\n{depo.DosyaYolu}", "Kayýt Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return true;
            }
            catch (Exception ex)
            {
                DurumGuncelle("Kayýt hatasý: " + ex.Message, Color.DarkRed);
                MessageBox.Show("Notlar JSON dosyasýna kaydedilirken hata oluþtu:\n" + ex.Message, "Kayýt Hatasý", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ListeyiGuncelle()
        {
            Not? aktif = seciliNot;
            string aramaMetni = txtArama.Text.Trim();
            string seciliFiltre = cmbKategoriFiltre.SelectedItem?.ToString() ?? "Tümü";

            IEnumerable<Not> filtrelenenler = notlar;

            if (seciliFiltre != "Tümü")
            {
                filtrelenenler = filtrelenenler.Where(n => n.Kategori.Equals(seciliFiltre, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(aramaMetni))
            {
                filtrelenenler = filtrelenenler.Where(n =>
                    n.Baslik.Contains(aramaMetni, StringComparison.OrdinalIgnoreCase) ||
                    n.Icerik.Contains(aramaMetni, StringComparison.OrdinalIgnoreCase));
            }

            List<Not> siraliListe = filtrelenenler.OrderByDescending(x => x.DuzenlemeTarihi).ToList();

            lstNotlar.SelectedIndexChanged -= LstNotlar_SelectedIndexChanged;
            lstNotlar.Items.Clear();

            foreach (Not n in siraliListe)
            {
                lstNotlar.Items.Add(n);
            }

            if (aktif != null && lstNotlar.Items.Contains(aktif))
            {
                lstNotlar.SelectedItem = aktif;
            }

            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
            lblNotSayisi.Text = $"Gösterilen / Toplam not: {siraliListe.Count} / {notlar.Count}";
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

            bool yeniEklendi = seciliNot == null;

            if (yeniEklendi)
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
            }
            else
            {
                seciliNot!.Baslik = baslik;
                seciliNot.Icerik = icerik;
                seciliNot.Kategori = kategori;
                seciliNot.DuzenlemeTarihi = DateTime.Now;
            }

            lblTarihler.Text = $"Oluþturma: {seciliNot!.OlusturmaTarihi:dd.MM.yyyy HH:mm}  |  Son Düzenleme: {seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            ListeyiGuncelle();

            if (NotlariDiskeKaydet(false))
            {
                DurumGuncelle(
                    yeniEklendi
                        ? $"Durum: '{baslik}' eklendi ve JSON dosyasýna otomatik kaydedildi."
                        : $"Durum: '{baslik}' güncellendi ve JSON dosyasýna otomatik kaydedildi.",
                    Color.DarkGreen
                );
            }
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

                if (NotlariDiskeKaydet(false))
                {
                    DurumGuncelle($"Durum: '{silinenAd}' silindi ve JSON dosyasý güncellendi.", Color.DarkOrange);
                }
            }
        }

        private void BtnDisaAktar_Click(object? sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Dýþa aktarmak için önce listeden bir not seçin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string guvenliDosyaAdi = string.Join("_", seciliNot.Baslik.Split(Path.GetInvalidFileNameChars()));

            using SaveFileDialog sfd = new SaveFileDialog()
            {
                Title = "Notu Düz Metin (.txt) Olarak Dýþa Aktar",
                Filter = "Metin Dosyasý (*.txt)|*.txt",
                FileName = $"{guvenliDosyaAdi}.txt"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    depo.MetinOlarakDisaAktar(seciliNot, sfd.FileName);
                    DurumGuncelle($"Durum: '{seciliNot.Baslik}' .txt olarak dýþa aktarýldý.", Color.DarkGreen);
                    MessageBox.Show($"Not baþarýyla dýþa aktarýldý:\n{sfd.FileName}", "Dýþa Aktarma Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    DurumGuncelle("Dýþa aktarma hatasý: " + ex.Message, Color.DarkRed);
                    MessageBox.Show("Dosya dýþa aktarýlýrken hata oluþtu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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