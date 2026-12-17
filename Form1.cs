using YMH219_Chatbot.Models;
using YMH219_Chatbot.Services;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi _chatServisi;

        public Form1()
        {
            InitializeComponent();
            _chatServisi = new ChatServisi();
            OlaylariBagla();
        }

        private void OlaylariBagla()
        {
            btnGonder.Click += async (s, e) => await MesajGonderIslemAsync();
            btnTemizle.Click += BtnTemizle_Click;
            btnKaydet.Click += async (s, e) => await GecmisiKaydetAsync();
            btnYukle.Click += async (s, e) => await GecmisiYukleAsync();

            txtMesaj.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !e.Shift)
                {
                    e.SuppressKeyPress = true;
                    await MesajGonderIslemAsync();
                }
            };
        }

        private async Task MesajGonderIslemAsync()
        {
            string mesaj = txtMesaj.Text.Trim();
            if (string.IsNullOrEmpty(mesaj))
                return;

            try
            {
                btnGonder.Enabled = false;
                lblDurum.Text = "Yanıt bekleniyor...";

                _chatServisi.SistemTalimati = txtSistemTalimati.Text.Trim();
                _chatServisi.ModelAdi = cmbModel.SelectedItem?.ToString() ?? "gemini-2.0-flash";

                MesajYaz("Sen", mesaj, Color.FromArgb(15, 23, 42));
                txtMesaj.Clear();

                string yanit = await _chatServisi.MesajGonderAsync(mesaj, txtApiKey.Text);
                MesajYaz("Bot", yanit, Color.FromArgb(5, 150, 105));
                lblDurum.Text = $"Bağlamdaki mesaj sayısı: {_chatServisi.Gecmis.Count}";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Hata oluştu.";
                MessageBox.Show(ex.Message, "Sohbet Botu Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnGonder.Enabled = true;
                txtMesaj.Focus();
            }
        }

        private void MesajYaz(string gonderen, string metin, Color renk)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;

            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionFont = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            rtbSohbet.AppendText($"[{DateTime.Now:HH:mm}] {gonderen}:\n");

            rtbSohbet.SelectionColor = Color.FromArgb(30, 41, 59);
            rtbSohbet.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
            rtbSohbet.AppendText($"{metin}\n\n");

            rtbSohbet.ScrollToCaret();
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            _chatServisi.GecmisiTemizle();
            rtbSohbet.Clear();
            lblDurum.Text = "Sohbet geçmişi temizlendi.";
        }

        private async Task GecmisiKaydetAsync()
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "JSON Dosyası (*.json)|*.json",
                FileName = $"SohbetGecmisi_{DateTime.Now:yyyyMMdd_HHmm}.json"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                await _chatServisi.GecmisiDosyayaKaydetAsync(sfd.FileName);
                lblDurum.Text = "Sohbet geçmişi kaydedildi.";
            }
        }

        private async Task GecmisiYukleAsync()
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "JSON Dosyası (*.json)|*.json"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                await _chatServisi.GecmisiDosyadanYukleAsync(ofd.FileName);
                rtbSohbet.Clear();
                foreach (ChatMesaji m in _chatServisi.Gecmis)
                {
                    MesajYaz(m.Rol == "user" ? "Sen" : "Bot", m.Icerik,
                        m.Rol == "user" ? Color.FromArgb(15, 23, 42) : Color.FromArgb(5, 150, 105));
                }
                lblDurum.Text = $"Sohbet geçmişi yüklendi ({_chatServisi.Gecmis.Count} mesaj).";
            }
        }
    }
}