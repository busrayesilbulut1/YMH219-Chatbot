namespace YMH219_Chatbot.Models
{
    public class ChatMesaji
    {
        public string Rol { get; set; } = string.Empty; // "user" veya "model"
        public string Icerik { get; set; } = string.Empty;
        public DateTime Zaman { get; set; } = DateTime.Now;

        public override string ToString()
        {
            string etiket = Rol == "user" ? "Sen" : "Bot";
            return $"[{Zaman:HH:mm}] {etiket}: {Icerik}";
        }
    }
}