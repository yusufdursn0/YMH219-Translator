# YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması (API)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.
Kullanıcının girdiği metni bir çeviri web servisine (API) göndererek seçilen dile çeviren Windows Forms uygulamasıdır.
İstek `HttpClient` ile **asenkron** (`async/await`) gönderilir, bu yüzden çeviri sürerken arayüz donmaz.
Servisten dönen JSON cevabı **System.Text.Json** ile çözülür.

## Kullanılan Teknolojiler

- C# / .NET 10 (net10.0-windows), Windows Forms
- `System.Net.Http.HttpClient`: web API çağrısı
- `async/await`, `CancellationTokenSource`: arayüzü bloklamadan istek ve iptal
- `System.Text.Json` (`JsonDocument`): JSON cevabını çözümleme
- Harici NuGet paketi kullanılmamıştır.

### Kullanılan API

**MyMemory Translation API** (ücretsiz, anahtarsız): `https://api.mymemory.translated.net/get?q=METIN&langpair=tr|en`

Anahtar gerektirmediği için repoda gizli bilgi (API anahtarı) bulunmamaktadır.
Anahtarsız kullanımda tek istekte en fazla 500 karakter ve günlük bir kota sınırı vardır.

Örnek cevap:

```json
{
  "responseData": { "translatedText": "I like to read books.", "match": 1 },
  "quotaFinished": false,
  "responseDetails": "",
  "responseStatus": 200
}
```

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/yusufdursn0/YMH219-Translator.git`
2. `YMH219-Translator.sln` dosyasını Visual Studio ile açın.
3. `F5` ile çalıştırın (internet bağlantısı gerekir).

Komut satırından: `dotnet run --project Translator`

## Temel Özellikler

- Kaynak ve hedef dili **hazır dil listesinden** seçme (Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Japonca, Çince).
- Metni girip **Çevir** butonu veya `Ctrl+Enter` ile çevirme.
- İstek sürerken arayüz donmaz; durum çubuğunda ilerleme göstergesi çıkar, **İptal** butonu ile istek iptal edilebilir.
- Dilleri ve metinleri yer değiştirme (**Değiştir** butonu).
- Çeviriyi panoya kopyalama, karakter sayacı (en fazla 500).
- **Çeviri geçmişi:** yapılan çeviriler listelenir, çift tıklanınca tekrar yüklenir.
- Geçmişi **.txt dosyasına kaydetme** ve geçmişi temizleme.

### Hata yönetimi

| Durum | Davranış |
|-------|----------|
| İnternet yok / sunucuya ulaşılamıyor | "Çeviri servisine bağlanılamadı" mesajı, uygulama kapanmaz |
| Servis 15 saniyede cevap vermedi | Zaman aşımı mesajı |
| Servis hata kodu döndü / kota doldu | Servisin verdiği açıklamayla birlikte hata mesajı |
| Cevap JSON'u bozuk veya beklenmeyen biçimde | "Servisten gelen cevap okunamadı" mesajı |
| Metin boş, 500 karakterden uzun, kaynak ve hedef dil aynı | Uyarı mesajı, istek gönderilmez |

Servis hataları `CeviriHatasi` adlı özel bir exception sınıfıyla forma iletilir.

## Sınıf Yapısı

| Sınıf | Görevi |
|-------|--------|
| `CeviriServisi` | API'ye istek atma, girdi kontrolü, JSON çözümleme, hataları `CeviriHatasi`'na çevirme |
| `CeviriSonucu` | Tek bir çevirinin bilgisi (diller, metinler, benzerlik oranı, tarih) |
| `CeviriGecmisi` | Çeviri listesini tutma ve .txt dosyasına kaydetme |
| `Dil` | Dil kodu ve adı, hazır dil listesi |
| `CeviriHatasi` | Kullanıcıya gösterilecek ağ/servis hataları |
| `MainForm` | Arayüz ve buton olayları |

## Ekran Görüntüleri

**Çeviri ve çeviri geçmişi**

![Çeviri](screenshots/ceviri.png)

**İnternet bağlantısı yokken alınan hata mesajı**

![Bağlantı hatası](screenshots/baglanti-hatasi.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- MyMemory ücretsiz kullanımda günlük kota sınırı vardır, kota dolunca çeviri yapılamaz.
- Bazı çeviriler MyMemory'nin kullanıcı katkılı hafızasından geldiği için hatalı olabilir; durum çubuğunda gösterilen benzerlik oranı bunu yorumlamaya yardımcı olur.
- Tek istekte en fazla 500 karakter çevrilebilir.
- Çeviri geçmişi uygulama kapanınca silinir; kalıcı olması için .txt olarak kaydedilmelidir.
- Çevrilen metni sesli okutma eklenmedi.

## Öğrenci

- **Ad Soyad:** Yusuf Dursun
- **Öğrenci No:** 230541104
