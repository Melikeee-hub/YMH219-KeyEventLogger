using System;
using System.Collections.Generic;
using System.Drawing;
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
        private Label lblStatus;
        private Label lblCount;
        private ListBox lstLog;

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

            // Üst panel
            pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 90;
            pnlTop.BackColor = Color.WhiteSmoke;

            btnStart = CreateButton("Başlat", 10, Color.SeaGreen);
            btnStop = CreateButton("Durdur", 120, Color.Firebrick);
            btnClear = CreateButton("Temizle", 230, Color.SteelBlue);

            btnStart.Click += (s, e) => StartRecording();
            btnStop.Click += (s, e) => StopRecording();
            btnClear.Click += (s, e) => ClearLog();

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
            pnlTop.Controls.Add(lblStatus);
            pnlTop.Controls.Add(lblCount);

            // Önce Fill olan kontrol, sonra Top olan eklenir
            Controls.Add(lstLog);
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
            ActiveControl = null;   // odağı forma ver
        }

        private void StopRecording()
        {
            isRecording = false;
            UpdateStatus();
            ActiveControl = null;
        }

        private void ClearLog()
        {
            entries.Clear();
            lstLog.Items.Clear();
            UpdateStatus();
            ActiveControl = null;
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

            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }
}