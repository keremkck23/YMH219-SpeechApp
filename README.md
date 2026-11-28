# YMH219 — Speech-to-Text ve Text-to-Speech Uygulaması

**Nesne Tabanlı Programlama (YMH219) — 6. Ödev**

Ses ve metin arasında çift yönlü dönüşüm yapan, **C# / .NET Windows Forms** tabanlı masaüstü uygulamasıdır. Kullanıcı yazdığı veya `.txt` dosyasından yüklediği metni sesli olarak okutabilir; aynı zamanda mikrofon üzerinden alınan konuşmayı metne dönüştürerek zaman damgasıyla listeleyebilir ve dışa aktarabilir.

---

## Projenin Amacı

- Windows Forms olay (event) yönetimi ve kullanıcı arayüzü kontrollerini nesne tabanlı mimariyle uygulamak,
- `System.Speech` API (`SpeechSynthesizer` ve `SpeechRecognitionEngine`) ile çift yönlü ses-metin dönüşümü gerçekleştirmek,
- `IDisposable` arayüzü ve `try/catch` bloklarıyla güvenli kaynak yönetimi ve kullanıcı dostu hata kontrolü sağlamak,
- Aktif işlem durumunu (Hazır, Okuyor, Duraklatıldı, Dinliyor, Hata) arayüzde anlık ve anlaşılır biçimde göstermek.

---

## Özellikler

### Text-to-Speech (Metinden Sese)
- `RichTextBox` içerisindeki metni sesli okutma
- **Başlat**, **Duraklat / Devam Et**, **Durdur** ve **Temizle** kontrolleri
- Sistemde yüklü sesler arasından **ses seçimi**
- **Okuma hızı** (`-10` ile `+10`) ve **ses seviyesi** (`%0` – `%100`) ayarı
- Anlık okuma ilerleme çubuğu, okunan kelime göstergesi ve karakter/kelime sayacı
- `.txt` dosyasından metin yükleme ve mevcut metni UTF-8 `.txt` dosyasına kaydetme

### Speech-to-Text (Sesten Metne)
- Mikrofon üzerinden alınan konuşmayı gerçek zamanlı olarak metin alanına aktarma
- Sistemde yüklü konuşma tanıma motorunu seçme ve canlı mikrofon seviyesi göstergesi
- Tanınan ifadeleri **saat (zaman damgası)** ve **güven yüzdesi** ile `ListView` üzerinde listeleme
- Dönüştürülen metni veya zaman damgalı kayıt geçmişini `.txt` dosyasına kaydetme
- Tanınan metni tek tıkla **Metinden Sese (TTS)** sekmesine aktarma
- Mikrofon veya konuşma tanıma servisine erişilemediğinde açıklayıcı ve yönlendirici hata mesajları

---

## Kullanılan Teknolojiler ve Mimari

- **Dil:** C# (.NET 10, `net10.0-windows`)
- **Arayüz:** Windows Forms (WinForms)
- **Konuşma Kütüphanesi:** `System.Speech` (`System.Speech.Synthesis`, `System.Speech.Recognition`)
- **Mimari Yapı:**
  - `Models/` — `SpeechOperationState`, `VoiceOption`, `RecognitionEntry`
  - `Services/` — `ITextToSpeechService`, `TextToSpeechService`, `ISpeechToTextService`, `SpeechToTextService`, `TextFileService`
  - `UI/` — `MainForm` (`MainForm.cs`, `MainForm.Designer.cs`, `MainForm.Tts.cs`, `MainForm.Stt.cs`)

---

## Kurulum ve Çalıştırma Adımları

### Gereksinimler
- Windows 10 veya Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022 / 2026 — .NET Desktop Development iş yükü)
- Speech-to-Text özelliği için aktif bir mikrofon ve Windows Ayarları > Zaman ve Dil > Konuşma altında yüklü bir konuşma tanıma dil paketi

### Çalıştırma
```bash
git clone https://github.com/keremkck23/YMH219-SpeechApp.git
cd YMH219-SpeechApp
dotnet restore
dotnet build
dotnet run --project src/YMH219.SpeechApp/YMH219.SpeechApp.csproj
```

Alternatif olarak `YMH219-SpeechApp.sln` dosyasını Visual Studio ile açıp **F5** tuşuna basarak uygulamayı başlatabilirsiniz.

---

## Ekran Görüntüleri

### 1. Metinden Sese (Text-to-Speech) Ekranı
![Text-to-Speech Ekran Görüntüsü](docs/screenshots/tts-view.png)

### 2. Sesten Metne (Speech-to-Text) ve Zaman Damgalı Kayıtlar Ekranı
![Speech-to-Text Ekran Görüntüsü](docs/screenshots/stt-view.png)
