using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using YMH219_Chatbot.Models;

namespace YMH219_Chatbot.Services
{
    public class ChatServisi
    {
        private readonly HttpClient _httpClient;
        private readonly List<ChatMesaji> _gecmis;

        public IReadOnlyList<ChatMesaji> Gecmis => _gecmis.AsReadOnly();
        public string SistemTalimati { get; set; } = "Sen yardımsever, kısa ve net cevaplar veren bir ders asistanısın.";
        public string ModelAdi { get; set; } = "gemini-2.0-flash";

        public ChatServisi()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
            _gecmis = new List<ChatMesaji>();
        }

        public async Task<string> MesajGonderAsync(string kullaniciMesaji, string apiKey)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
                throw new ArgumentException("Lütfen boş olmayan bir mesaj yazın.");

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("Lütfen API anahtarını girin (çevrimdışı test için DEMO yazabilirsiniz).");

            // Kullanıcı mesajını geçmişe ekle (bağlam koruması)
            var yeniKullaniciMesaji = new ChatMesaji
            {
                Rol = "user",
                Icerik = kullaniciMesaji.Trim()
            };
            _gecmis.Add(yeniKullaniciMesaji);

            // Çevrimdışı test modu
            if (apiKey.Trim().Equals("DEMO", StringComparison.OrdinalIgnoreCase))
            {
                await Task.Delay(500);
                string demoYanit = $"[DEMO Modu] '{kullaniciMesaji}' mesajınızı aldım. Toplam {_gecmis.Count} mesajlık bağlam tutuluyor.";
                _gecmis.Add(new ChatMesaji { Rol = "model", Icerik = demoYanit });
                return demoYanit;
            }

            try
            {
                string url = $"https://generativelanguage.googleapis.com/v1beta/models/{ModelAdi}:generateContent?key={apiKey.Trim()}";

                // Konuşma geçmişini Gemini JSON formatına dönüştür
                var contents = _gecmis.Select(m => new
                {
                    role = m.Rol,
                    parts = new[] { new { text = m.Icerik } }
                }).ToList();

                var payload = new
                {
                    system_instruction = new
                    {
                        parts = new[] { new { text = SistemTalimati } }
                    },
                    contents
                };

                string jsonGovde = JsonSerializer.Serialize(payload);
                using var icerik = new StringContent(jsonGovde, Encoding.UTF8, "application/json");

                HttpResponseMessage yanit = await _httpClient.PostAsync(url, icerik);
                string yanitJson = await yanit.Content.ReadAsStringAsync();

                if (!yanit.IsSuccessStatusCode)
                {
                    // Hata durumunda son kullanıcı mesajını geçmişten geri al
                    _gecmis.Remove(yeniKullaniciMesaji);
                    throw new HttpRequestException($"API hatası ({(int)yanit.StatusCode}): Bağlantı veya API anahtarı geçersiz.");
                }

                using JsonDocument doc = JsonDocument.Parse(yanitJson);
                string botMetni = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString() ?? "Yanıt alınamadı.";

                _gecmis.Add(new ChatMesaji { Rol = "model", Icerik = botMetni });
                return botMetni;
            }
            catch (TaskCanceledException)
            {
                _gecmis.Remove(yeniKullaniciMesaji);
                throw new TimeoutException("Servisten yanıt zamanında alınamadı (zaman aşımı). İnternet bağlantınızı kontrol edin.");
            }
            catch (HttpRequestException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _gecmis.Remove(yeniKullaniciMesaji);
                throw new InvalidOperationException($"Beklenmeyen bir hata oluştu: {ex.Message}", ex);
            }
        }

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
        }

        public async Task GecmisiDosyayaKaydetAsync(string dosyaYolu)
        {
            var secenekler = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_gecmis, secenekler);
            await File.WriteAllTextAsync(dosyaYolu, json, Encoding.UTF8);
        }

        public async Task GecmisiDosyadanYukleAsync(string dosyaYolu)
        {
            if (!File.Exists(dosyaYolu))
                throw new FileNotFoundException("Kayıtlı sohbet dosyası bulunamadı.");

            string json = await File.ReadAllTextAsync(dosyaYolu, Encoding.UTF8);
            var yuklenen = JsonSerializer.Deserialize<List<ChatMesaji>>(json);
            if (yuklenen != null)
            {
                _gecmis.Clear();
                _gecmis.AddRange(yuklenen);
            }
        }
    }
}