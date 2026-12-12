using System;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Translator.Kontroller
{
    internal static class Program
    {
        private const string GecerliJson = "{\"responseStatus\":200,\"responseData\":{\"translatedText\":\"Merhaba &amp; dünya\"}}";
        private static int gecen;

        private static void Main(string[] args)
        {
            Console.OutputEncoding = new UTF8Encoding(false);
            try
            {
                KontrolleriCalistir(Array.IndexOf(args, "--canli") >= 0).GetAwaiter().GetResult();
                Console.WriteLine("TOPLAM BASARILI: " + gecen);
            }
            catch (Exception hata)
            {
                Console.WriteLine("BASARISIZ: " + hata);
                Environment.ExitCode = 1;
            }
        }

        private static void Dogrula(bool kosul, string ad)
        {
            if (!kosul) throw new Exception(ad);
            gecen++;
            Console.WriteLine("GECTI: " + ad);
        }

        private static HttpResponseMessage Yanit(string json, HttpStatusCode durum = HttpStatusCode.OK)
        {
            return new HttpResponseMessage(durum)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        }

        private static async Task HataBekle(CeviriServisi servis, string metin,
            string kaynak, string hedef, string beklenen)
        {
            try { await servis.CevirAsync(metin, kaynak, hedef, CancellationToken.None); }
            catch (CeviriHatasi hata)
            {
                Dogrula(hata.Message.Contains(beklenen), "Uyari: " + beklenen);
                return;
            }
            throw new Exception("Beklenen hata olusmadi: " + beklenen);
        }

        private static async Task KontrolleriCalistir(bool canli)
        {
            var sahte = new SahteHandler((r, c) => Task.FromResult(Yanit(GecerliJson)));
            var servis = new CeviriServisi(new HttpClient(sahte));
            string sonuc = await servis.CevirAsync("Merhaba & dünya?", "tr", "en", CancellationToken.None);
            Dogrula(sonuc == "Merhaba & dünya", "Unicode ve HTML karakterleri");
            Dogrula(sahte.SonAdres.Contains("q=" + Uri.EscapeDataString("Merhaba & dünya?"))
                && sahte.SonAdres.Contains("langpair=tr%7Cen"), "URL parametreleri kodlaniyor");

            int oncekiIstek = sahte.IstekSayisi;
            await HataBekle(servis, "  ", "tr", "en", "metin yaz");
            await HataBekle(servis, "abc", null, "en", "dili seç");
            await HataBekle(servis, "abc", "tr", "tr", "farklı");
            await HataBekle(servis, new string('ş', 251), "tr", "en", "500 UTF-8");
            Dogrula(sahte.IstekSayisi == oncekiIstek, "Gecersiz girdi API'ye gonderilmiyor");
            await servis.CevirAsync(new string('a', 500), "tr", "en", CancellationToken.None);
            Dogrula(sahte.IstekSayisi == oncekiIstek + 1, "Tam 500 bayt kabul ediliyor");

            var baglantiHatasi = new CeviriServisi(new HttpClient(new SahteHandler(
                (r, c) => Task.FromException<HttpResponseMessage>(new HttpRequestException("Test")))));
            await HataBekle(baglantiHatasi, "abc", "tr", "en", "İnternet");
            var zamanAsimi = new CeviriServisi(new HttpClient(new SahteHandler(
                (r, c) => Task.FromException<HttpResponseMessage>(new TaskCanceledException()))));
            await HataBekle(zamanAsimi, "abc", "tr", "en", "zaman aşımına");

            foreach (HttpStatusCode durum in new[] { (HttpStatusCode)429, HttpStatusCode.InternalServerError })
            {
                var s = new CeviriServisi(new HttpClient(new SahteHandler(
                    (r, c) => Task.FromResult(Yanit("{}", durum)))));
                await HataBekle(s, "abc", "tr", "en", (int)durum == 429 ? "kullanım sınırına" : "tamamlayamıyor");
            }
            foreach (string json in new[]
            {
                "not json", "[]", "{}", "{\"responseStatus\":403}",
                "{\"responseStatus\":200,\"responseData\":{\"translatedText\":\"\"}}",
                "{\"responseStatus\":200,\"responseData\":null}"
            })
            {
                var s = new CeviriServisi(new HttpClient(new SahteHandler(
                    (r, c) => Task.FromResult(Yanit(json)))));
                try
                {
                    await s.CevirAsync("abc", "tr", "en", CancellationToken.None);
                    throw new Exception("Gecersiz yanit kabul edildi");
                }
                catch (CeviriHatasi) { Dogrula(true, "Gecersiz servis cevabi yonetiliyor"); }
            }
            using (var iptal = new CancellationTokenSource())
            {
                iptal.Cancel();
                try
                {
                    await servis.CevirAsync("abc", "tr", "en", iptal.Token);
                    throw new Exception("Iptal edilmedi");
                }
                catch (OperationCanceledException) { Dogrula(true, "Onceden iptal edilen istek korunuyor"); }
            }
            var gecit = new TaskCompletionSource<HttpResponseMessage>();
            var bekleyenServis = new CeviriServisi(new HttpClient(new SahteHandler((r, c) => gecit.Task)));
            var bekleyen = bekleyenServis.CevirAsync("abc", "tr", "en", CancellationToken.None);
            Dogrula(!bekleyen.IsCompleted, "HTTP beklerken cagiran akisi durdurmuyor");
            gecit.SetResult(Yanit(GecerliJson));
            Dogrula(await bekleyen == "Merhaba & dünya", "Asenkron istek tamamlaniyor");
            using (var iptal = new CancellationTokenSource())
            {
                var s = new CeviriServisi(new HttpClient(new SahteHandler(async (r, c) =>
                {
                    await Task.Delay(Timeout.Infinite, c);
                    return Yanit(GecerliJson);
                })));
                var istek = s.CevirAsync("abc", "tr", "en", iptal.Token);
                iptal.Cancel();
                try { await istek; throw new Exception("Bekleyen istek iptal edilmedi"); }
                catch (OperationCanceledException) { Dogrula(true, "Bekleyen istek iptal ediliyor"); }
            }

            // Ana internet baglantisini kapatmadan gercek bir baglanti hatasi olustur.
            var dinleyici = new TcpListener(IPAddress.Loopback, 0);
            dinleyici.Start();
            int bosPort = ((IPEndPoint)dinleyici.LocalEndpoint).Port;
            dinleyici.Stop();
            using (var handler = new HttpClientHandler
            {
                UseProxy = true,
                Proxy = new WebProxy("http://127.0.0.1:" + bosPort)
            })
            using (var istemci = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(5) })
                await HataBekle(new CeviriServisi(istemci), "Hello", "en", "tr", "İnternet");

            if (!canli) return;
            foreach (string[] ornek in new[]
            {
                new[] { "Merhaba", "tr", "en" },
                new[] { "Good morning.", "en", "tr" },
                new[] { "Merhaba", "tr", "de" }
            })
            {
                string ceviri = await new CeviriServisi().CevirAsync(ornek[0], ornek[1], ornek[2], CancellationToken.None);
                Dogrula(!string.IsNullOrWhiteSpace(ceviri), "Canli API " + ornek[1] + " -> " + ornek[2]);
                Console.WriteLine("SONUC: " + ceviri);
            }
        }

        private sealed class SahteHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> gonder;
            internal int IstekSayisi;
            internal string SonAdres;

            internal SahteHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> gonder)
            { this.gonder = gonder; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
            {
                IstekSayisi++;
                SonAdres = istek.RequestUri.OriginalString;
                return gonder(istek, iptal);
            }
        }
    }
}
