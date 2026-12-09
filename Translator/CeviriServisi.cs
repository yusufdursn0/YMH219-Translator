using System.Net;
using System.Text.Json;

namespace Translator
{
    /// <summary>
    /// MyMemory ceviri API'si ile konusan sinif. Anahtar gerektirmez.
    /// Ornek istek: https://api.mymemory.translated.net/get?q=merhaba&amp;langpair=tr|en
    /// </summary>
    public class CeviriServisi
    {
        public const int MaksimumKarakter = 500;   // MyMemory tek istekte en fazla 500 karakter kabul ediyor
        private const string ApiAdresi = "https://api.mymemory.translated.net/get";

        // HttpClient her istekte yeniden olusturulmamali, tek nesne kullaniyoruz
        private static readonly HttpClient istemci = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal)
        {
            // girdi kontrolleri
            metin = (metin ?? "").Trim();
            if (metin == "")
                throw new ArgumentException("Cevrilecek metin bos olamaz.");
            if (metin.Length > MaksimumKarakter)
                throw new ArgumentException("Metin en fazla " + MaksimumKarakter + " karakter olabilir.");
            if (kaynak == null || hedef == null)
                throw new ArgumentException("Kaynak ve hedef dil secilmelidir.");
            if (kaynak.Kod == hedef.Kod)
                throw new ArgumentException("Kaynak ve hedef dil ayni olamaz.");

            string adres = ApiAdresi + "?q=" + Uri.EscapeDataString(metin) +
                           "&langpair=" + kaynak.Kod + "|" + hedef.Kod;

            string json;
            try
            {
                using (HttpResponseMessage cevap = await istemci.GetAsync(adres, iptal))
                {
                    if (!cevap.IsSuccessStatusCode)
                        throw new CeviriHatasi("Ceviri servisi hata dondu: " + (int)cevap.StatusCode + " " + cevap.ReasonPhrase);

                    json = await cevap.Content.ReadAsStringAsync(iptal);
                }
            }
            catch (HttpRequestException ex)
            {
                throw new CeviriHatasi("Ceviri servisine baglanilamadi. Internet baglantinizi kontrol edin.", ex);
            }
            catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
            {
                // kullanici iptal etmediyse timeout olmustur
                throw new CeviriHatasi("Ceviri servisi zamaninda cevap vermedi (zaman asimi).", ex);
            }

            string ceviri;
            double benzerlik;
            CevabiCozumle(json, out ceviri, out benzerlik);

            return new CeviriSonucu
            {
                KaynakDil = kaynak,
                HedefDil = hedef,
                KaynakMetin = metin,
                CevrilmisMetin = ceviri,
                Benzerlik = benzerlik,
                Tarih = DateTime.Now
            };
        }

        /// <summary>
        /// Servisten gelen JSON'u cozer.
        /// {"responseData":{"translatedText":"...","match":0.98},"quotaFinished":false,"responseDetails":"","responseStatus":200}
        /// </summary>
        private static void CevabiCozumle(string json, out string ceviri, out double benzerlik)
        {
            try
            {
                using (JsonDocument belge = JsonDocument.Parse(json))
                {
                    JsonElement kok = belge.RootElement;

                    // responseStatus bazen sayi (200) bazen metin ("403") olarak geliyor
                    int durum = 0;
                    JsonElement durumEl = kok.GetProperty("responseStatus");
                    if (durumEl.ValueKind == JsonValueKind.Number)
                        durum = durumEl.GetInt32();
                    else
                        int.TryParse(durumEl.GetString(), out durum);

                    if (kok.TryGetProperty("quotaFinished", out JsonElement kota) && kota.ValueKind == JsonValueKind.True)
                        throw new CeviriHatasi("Gunluk ucretsiz ceviri kotasi doldu. Daha sonra tekrar deneyin.");

                    if (durum != 200)
                    {
                        string detay = "";
                        if (kok.TryGetProperty("responseDetails", out JsonElement detayEl) && detayEl.ValueKind == JsonValueKind.String)
                            detay = detayEl.GetString();
                        throw new CeviriHatasi("Ceviri yapilamadi (" + durum + "): " + detay);
                    }

                    JsonElement veri = kok.GetProperty("responseData");
                    ceviri = WebUtility.HtmlDecode(veri.GetProperty("translatedText").GetString() ?? "");

                    benzerlik = 0;
                    if (veri.TryGetProperty("match", out JsonElement match) && match.ValueKind == JsonValueKind.Number)
                        benzerlik = match.GetDouble();
                }
            }
            catch (JsonException ex)
            {
                throw new CeviriHatasi("Servisten gelen cevap okunamadi.", ex);
            }
            catch (KeyNotFoundException ex)
            {
                throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi.", ex);
            }
            catch (InvalidOperationException ex)
            {
                throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi.", ex);
            }

            if (ceviri.Trim() == "")
                throw new CeviriHatasi("Servis bos bir ceviri dondurdu.");
        }
    }
}
