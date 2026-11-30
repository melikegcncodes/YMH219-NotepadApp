# Melike’nin Not Defteri

C# ve Windows Forms ile geliştirilmiş bir not yönetimi uygulamasıdır.
Notlar XML dosyasında saklanır ve uygulama açıldığında otomatik yüklenir.

## Derlenmiş Release sürümü

**v1.0.0 · Windows · AnyCPU**: [Derlenmiş Release ZIP’ini indir](https://github.com/melikegcncodes/YMH219-NotepadApp/releases/download/v1.0.0/YMH219-NotepadApp-Release-Windows-AnyCPU.zip).

1. ZIP dosyasının tamamını bir klasöre çıkarın.
2. İçindeki `NotepadApp.exe` dosyasını çalıştırın.
3. EXE ile birlikte gelen `.config`, DLL ve varsa `Models` klasörünü aynı dosya düzeninde tutun.

Gereksinimler: Windows ve **.NET Framework 4.7.2** veya uyumlu daha yeni sürümü. Hazır paketi çalıştırmak için Visual Studio kurulumu gerekmez.

[Sürüm ayrıntıları ve SHA-256 doğrulama dosyası](https://github.com/melikegcncodes/YMH219-NotepadApp/releases/tag/v1.0.0).

## Kullanılan teknolojiler ve bağımlılıklar

- C#
- Windows Forms
- .NET Framework 4.7.2
- Visual Studio
- System.IO
- System.Xml.Serialization

Gerekli kütüphaneler .NET Framework ile birlikte gelir.

## Kurulum ve çalıştırma

1. Depoyu indir veya klonla.
2. Windows üzerinde Visual Studio ile NotepadApp.slnx dosyasını aç.
3. .NET masaüstü geliştirme iş yükünün ve .NET Framework 4.7.2
   geliştirme araçlarının kurulu olduğundan emin ol.
4. Visual Studio'daki Start düğmesine bas.

## Kullanım ve temel özellikler

- Yeni Not, yeni bir not yazmak için alanları temizler.
- Notu Kaydet, yeni not ekler veya seçili notu günceller.
- Soldaki listeden seçilen notun başlığı ve içeriği gösterilir.
- Notu Sil, onay alarak seçili notu siler.
- Dosyadan Yükle, XML dosyasındaki notları yeniden yükler.
- TXT Olarak Kaydet, editördeki notu metin dosyasına aktarır.
- Oluşturma ve düzenleme tarihleri gösterilir.
- Kaydedilmemiş değişiklikler bırakılırken kullanıcıdan onay alınır.
- Eksik, bozuk veya erişilemeyen dosyalar için hata yönetimi bulunur.

## Kod düzeni ve veri saklama

Not sınıfı başlık, içerik ve tarih bilgilerini tutar.
Form1 içinde `List<Not>` kullanılır.
NotDeposu sınıfı XML okuma ve yazma işlemlerini yönetir.

Notlar şu dosyada saklanır.

%LOCALAPPDATA%\YMH219-NotepadApp\notlar.xml

Not kaydetme ve silme işlemleri XML dosyasını günceller.
Yazma işlemi önce geçici dosyada tamamlanır, ardından kayıt dosyası değiştirilir.

## Ekran görüntüleri

![Not listesi ve tarih bilgileri](docs/notlar.png)

![TXT dosyasına aktarma sonucu](docs/txt-aktarim.png)

## Kullanım notları ve sınırlamalar

- Uygulama Windows üzerinde çalışır.
- Notlar Windows kullanıcı profilinde yerel olarak saklanır.
- Düzenlenen not, Notu Kaydet düğmesiyle kaydedilir.
- Bozuk XML dosyası için hata mesajı gösterilir.
  Dosya düzeltildikten sonra Dosyadan Yükle ile yeniden okunabilir.

## Öğrenci bilgileri

- Ad soyad — Melike Gücin
- Öğrenci numarası — 240541081
