# Melike’nin Kelime Atölyesi

Türkçe, İngilizce, Almanca, Fransızca ve İspanyolca arasında kısa metin çevirisi yapan Windows Forms uygulaması. YMH219 Nesne Tabanlı Programlama dersi Ek Ödev 8 kapsamında geliştirilmiştir.

**Öğrenci:** Melike Gücin

**Öğrenci numarası:** 240541081

**GitHub profili:** [melikegcncodes](https://github.com/melikegcncodes)

## Özellikler

- Kaynak ve hedef dil seçimi; çevrilecek metin ve salt okunur sonuç kutusu.
- MyMemory API ile gerçek çeviri.
- `HttpClient` ve `async/await` ile asenkron istek. İstek devam ederken yinelenen çeviri engellenir.
- Sonucu panoya kopyalama ve metinleri temizleme.
- Metin veya dil değiştiğinde eski sonucu temizleme.
- Boş metin, aynı dil, uzun metin, bağlantı hatası, zaman aşımı ve geçersiz servis cevabı için anlaşılır uyarılar.
- Pencere kapanırken bekleyen isteği iptal etme.
- Açık lavanta zemin üzerinde iki beyaz panel, belirgin Çevir düğmesi ve yazıya göre büyüyen başlık/düğme alanları. Formun temel istemci boyutu 1000 × 700, yazı tipi Segoe UI.

## Teknolojiler

| Bileşen | Kullanım |
|---|---|
| C# / Windows Forms | Masaüstü arayüzü |
| .NET Framework 4.7.2 | Uygulamanın hedef çalışma ortamı |
| `System.Net.Http.HttpClient` | HTTP istekleri |
| NuGet `System.Text.Json` 11.0.1 | JSON yanıtını okuma |
| MyMemory API | Çeviri hizmeti |

## API seçimi ve veri akışı

MyMemory, kısa metinleri API anahtarı gerektirmeden çevirmeye izin verdiği için seçildi. Uygulama HTTPS üzerinden yalnızca `GET https://api.mymemory.translated.net/get` isteğini kullanır. Kaynak metin `q`, dil çifti `langpair` parametresinde gönderilir. Parametreler URL için kodlanır; JSON içindeki `responseStatus` ve `responseData.translatedText` alanları doğrulanır.

Girilen metin çeviri için üçüncü taraf servise gönderilir. Uygulama API anahtarı, hesap parolası veya e-posta adresi kullanmaz; çeviri geçmişini diske kaydetmez.

- [MyMemory API belgeleri](https://mymemory.translated.net/doc/spec.php)
- [System.Text.Json 11.0.1](https://www.nuget.org/packages/System.Text.Json/11.0.1)

## Kaynak koddan çalıştırma

1. Windows üzerinde Visual Studio, **.NET masaüstü geliştirme** iş yükü ve .NET Framework 4.7.2 hedefleme araçları bulunmalıdır.
2. `YMH219-Translator.slnx` dosyasını bu biçimi destekleyen Visual Studio sürümünde açın. Alternatif olarak `Translator/Translator.csproj` dosyasını açabilirsiniz.
3. Projedeki `NuGet.Config`, paketleri proje içindeki `.packages` klasörüne indirir. Bu klasör Git tarafından dışlanır; kullanıcıya özel veya geçici Windows paket yolları kullanılmaz. Gerekirse Solution Explorer'daki çözüme sağ tıklayıp **Restore NuGet Packages** seçin. Paket, `PackageReference` ile projeye kayıtlıdır.
4. **Build → Build Solution** ile derleyin.
5. Yeşil **Start** düğmesine basın veya **F5** tuşunu kullanın.

## Release paketinden çalıştırma

**Hazır Windows paketi:** [v1.0.0 ZIP dosyasını indir](https://github.com/melikegcncodes/YMH219-Translator/releases/download/v1.0.0/KelimeAtolyesi-Windows.zip) · [Sürüm sayfası](https://github.com/melikegcncodes/YMH219-Translator/releases/tag/v1.0.0)

1. `KelimeAtolyesi-Windows.zip` dosyasının tamamını bir klasöre çıkarın.
2. Oluşan `KelimeAtolyesi-Windows` klasöründeki `Translator.exe` dosyasını açın.
3. EXE ile birlikte gelen DLL ve yapılandırma dosyalarını aynı klasörde tutun.
4. Kaynak ve hedef dili seçip kısa bir metinle çeviri yapın.

Windows üzerinde .NET Framework 4.7.2 veya uyumlu daha yeni bir .NET Framework sürümü bulunmalıdır. Çeviri için internet bağlantısı gerekir. Paket .NET Framework çalışma zamanını içermez.

## Kullanım

1. Kaynak ve hedef dili seçin.
2. Soldaki **Çevrilecek metin** kutusuna kısa bir metin yazın.
3. **Çevir** düğmesine basın. Çeviri sağdaki **Çeviri sonucu** kutusunda görünür.
4. **Sonucu Kopyala** ile sonucu panoya alın; **Temizle** ile metinleri silin.

## Proje yapısı

```text
Translator/
  Form1.Designer.cs     Form, kontroller ve yerleşim
  Form1.cs              Düğmeler, durum bildirimi ve iptal yönetimi
  CeviriServisi.cs       HTTP, JSON ve servis hatalarının yönetimi
  Program.cs            Uygulama başlangıcı
  Translator.csproj     .NET Framework ve NuGet ayarları
tests/
  CeviriServisiKontrolleri.csproj
  Program.cs            Servis doğrulama programı
  ArayuzYerlesimKontrolleri.csproj
  ArayuzYerlesimKontrolleri.cs  Pencere açmadan yerleşim ölçümleri
docs/
  test-sonuclari.md      Doğrulanan sonuçlar ve bekleyen kontroller
  ekran-goruntuleri/     Gerçek uygulama görüntüleri için ayrılan klasör
```

## Testler ve mevcut durum

12 Aralık 2026'da Windows üzerinde **Debug derlemesi başarılı oldu**. Servis kontrol programındaki **26 kontrol geçti**: 23 girdi, hata, asenkron işlem ve iptal kontrolü; ayrıca gerçek MyMemory servisine yapılan üç çeviri isteği.

| Gerçek API denemesi | Dönen sonuç |
|---|---|
| `Merhaba` — Türkçe → İngilizce | `Hello there!` |
| `Good morning.` — İngilizce → Türkçe | `Günaydın.` |
| `Merhaba` — Türkçe → Almanca | `Guten Tag,` |

Bunlar test anındaki servis yanıtlarıdır; sonraki isteklerde sonuç değişebilir.

Bağlantı hatası, kapalı bir yerel proxy üzerinden gerçek bağlantı başarısızlığı oluşturularak da sınandı. Gerçek uygulama görüntülerinde başarılı Türkçe–İngilizce çeviri ve bağlantı zaman aşımı uyarısı görülüyor. Elle yapılan denemelerde sonucun başka bir uygulamaya kopyalanması, iki metin alanının temizlenmesi ve internet yeniden açıldıktan sonra çevirinin çalışması doğrulandı.

Başlık/etiket yükseklikleri, düğmelerin alana sığması ve metin alanlarının kullanılabilir boyutu için normal, 1,5 kat ve 2 kat yazı boyutlarıyla **81 yerleşim kontrolü** de geçti. Bunlar pencere gösterilmeden yapılan ölçümlerdir. Gerçek uygulama görüntülerinde başlık, paneller ve düğmelerin yerleşimi de görülüyor.

Release ZIP'inin bütünlüğü ve arşivden çıkarılan servis ile gerçek çeviri kontrol edildi. Paket farklı bir Windows bilgisayarda da açıldı ve çeviri başarıyla çalıştı. Bu elle denemelerin sonuçları 12 Aralık 2026'da kayda geçirildi.

| Kontrol | Sonuç |
|---|---|
| Debug ve Release derlemesi | Başarılı |
| Servis kontrolleri | 26/26 başarılı |
| Yerleşim ölçümleri | 81/81 başarılı |
| Gerçek uygulama ekran görüntüleri | İki görüntü eklendi |
| Sonucu kopyalama ve metinleri temizleme | Elle doğrulandı |
| İnternet yeniden açıldıktan sonra çeviri | Elle doğrulandı |
| ZIP bütünlüğü ve paket içindeki servis | Başarılı |
| Farklı Windows bilgisayarda açılış ve çeviri | Elle doğrulandı |

Ayrıntılar ve ek kontrol kapsamı: [Test sonuçları ve kontrol listesi](docs/test-sonuclari.md).

### Otomatik kontrolleri yeniden çalıştırma

Windows'ta Visual Studio geliştirici ortamında, proje kökünden çalıştırın:

```powershell
msbuild .\tests\CeviriServisiKontrolleri.csproj /restore
.\tests\bin\Debug\CeviriServisiKontrolleri.exe
```

Gerçek servise üç örnek çeviri de göndermek için son komuta `--canli` ekleyin. Canlı kontroller internet bağlantısı ve servisin erişilebilir olmasını gerektirir.

Yerleşim kontrolleri için:

```powershell
msbuild .\tests\ArayuzYerlesimKontrolleri.csproj /restore
.\tests\bin\Debug\yerlesim\ArayuzYerlesimKontrolleri.exe
```

## Ekran görüntüleri

### Başarılı çeviri

![Türkçe–İngilizce çeviri](docs/ekran-goruntuleri/ceviri.png)

### Bağlantı zaman aşımı uyarısı

![Bağlantı zaman aşımı uyarısı](docs/ekran-goruntuleri/baglanti-hatasi.png)

## Sınırlamalar ve dağıtım

- Servisin istek başına metin sınırı **500 UTF-8 bayttır**; bu, 500 karakter anlamına gelmez. Uygulama sınırı aşan metni isteği göndermeden reddeder.
- İstek zaman aşımı **20 saniyedir**. Ücretsiz servisin kota ve erişilebilirlik koşulları çeviriyi etkileyebilir.
- Makine çevirisi bağlama göre hatalı olabilir; çeviri geçmişi, geçmişi kaydetme ve seslendirme bu sürümde bulunmaz.
- Uygulama Windows ve .NET Framework içindir. Diğer bilgisayarda .NET Framework 4.7.2 veya uyumlu daha yeni bir .NET Framework sürümü bulunmalıdır.
- Release paketi farklı bir Windows bilgisayarda açılıp çeviri ile denendi. Dağıtımda EXE ile birlikte gerekli DLL ve yapılandırma dosyalarının tamamı tutulmalıdır.
