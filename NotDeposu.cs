
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace NTp_NotepadeApp
{
    public class NotDeposu
    {
        public string DosyaYolu { get; }

        private readonly JsonSerializerOptions jsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public NotDeposu(string dosyaAdi = "notlar.json")
        {
            DosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dosyaAdi);
        }

        // Not listesini JSON dosyasına serileştirip kaydeder
        public void Kaydet(List<Not> notlar)
        {
            string json = JsonSerializer.Serialize(notlar, jsonAyarlari);
            File.WriteAllText(DosyaYolu, json, Encoding.UTF8);
        }

        // JSON dosyasından notları yükler; eksik veya bozuk dosya durumlarını yönetir
        public List<Not> Yukle(out string? uyariMesaji, out bool dosyaBozukMu)
        {
            uyariMesaji = null;
            dosyaBozukMu = false;

            if (!File.Exists(DosyaYolu))
            {
                uyariMesaji = "Kayıt dosyası bulunamadı, yeni not defteri oluşturuldu.";
                return new List<Not>();
            }

            try
            {
                string json = File.ReadAllText(DosyaYolu, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Not>();
                }

                List<Not>? yuklenenler = JsonSerializer.Deserialize<List<Not>>(json, jsonAyarlari);
                return yuklenenler ?? new List<Not>();
            }
            catch (JsonException)
            {
                dosyaBozukMu = true;
                string yedekYol = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    $"notlar_bozuk_{DateTime.Now:yyyyMMdd_HHmmss}.json"
                );

                try
                {
                    File.Copy(DosyaYolu, yedekYol, true);
                    uyariMesaji = $"Kayıt dosyası bozuk olduğu için okunamadı. Bozuk dosya yedeklendi ({Path.GetFileName(yedekYol)}) ve temiz liste açıldı.";
                }
                catch
                {
                    uyariMesaji = "Kayıt dosyası bozuk olduğu için okunamadı. Boş liste ile devam ediliyor.";
                }

                return new List<Not>();
            }
            catch (Exception ex)
            {
                dosyaBozukMu = true;
                uyariMesaji = "Dosya okuma hatası: " + ex.Message;
                return new List<Not>();
            }
        }

        // Seçili notu StreamWriter kullanarak düz metin (.txt) olarak dışa aktarır
        public void MetinOlarakDisaAktar(Not not, string hedefDosyaYolu)
        {
            using StreamWriter yazici = new StreamWriter(hedefDosyaYolu, false, Encoding.UTF8);
            yazici.WriteLine($"Başlık: {not.Baslik}");
            yazici.WriteLine($"Kategori: {not.Kategori}");
            yazici.WriteLine($"Oluşturma Tarihi: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
            yazici.WriteLine($"Son Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
            yazici.WriteLine(new string('-', 45));
            yazici.WriteLine(not.Icerik);
        }
    }
}
