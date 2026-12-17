namespace YMH219_Chatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlUst;
        private Label lblApiKey;
        private TextBox txtApiKey;
        private Label lblModel;
        private ComboBox cmbModel;
        private Label lblRol;
        private TextBox txtSistemTalimati;

        private RichTextBox rtbSohbet;

        private Panel pnlAlt;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnTemizle;
        private Button btnKaydet;
        private Button btnYukle;
        private Label lblDurum;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlUst = new Panel();
            this.lblApiKey = new Label();
            this.txtApiKey = new TextBox();
            this.lblModel = new Label();
            this.cmbModel = new ComboBox();
            this.lblRol = new Label();
            this.txtSistemTalimati = new TextBox();

            this.rtbSohbet = new RichTextBox();

            this.pnlAlt = new Panel();
            this.txtMesaj = new TextBox();
            this.btnGonder = new Button();
            this.btnTemizle = new Button();
            this.btnKaydet = new Button();
            this.btnYukle = new Button();
            this.lblDurum = new Label();

            this.pnlUst.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();

            // Üst Ayar Paneli
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Height = 92;
            this.pnlUst.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlUst.Padding = new Padding(12);

            this.lblApiKey.Text = "API Key:";
            this.lblApiKey.Location = new Point(12, 16);
            this.lblApiKey.AutoSize = true;

            this.txtApiKey.Location = new Point(76, 13);
            this.txtApiKey.Width = 265;
            this.txtApiKey.PasswordChar = '•';
            this.txtApiKey.PlaceholderText = "Gemini API Key veya test için DEMO";

            this.lblModel.Text = "Model:";
            this.lblModel.Location = new Point(362, 16);
            this.lblModel.AutoSize = true;

            this.cmbModel.Location = new Point(416, 13);
            this.cmbModel.Width = 175;
            this.cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbModel.Items.AddRange(new object[] { "gemini-2.0-flash", "gemini-1.5-flash", "gemini-1.5-pro" });
            this.cmbModel.SelectedIndex = 0;

            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Location = new Point(615, 12);
            this.btnTemizle.Size = new Size(80, 26);

            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Location = new Point(701, 12);
            this.btnKaydet.Size = new Size(76, 26);

            this.btnYukle.Text = "Yükle";
            this.btnYukle.Location = new Point(783, 12);
            this.btnYukle.Size = new Size(76, 26);

            this.lblRol.Text = "Rol/Talimat:";
            this.lblRol.Location = new Point(12, 52);
            this.lblRol.AutoSize = true;

            this.txtSistemTalimati.Location = new Point(108, 49);
            this.txtSistemTalimati.Width = 751;
            this.txtSistemTalimati.Text = "Sen yardımsever, kısa ve net cevaplar veren bir ders asistanısın.";

            this.pnlUst.Controls.AddRange(new Control[] {
                this.lblApiKey, this.txtApiKey, this.lblModel, this.cmbModel,
                this.btnTemizle, this.btnKaydet, this.btnYukle,
                this.lblRol, this.txtSistemTalimati
            });

            // Sohbet Alanı
            this.rtbSohbet.Dock = DockStyle.Fill;
            this.rtbSohbet.ReadOnly = true;
            this.rtbSohbet.BackColor = Color.White;
            this.rtbSohbet.Font = new Font("Segoe UI", 10F);
            this.rtbSohbet.BorderStyle = BorderStyle.None;

            // Alt Mesaj Gönderme Paneli
            this.pnlAlt.Dock = DockStyle.Bottom;
            this.pnlAlt.Height = 96;
            this.pnlAlt.BackColor = Color.FromArgb(241, 245, 249);
            this.pnlAlt.Padding = new Padding(12);

            this.txtMesaj.Location = new Point(12, 12);
            this.txtMesaj.Size = new Size(720, 48);
            this.txtMesaj.Multiline = true;
            this.txtMesaj.Font = new Font("Segoe UI", 10F);
            this.txtMesaj.PlaceholderText = "Mesajınızı yazın... (Enter ile gönderebilirsiniz)";

            this.btnGonder.Text = "Gönder";
            this.btnGonder.Location = new Point(742, 12);
            this.btnGonder.Size = new Size(117, 48);
            this.btnGonder.BackColor = Color.FromArgb(15, 23, 42);
            this.btnGonder.ForeColor = Color.White;
            this.btnGonder.FlatStyle = FlatStyle.Flat;
            this.btnGonder.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

            this.lblDurum.Text = "Hazır";
            this.lblDurum.Location = new Point(12, 68);
            this.lblDurum.AutoSize = true;
            this.lblDurum.ForeColor = Color.FromArgb(71, 85, 105);

            this.pnlAlt.Controls.AddRange(new Control[] { this.txtMesaj, this.btnGonder, this.lblDurum });

            // Form Ayarları
            this.ClientSize = new Size(876, 600);
            this.Controls.Add(this.rtbSohbet);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlUst);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "YMH 219 - LLM ile Sohbet Botu (Chatbot)";

            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            this.ResumeLayout(false);
        }
    }
