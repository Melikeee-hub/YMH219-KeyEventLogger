# ⌨️ YMH219-KeyEventLogger

Windows Forms üzerinde C# ile geliştirilmiş **eğitsel bir klavye olay kaydedici**.
Uygulama, klavye olaylarının nasıl yakalandığını ve işlendiğini göstermek için hazırlanmıştır.
Nesne Tabanlı Programlama (YMH 219) dersi uygulama ödevidir.

>  **Bu uygulama gerçek bir keylogger değildir.** Yalnızca kendi penceresi aktifken yapılan tuş girişlerini gösterir.

---

## 📸 Ekran Görüntüleri


![Kayıt ekranı](ekran1.png)

![İstatistik ekranı](ekran2.png)



---

## ✨ Özellikler

- ▶️ **Başlat / Durdur** butonları ile kayıt durumu kontrol edilir.
- 🟢 Kayıt durumu ekranda **● KAYIT AÇIK / ● KAYIT DURDU** göstergesiyle belirtilir.
- ⌨️ Tuşları denemek için pencere içinde bir **yazı kutusu** bulunur.
- 📝 Basılan her tuşun **adı ve zamanı** (gün, saat, milisaniye) listede gösterilir.
- 🧹 **Temizle** butonu ile ekrandaki kayıtlar silinir.
- 💾 **Kaydet (.txt)** butonu ile kayıtlar kullanıcının seçtiği metin dosyasına kaydedilir.
- 📊 **İstatistik** butonu toplam tuş sayısını ve en sık kullanılan 5 tuşu gösterir.
- 🛡️ Dosya kaydedilemezse veya kayıt yoksa uygulama kapanmaz, kullanıcı uyarılır.

---

## 🔒 Kapsam ve Güvenlik Sınırı

Bu proje yalnızca **eğitim amaçlıdır**. Şunlar bilinçli olarak **yapılmamıştır**:

- Global keyboard hook kullanılmaz.
- Gizli veya arka planda çalışma yoktur.
- Başlangıçta otomatik çalışma yoktur.
- Parola veya kimlik bilgisi yakalama yoktur.
- Başka uygulamalardan veri toplanmaz.
- Kayıtlar ağ üzerinden gönderilmez.

Kayıtlar yalnızca uygulama penceresi odaktayken alınır ve yalnızca kullanıcı isterse yerel bir `.txt` dosyasına yazılır.

---

## ⚙️ Nasıl Çalışır

1. Form `KeyPreview = true` ile ayarlanmıştır, böylece tuşlar önce forma ulaşır.
2. `OnKeyDown` olayı yalnızca **kayıt açıkken** çalışır.
3. Her tuş basışı için bir `KeyLogEntry` nesnesi oluşturulur ve listeye eklenir.
4. Kayıtlar hem `ListBox` içinde gösterilir hem de bellekteki `List<KeyLogEntry>` içinde tutulur.
5. **Kaydet** butonu `SaveFileDialog` ile yer seçtirir ve `File.WriteAllLines` ile yazar.
6. **İstatistik** için `GroupBy` ile tuşlar gruplanır, en çok basılan 5 tanesi seçilir.

---

## 🧱 Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `KeyLogEntry` | Tek bir tuş kaydı: tuş adı ve zaman bilgisi, `ToString()` ile kayıt formatı |
| `Form1` | Arayüz, kayıt durumu, tuş olayları, dosyaya kaydetme ve istatistik |

**Kullanılan ders kavramları:** `KeyDown` olayı, `File` ile dosya işlemleri, tarih-saat bilgisi, `ListBox`, `TextBox`, `List<T>`, `try-catch` ile hata yönetimi.

### 📂 Proje Yapısı

```text
YMH219-KeyEventLogger/
├── YMH219-KeyEventLogger/
│   ├── Form1.cs            # KeyLogEntry ve Form1 sınıfları
│   ├── Form1.Designer.cs   # Form tasarım kodu (otomatik)
│   └── Program.cs          # Uygulama giriş noktası
├── YMH219-KeyEventLogger.slnx
├── .gitignore
└── README.md
```

---

## 🛠️ Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- Visual Studio 2022
- Git ve GitHub
- Harici NuGet paketi kullanılmamıştır.

---

## ▶️ Kurulum ve Çalıştırma

1. Depoyu klonlayın veya **Code → Download ZIP** ile indirin.
2. ZIP indirdiyseniz klasöre çıkarın.
3. `YMH219-KeyEventLogger.slnx` dosyasını Visual Studio ile açın.
4. **F5** tuşuna basarak çalıştırın.
5. **Başlat**'a basıp yazı kutusuna yazın, istenirse **Kaydet (.txt)** ile kaydedin.

> **Gereksinim:** Windows ve ".NET masaüstü geliştirme" iş yükü yüklü Visual Studio.

---

## ⚠️ Bilinen Sınırlamalar ve Geliştirme Notları

- Yalnızca `KeyDown` olayı kaydedilir, `KeyUp` kaydedilmez.
- Kayıtlar tarih/saat aralığına göre filtrelenemez.
- Yalnızca uygulama penceresi aktifken tuş yakalanır (bilinçli sınırlama).

**Gelecek geliştirmeler:**

- [ ] Kayıtları tarih/saat aralığına göre filtreleme
- [ ] `KeyUp` olayının da kaydedilmesi

---

## 👤 Öğrenci Bilgileri

| | |
|---|---|
| **Ad Soyad** | Melike Keke|
| **Öğrenci No** | 250541003 |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
