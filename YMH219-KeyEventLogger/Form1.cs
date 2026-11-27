using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    // KAYIT SINIFI: her tuş basışı bir KeyLogEntry nesnesidir
    public class KeyLogEntry
    {
        public DateTime Time { get; private set; }
        public Keys Key { get; private set; }

        public KeyLogEntry(Keys key)
        {
            Key = key;
            Time = DateTime.Now;
        }

        // ListBox'ta ve dosyada görünecek metin
        public override string ToString()
        {
            return "[" + Time.ToString("dd.MM.yyyy HH:mm:ss.fff") + "] " + Key;
        }
    }

    public partial class Form1 : Form
    {
        private List<KeyLogEntry> entries = new List<KeyLogEntry>();
        private bool isRecording = false;

        private Panel pnlTop;
        private Button btnStart;
        private Button btnStop;
        private Button btnClear;
        private Button btnSave;
        private Button btnStats;
        private Label lblStatus;
        private Label lblCount;
        private ListBox lstLog;
        private TextBox txtInput;

        public Form1()
        {
            InitializeComponent();

            Text = "YMH219 - Key Event Logger (Eğitsel)";
            ClientSize = new Size(640, 480);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;   // tuşları önce form yakalasın (sadece bu pencere aktifken)

            // Kayıtların listelendiği kutu
            lstLog = new ListBox();
            lstLog.Dock = DockStyle.Fill;
            lstLog.Font = new Font("Consolas", 10);
            lstLog.TabStop = false;

            // YENİ: Tuş denemesi için yazı kutusu
            txtInput = new TextBox();
            txtInput.Dock = DockStyle.Top;
            txtInput.Multiline = true;
            txtInput.Height = 80;
            txtInput.Font = new Font("Segoe UI", 12);
            txtInput.PlaceholderText = "Denemek için buraya yazın (kayıt açıkken tuşlar aşağıdaki listeye düşer)...";
            txtInput.ScrollBars = ScrollBars.Vertical;

            // Üst panel
            pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 90;
            pnlTop.BackColor = Color.WhiteSmoke;

            btnStart = CreateButton("Başlat", 10, Color.SeaGreen);
            btnStop = CreateButton("Durdur", 120, Color.Firebrick);
            btnClear = CreateButton("Temizle", 230, Color.SteelBlue);
            btnSave = CreateButton("Kaydet (.txt)", 340, Color.DarkSlateGray);
            btnStats = CreateButton("İstatistik", 450, Color.DarkOrange);

            btnStart.Click += (s, e) => StartRecording();
            btnStop.Click += (s, e) => StopRecording();
            btnClear.Click += (s, e) => ClearLog();
            btnSave.Click += (s, e) => SaveToFile();
            btnStats.Click += (s, e) => ShowStats();

            // Kayıt durumu göstergesi
            lblStatus = new Label();
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblStatus.Location = new Point(12, 55);

            lblCount = new Label();
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 10);
            lblCount.Location = new Point(460, 60);

            pnlTop.Controls.Add(btnStart);
            pnlTop.Controls.Add(btnStop);
            pnlTop.Controls.Add(btnClear);
            pnlTop.Controls.Add(btnSave);
            pnlTop.Controls.Add(btnStats);
            pnlTop.Controls.Add(lblStatus);
            pnlTop.Controls.Add(lblCount);

            // Önce Fill olan kontrol, sonra Top olanlar eklenir (en son eklenen en üstte durur)
            Controls.Add(lstLog);
            Controls.Add(txtInput);
            Controls.Add(pnlTop);

            UpdateStatus();
        }

        private Button CreateButton(string text, int x, Color color)
        {
            Button b = new Button();
            b.Text = text;
            b.Size = new Size(100, 35);
            b.Location = new Point(x, 10);
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.TabStop = false;   // Space/Enter butonlara gitmesin
            return b;
        }

        private void StartRecording()
        {
            isRecording = true;
            UpdateStatus();
            ActiveControl = txtInput;   // odağı yazı kutusuna ver
        }

        private void StopRecording()
        {
            isRecording = false;
            UpdateStatus();
            ActiveControl = txtInput;
        }

        private void ClearLog()
        {
            entries.Clear();
            lstLog.Items.Clear();
            txtInput.Clear();
            UpdateStatus();
            ActiveControl = txtInput;
        }

        // YENİ: Kayıtları kullanıcının seçtiği .txt dosyasına yazar
        private void SaveToFile()
        {
            if (entries.Count == 0)
            {
                MessageBox.Show("Kaydedilecek bir kayıt yok. Önce Başlat'a basıp tuşlara basın.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ActiveControl = txtInput;
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = "keylog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        List<string> lines = new List<string>();
                        foreach (KeyLogEntry entry in entries)
                        {
                            lines.Add(entry.ToString());
                        }
                        File.WriteAllLines(dialog.FileName, lines, Encoding.UTF8);

                        MessageBox.Show(entries.Count + " kayıt kaydedildi:\n" + dialog.FileName,
                            "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        // Dosya yazılamazsa uygulama kapanmaz, kullanıcı bilgilendirilir
                        MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message,
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            ActiveControl = txtInput;
        }

        // YENİ: Toplam tuş sayısı ve en sık kullanılan 5 tuş
        private void ShowStats()
        {
            if (entries.Count == 0)
            {
                MessageBox.Show("İstatistik için kayıt yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActiveControl = txtInput;
                return;
            }

            var top = entries
                .GroupBy(x => x.Key)
                .OrderByDescending(g => g.Count())
                .Take(5);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Toplam tuş sayısı: " + entries.Count);
            sb.AppendLine();
            sb.AppendLine("En sık kullanılan tuşlar:");
            foreach (var g in top)
            {
                sb.AppendLine(g.Key + " : " + g.Count() + " kez");
            }

            MessageBox.Show(sb.ToString(), "Tuş İstatistiği",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ActiveControl = txtInput;
        }

        // Kayıt durumunu ve sayacı günceller
        private void UpdateStatus()
        {
            if (isRecording)
            {
                lblStatus.Text = "● KAYIT AÇIK";
                lblStatus.ForeColor = Color.SeaGreen;
            }
            else
            {
                lblStatus.Text = "● KAYIT DURDU";
                lblStatus.ForeColor = Color.Firebrick;
            }

            btnStart.Enabled = !isRecording;
            btnStop.Enabled = isRecording;
            lblCount.Text = "Toplam tuş: " + entries.Count;
        }

        // Tuş olayı: SADECE bu form aktifken çalışır
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (!isRecording)
                return;

            KeyLogEntry entry = new KeyLogEntry(e.KeyCode);
            entries.Add(entry);
            lstLog.Items.Add(entry.ToString());
            lstLog.TopIndex = lstLog.Items.Count - 1;   // en alta kaydır
            UpdateStatus();

        }
    }
}
