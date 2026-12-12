# Test sonuçları

**Tarih:** 12 Aralık 2026

**Ortam:** Windows sanal makinesi, Visual Studio MSBuild 18.12.3, .NET Framework 4.7.2 hedefi

**Derleme:** Debug — başarılı

**Servis kontrol programı:** 26/26 başarılı

## Otomatik doğrulananlar

- Unicode metin ve HTML karakterlerinin çözümlenmesi.
- Metnin ve dil çiftinin URL için kodlanması.
- Boş metin, eksik dil ve aynı dil seçiminin reddedilmesi.
- Çok baytlı Türkçe karakterlerle 500 UTF-8 bayt sınırı; tam 500 baytın kabul edilmesi.
- Geçersiz girdi için HTTP isteği gönderilmemesi.
- Bağlantı hatası ve zaman aşımının anlaşılır servis hatasına dönüşmesi.
- HTTP 429 ve HTTP 500 yanıtları.
- Bozuk JSON, yanlış kök tipi, eksik durum alanı, API hata durumu, boş sonuç ve geçersiz sonuç yapısı.
- İstekten önce ve istek devam ederken iptal.
- Bekleyen HTTP işleminin çağıran akışı engellememesi ve sonradan tamamlanabilmesi.
- Kapalı yerel proxy kullanılarak gerçek bağlantı başarısızlığının yönetilmesi. Ana internet bağlantısı kapatılmadı.
- Gerçek MyMemory API ile Türkçe → İngilizce, İngilizce → Türkçe ve Türkçe → Almanca çeviri.

Kontrol programı: [tests/Program.cs](../tests/Program.cs).

## Elle yapılan kontroller

İşaretli maddeler gerçek uygulama görüntüleri veya 12 Aralık 2026 tarihinde bildirilen elle deneme sonuçları ile doğrulandı. Boş kutular için ayrıca deneme sonucu kaydedilmedi.

- [x] Gerçek uygulama görüntülerinde pencere, başlık, metinler ve düğmelerin ekrana sığması.
- [x] Çevir düğmesiyle gerçek çeviri sonucunun alınması.
- [ ] Kaynak ve hedef dil seçimlerinin farklı diller arasında elle değiştirilip denenmesi.
- [x] Kopyalanan sonucun başka bir uygulamaya yapıştırılması.
- [x] Temizle düğmesinin iki kutuyu boşaltması.
- [ ] Girdi veya dil değişince eski sonucun silinmesi.
- [ ] İstek sürerken pencerenin yanıt vermeye devam etmesi.
- [x] Bağlantı sorunu sırasında zaman aşımı uyarısının görünmesi ve uygulamanın açık kalması.
- [x] İnternet yeniden açıldığında çevirinin çalışması.
- [ ] İstek devam ederken pencerenin sorunsuz kapatılması.
- [x] Başarılı çeviri ve bağlantı zaman aşımı için iki gerçek uygulama ekran görüntüsünün eklenmesi.
- [x] Release paketinin hazırlanması ve arşiv bütünlüğünün doğrulanması.
- [x] Paketin farklı Windows bilgisayarda açılıp çeviri ile denenmesi.

## Dosya erişimi ve NuGet düzeltmesi

12 Aralık 2026: Paylaşılan Mac klasöründeki kaynak dosyalarının Windows tarafından salt okunur görülmesine yol açan yazma izinleri düzeltildi. NuGet paket klasörü, proje kökündeki `NuGet.Config` ile `.packages` olarak ayarlandı ve Git tarafından dışlandı. Geçici Windows paket yoluna bağımlılık kaldırıldı. Yeni ayarla uygulama ve kontrol programı yeniden derlendi; canlı API çağrılarını tekrarlamadan 23 servis kontrolünün tamamı geçti.

## Yerleşim iyileştirmesi

12 Aralık 2026: Sabit başlık satırı kaldırıldı. Başlık, açıklamalar, dil seçimleri ve düğmeler içeriğe göre boyutlanıyor. İki beyaz panel ve açık lavanta metin alanları eklendi; metin kutuları kenarlıksız RichTextBox kontrolleriyle düzenlendi.

Pencere gösterilmeden, 1000 × 700 alan içinde normal, 1,5 kat ve 2 kat yazı boyutlarıyla 81 ölçüm kontrolü geçti. Etiketlerin tercih edilen yüksekliği, düğmelerin normal ve çeviri sürerken alana sığması, metin alanlarının boyutu, beş dilin yüklenmesi ve sonuç alanının salt okunur olması denetlendi. Bu ölçümler gerçek monitörde yapılacak görsel kontrolün yerine geçmez.

## Release paketi

12 Aralık 2026: Release derlemesi başarılı. `KelimeAtolyesi-Windows.zip` içinde uygulama, bağımlı DLL dosyaları, yapılandırma, sembol dosyası ve çalıştırma notu olmak üzere 13 dosya bulunuyor. ZIP bütünlüğü ve çıkarılan dosyaların kaynaklarla aynı olması doğrulandı. Arşivden çıkarılan `Translator.exe` içindeki servis, aynı paketteki DLL dosyalarıyla gerçek API çevirisi yaptı. Bu kontrol uygulama penceresini açmaz ve farklı bilgisayarda yapılacak denemenin yerine geçmez.

## Farklı bilgisayar ve elle kullanım sonucu

12 Aralık 2026 tarihinde bildirilen deneme sonuçları:

- ZIP paketi farklı bir Windows bilgisayarda açıldı ve çeviri çalıştı.
- Çeviri sonucu başka bir uygulamaya kopyalandı.
- Temizle düğmesi ile metin alanları temizlendi.
- İnternet yeniden açıldıktan sonra çeviri yeniden çalıştı.

Diğer bilgisayarın Windows sürümü bildirilmediği için belirli bir sürüm numarası kaydedilmedi. Ek kontrol listesindeki diğer elle denemeler bu sonuçlardan varsayılmadı.

## v1.0.0 yayımlama doğrulaması

12 Aralık 2026: Uygulama Release yapılandırmasıyla yeniden derlendi. Release yapılandırmasında 23 servis kontrolü ve 81 yerleşim kontrolü geçti. Hazırlanan 13 dosyalı ZIP için arşiv bütünlüğü ve çıkarılan dosyaların içerikleri doğrulandı. Arşivden çıkarılan uygulamanın servisi, paket içindeki bağımlılıklarla gerçek API çevirisi yaptı. İndirilebilir paket GitHub Releases bölümünde `v1.0.0` etiketiyle sunulur.
