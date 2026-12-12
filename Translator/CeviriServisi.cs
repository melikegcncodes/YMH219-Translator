using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Translator
{
    public sealed class CeviriHatasi : Exception
    {
        public CeviriHatasi(string mesaj, Exception neden = null)
            : base(mesaj, neden) { }
    }

    public sealed class CeviriServisi
    {
        private static readonly HttpClient ortakIstemci = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };
        private readonly HttpClient istemci;

        public CeviriServisi() : this(ortakIstemci) { }

        internal CeviriServisi(HttpClient istemci)
        {
            this.istemci = istemci ?? throw new ArgumentNullException(nameof(istemci));
        }

        public async Task<string> CevirAsync(string metin, string kaynakDil,
            string hedefDil, CancellationToken iptal)
        {
            metin = (metin ?? "").Trim();
            if (metin.Length == 0)
                throw new CeviriHatasi("Lütfen çevrilecek bir metin yaz.");
            if (Encoding.UTF8.GetByteCount(metin) > 500)
                throw new CeviriHatasi("Metin çok uzun. Daha kısa bir metin kullan; servis sınırı 500 UTF-8 bayttır.");
            if (string.IsNullOrWhiteSpace(kaynakDil) || string.IsNullOrWhiteSpace(hedefDil))
                throw new CeviriHatasi("Kaynak ve hedef dili seç.");
            if (kaynakDil == hedefDil)
                throw new CeviriHatasi("Kaynak ve hedef dil farklı olmalı.");
            iptal.ThrowIfCancellationRequested();

            string adres = "https://api.mymemory.translated.net/get?q="
                + Uri.EscapeDataString(metin)
                + "&langpair=" + Uri.EscapeDataString(kaynakDil + "|" + hedefDil);
            try
            {
                using (HttpResponseMessage yanit = await istemci.GetAsync(adres, iptal).ConfigureAwait(false))
                {
                    if ((int)yanit.StatusCode == 429)
                        throw new CeviriHatasi("Servisin kullanım sınırına ulaşıldı. Daha sonra tekrar dene.");
                    if (!yanit.IsSuccessStatusCode)
                        throw new CeviriHatasi("Çeviri servisi şu anda isteği tamamlayamıyor. Daha sonra tekrar dene.");
                    string json = await yanit.Content.ReadAsStringAsync().ConfigureAwait(false);
                    using (JsonDocument belge = JsonDocument.Parse(json))
                    {
                        JsonElement kok = belge.RootElement;
                        if (kok.ValueKind != JsonValueKind.Object)
                            throw new CeviriHatasi("Servisten beklenen çeviri cevabı alınamadı.");
                        JsonElement durum;
                        if (!kok.TryGetProperty("responseStatus", out durum))
                            throw new CeviriHatasi("Servisten beklenen çeviri cevabı alınamadı.");
                        if (durum.ToString() != "200")
                            throw new CeviriHatasi("Servis çeviriyi tamamlayamadı. Dil seçimini veya kullanım sınırını kontrol et.");
                        JsonElement veri, sonuc;
                        if (!kok.TryGetProperty("responseData", out veri)
                            || veri.ValueKind != JsonValueKind.Object
                            || !veri.TryGetProperty("translatedText", out sonuc)
                            || sonuc.ValueKind != JsonValueKind.String
                            || string.IsNullOrWhiteSpace(sonuc.GetString()))
                            throw new CeviriHatasi("Servis boş veya geçersiz bir çeviri döndürdü.");
                        return WebUtility.HtmlDecode(sonuc.GetString());
                    }
                }
            }
            catch (OperationCanceledException hata)
            {
                if (iptal.IsCancellationRequested) throw;
                throw new CeviriHatasi("İstek zaman aşımına uğradı. Bağlantını kontrol edip yeniden dene.", hata);
            }
            catch (HttpRequestException hata)
            {
                throw new CeviriHatasi("Servise bağlanılamadı. İnternet bağlantını kontrol edip yeniden dene.", hata);
            }
            catch (JsonException hata)
            {
                throw new CeviriHatasi("Servisten okunabilir bir çeviri cevabı alınamadı. Daha sonra tekrar dene.", hata);
            }
        }
    }
}
