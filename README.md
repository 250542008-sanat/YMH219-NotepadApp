# YMH219-NotepadApp

Kısa Açıklama: C# Windows Forms, dosya işlemleri (`System.IO`) ve JSON serileştirme (`System.Text.Json`) kullanılarak geliştirilmiş; notları kalıcı olarak saklayan, kategori ve anahtar kelimeye göre filtreleyen ve `.txt` biçiminde dışa aktarabilen masaüstü not defteri uygulaması.

## Kullanılan Teknolojiler

- C# / .NET 9.0 Windows Forms
- `System.IO` (`File`, `StreamWriter`, `Path`)
- `System.Text.Json` (yerleşik JSON serileştirme; harici NuGet paketi gerektirmez)

## Kurulum ve Çalıştırma Adımları

1. Depoyu yerel bilgisayarınıza klonlayın:
   `git clone https://github.com/250542008-sanat/YMH219-NotepadApp.git`
2. Proje klasöründeki `NTp-NotepadeApp.csproj` dosyasını Visual Studio ile açın.
3. Projeyi derleyip çalıştırın (`F5`).
4. İlk çalıştırmada kayıt dosyası (`notlar.json`) yoksa otomatik olarak yeni bir not defteri başlatılır; eklenen, güncellenen veya silinen her not diske otomatik kaydedilir ve sonraki açılışta geri yüklenir.

## Uygulamanın Temel Özellikleri

- **Not Yönetimi (CRUD):** `Not` sınıfı ve `List<Not>` koleksiyonu üzerinden başlık, içerik ve kategori bilgisiyle not ekleme, listeleme, düzenleme ve silme.
- **Tarih Takibi:** Her not için oluşturma ve son düzenleme tarihlerinin otomatik kaydedilmesi ve güncellenmesi.
- **JSON Serileştirme ve Kalıcılık:** `NotDeposu` sınıfı ile notların UTF-8 kodlamalı `notlar.json` dosyasına otomatik kaydedilmesi ve uygulama açılışında geri yüklenmesi.
- **Hata Yönetimi:** Kayıt dosyasının bulunmadığı veya bozulduğu (`JsonException`) durumlarda uygulamanın çökmeden kullanıcıyı uyarması ve bozuk dosyayı yedekleyerek temiz liste açması.
- **Düz Metin (`.txt`) Dışa Aktarma:** Seçili notun `StreamWriter` kullanılarak başlık, kategori ve tarih bilgileriyle birlikte `.txt` dosyası olarak kaydedilmesi.
- **Anlık Arama ve Kategori Filtreleme:** Başlık/içerik metnine ve kategoriye göre dinamik listeleme.

## Ekran Görüntüleri

<img width="1470" height="956" alt="Ekran Resmi 2026-11-26 22 12 38" src="https://github.com/user-attachments/assets/0ff23661-69f6-4f13-9db0-7febf6032077" />
<img width="1470" height="956" alt="Ekran Resmi 2026-11-26 22 12 49" src="https://github.com/user-attachments/assets/1de0dcfd-52c9-4e35-9ddd-9c78a5a492ba" />


## Bilinen Sınırlamalar / Geliştirme Notları

- Notlar çalışma dizinindeki tek bir yerel `notlar.json` dosyasında saklanır; bulut eşitlemesi bulunmamaktadır.
- `RichTextBox` alanı düz metin içeriğiyle çalışmaktadır; gelişmiş yazı tipi veya renk biçimlendirmesi JSON yapısına dahil edilmemiştir.

## Geliştirici

Ad-Soyad: Mustafa Şahingöz  
Öğrenci Numarası: 250542008
