# YMH219 - LLM ile Sohbet Botu (Chatbot)

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# / .NET Windows Forms ile geliştirilmiş, **Google Gemini API** bağlantılı, bağlam (konuşma geçmişi) yönetimi destekli sohbet botu uygulaması.

## Öğrenci Bilgileri
* **Ad Soyad:** Büşra Yeşilbulut
* **Öğrenci Numarası:** 240541094
* **GitHub:** [busrayesilbulut1](https://github.com/busrayesilbulut1)

## Kullanılan Teknoloji ve Araçlar
* **Dil & Platform:** C# / .NET Windows Forms
* **HTTP & JSON:** `System.Net.Http.HttpClient`, `System.Text.Json`
* **Asenkron Yapı:** `async / await`
* **LLM Servisi:** Google Gemini REST API (`gemini-2.0-flash`, `gemini-1.5-flash`, `gemini-1.5-pro`)

## Temel Özellikler
* **Bağlam Yönetimi:** Konuşma geçmişi `List<ChatMesaji>` koleksiyonunda tutulur ve her istekte modele gönderilir.
* **Kapsülleme:** Tüm API iletişimi, JSON serileştirme ve hata yönetimi `ChatServisi` sınıfında kapsüllenmiştir.
* **Sistem Talimatı & Model Seçimi:** Botun rolü ve kullanılacak Gemini modeli arayüzden değiştirilebilir.
* **Geçmiş Yönetimi:** Sohbet geçmişi temizlenebilir, `.json` dosyasına kaydedilebilir ve geri yüklenebilir.
* **Hata Yönetimi:** İnternet/API hatalarında ve zaman aşımında uygulama çökmez, anlaşılır uyarı gösterir.

## Kurulum ve Çalıştırma
1. Depoyu klonlayın:
   ```bash
   git clone [https://github.com/busrayesilbulut1/YMH219-Chatbot.git](https://github.com/busrayesilbulut1/YMH219-Chatbot.git)
