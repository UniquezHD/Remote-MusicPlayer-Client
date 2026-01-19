using MusicPlayer;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MusicPlayerRemoteClient
{
    public partial class MainClient : Form
    {
        private static readonly HttpClient client = new HttpClient();
        private static globalKeyboardHook gkh;

        bool isBindsActive = true;
        bool isMoodActive = false;

        int CMD = 0;

        DiscoMode discoMode = new DiscoMode();
        SadMode sadMode = new SadMode();

        public string Version { get; set; }
        public string User { get; set; }
        public MainClient()
        {
            InitializeComponent();

            RePaint();

            gkh = new globalKeyboardHook();
            GC.KeepAlive(gkh);

            gkh.HookedKeys.Add(Keys.Right);
            gkh.HookedKeys.Add(Keys.Left);
            gkh.HookedKeys.Add(Keys.Up);
            gkh.HookedKeys.Add(Keys.Down);

            gkh.KeyDown += new KeyEventHandler(gkh_KeyDown);
            gkh.KeyUp += new KeyEventHandler(gkh_KeyUp);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string hwid = System.Security.Principal.WindowsIdentity.GetCurrent().User.Value;
            string key = Convert.ToBase64String(Encoding.BigEndianUnicode.GetBytes(hwid));
            WebClient wb = new WebClient();
           /* string keyCheck = wb.DownloadString("xxxxxx");
            if (!keyCheck.Contains(key.ToString()))
            {
                Environment.Exit(0);
            }*/

            label2.Text = $"Music Client Version: {Version}";
        }

        void gkh_KeyUp(object sender, KeyEventArgs e)
        {
            if (isBindsActive)
            {
                switch (e.KeyCode.ToString())
                {

                    case "Left":
                        _ = InvokeApiAsync("back", CMD );
                        break;

                    case "Right":
                        _ = InvokeApiAsync("next", CMD);
                        break;

                    case "Up":
                        if (trackBarCustom1.Value + 5 < 100)
                        {
                            trackBarCustom1.Value += 5;
                            roundedButton3_Click(sender, e);
                        } else
                        {
                            trackBarCustom1.Value = 100;
                            roundedButton3_Click(sender, e);
                        }
                        break;

                    case "Down":
                        if (trackBarCustom1.Value - 5 > 0)
                        {
                            trackBarCustom1.Value -= 5;
                            roundedButton3_Click(sender, e);
                        }
                        else
                        {
                            trackBarCustom1.Value = 1;
                            roundedButton3_Click(sender, e);
                        }
                        break;

                }
            }
        }

        void gkh_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = false;
        }

        protected void RePaint()
        {
            GraphicsPath graphicpath = new GraphicsPath();
            graphicpath.StartFigure();
            graphicpath.AddArc(0, 0, 25, 25, 180, 90);
            graphicpath.AddLine(25, 0, this.Width - 25, 0);
            graphicpath.AddArc(this.Width - 25, 0, 25, 25, 270, 90);
            graphicpath.AddLine(this.Width, 25, this.Width, this.Height - 25);
            graphicpath.AddArc(this.Width - 25, this.Height - 25, 25, 25, 0, 90);
            graphicpath.AddLine(this.Width - 25, this.Height, 25, this.Height);
            graphicpath.AddArc(0, this.Height - 25, 25, 25, 90, 90);
            graphicpath.CloseFigure();
            this.Region = new Region(graphicpath);
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case 0x84:
                    base.WndProc(ref m);
                    if ((int)m.Result == 0x1)
                        m.Result = (IntPtr)0x2;
                    return;
            }
            base.WndProc(ref m);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW = 0x20000;
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        private void roundedButton1_Click(object sender, EventArgs e)
        {
            _ = InvokeApiAsync("next", CMD);
        }

        private void roundedButton2_Click(object sender, EventArgs e)
        {
            _ = InvokeApiAsync("back", CMD);
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void roundedToggleButton2_CheckedChanged(object sender, EventArgs e)
        {
            this.TopMost = !this.TopMost;
        }

        private void roundedToggleButton1_CheckedChanged(object sender, EventArgs e)
        {
            isBindsActive = !isBindsActive;
        }

        private async Task InvokeApiAsync(string input, int mode)
        {
            var values = new Dictionary<string, string>
            {
                { "cmd", input },
                { "operation", mode.ToString() },
                { "key", "xxxxxx" },
            };

            var content = new FormUrlEncodedContent(values);

            var response = await client.PostAsync("xxxxx", content);

            var responseString = await response.Content.ReadAsStringAsync();

            await Console.Out.WriteLineAsync(responseString);
        }

        private void roundedButton3_Click(object sender, EventArgs e)
        {
            int value = trackBarCustom1.Value;

            _ = InvokeApiAsync($"volume {value}", CMD);
        }

        private void roundedButton4_Click(object sender, EventArgs e)
        {
            if (customTextBox1.Texts != null || customTextBox1.Texts != "")
            {
                _ = InvokeApiAsync($"search?{customTextBox1.Texts}", CMD);
            }
        }

        private void roundedButton5_Click(object sender, EventArgs e)
        {
            Controls controls = new Controls();
            controls.Show();
        }

        private void roundedButton8_Click(object sender, EventArgs e)
        {
            _ = InvokeApiAsync("loop", CMD);
        }

        private void roundedButton7_Click(object sender, EventArgs e)
        {
            _ = InvokeApiAsync("p10sec", CMD);
        }

        private void roundedButton6_Click(object sender, EventArgs e)
        {
            _ = InvokeApiAsync("m10sec", CMD);
        }

        private void roundedToggleButton3_CheckedChanged(object sender, EventArgs e)
        {
            isMoodActive = !isMoodActive;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                HttpClient client = new HttpClient();
                var result = client.GetStringAsync(@"xxxxxx").Result;

                string song = result.Split('#')[0];

                string time = result.Split('#')[1];

                label6.Text = $"Now Playing: {song}";

                label8.Text = $"{time}";

                DecideMood(song);

            }
            catch 
            { 
                //Environment.Exit(0);
            }
        }


        private void DecideMood(string song)
        {
            if (isMoodActive)
            {
                HttpClient client = new HttpClient();
                var result = client.GetStringAsync(@"xxxxxx").Result;
                dynamic data = JsonConvert.DeserializeObject(result);

                sadMode.Hide();
                discoMode.Hide();

                foreach (var item in data.disco)
                {
                    if (song.Contains(item.song.ToString()))
                    {                       
                        discoMode.Show();
                        return;
                    }
                }
                
                foreach (var item in data.sad)
                {
                    if (song.Contains(item.song.ToString()))
                    {
                        sadMode.Show();
                        return;
                    }
                }
            }
        }
    }

}
