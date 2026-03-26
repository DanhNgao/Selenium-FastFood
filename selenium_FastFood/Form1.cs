using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using selenium_FastFood.Automation;

namespace selenium_FastFood
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Shown += Form1_Shown;
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            BuildCaseButtons();
            LogLine("Ready. Click a testcase button.");
        }

        private void BuildCaseButtons()
        {
            flowCases.Controls.Clear();

            for (var i = 1; i <= 32; i++)
            {
                var id = $"TC_LOG_{i:00}";
                var btn = new Button
                {
                    Text = id,
                    Width = 170,
                    Height = 34,
                    Margin = new Padding(6),
                    Tag = id
                };

                btn.Click += async (s, e) =>
                {
                    var caseId = (string)((Button)s).Tag;
                    await RunOneAsync(caseId);
                };

                flowCases.Controls.Add(btn);
            }

            for (var i = 1; i <= 15; i++)
            {
                var id = $"TC_REG_{i:00}";
                var btn = new Button
                {
                    Text = id,
                    Width = 170,
                    Height = 34,
                    Margin = new Padding(6),
                    Tag = id,
                    BackColor = Color.AliceBlue
                };

                btn.Click += async (s, e) =>
                {
                    var caseId = (string)((Button)s).Tag;
                    await RunOneAsync(caseId);
                };

                flowCases.Controls.Add(btn);
            }

            for (var i = 1; i <= 8; i++)
            {
                var id = $"TC_FPW_{i:00}";
                var btn = new Button
                {
                    Text = id,
                    Width = 170,
                    Height = 34,
                    Margin = new Padding(6),
                    Tag = id,
                    BackColor = Color.LemonChiffon
                };

                btn.Click += async (s, e) =>
                {
                    var caseId = (string)((Button)s).Tag;
                    await RunOneAsync(caseId);
                };

                flowCases.Controls.Add(btn);
            }

            for (var i = 1; i <= 35; i++)
            {
                var id = $"TC_CRT_{i:00}";
                var btn = new Button
                {
                    Text = id,
                    Width = 170,
                    Height = 34,
                    Margin = new Padding(6),
                    Tag = id,
                    BackColor = Color.MistyRose
                };

                btn.Click += async (s, e) =>
                {
                    var caseId = (string)((Button)s).Tag;
                    await RunOneAsync(caseId);
                };

                flowCases.Controls.Add(btn);
            }
        }

        private string BaseUrl => (txtBaseUrl.Text ?? "").Trim();

        private async Task RunOneAsync(string caseId)
        {
            SetUiRunning(true, caseId);

            try
            {
                LogLine($"--- {caseId} START ---");
                var baseUrl = BaseUrl;

                var result = await Task.Run(() => LoginTestCases.Run(caseId, baseUrl, false));
                var status = result.ok ? "PASS" : "FAIL";
                LogLine($"{caseId} => {status} | {result.details}");
                LogLine($"--- {caseId} END ---");
            }
            catch (Exception ex)
            {
                LogLine($"{caseId} => ERROR | {ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                SetUiRunning(false, null);
            }
        }

        private void SetUiRunning(bool running, string caseId)
        {
            txtBaseUrl.Enabled = !running;
            flowCases.Enabled = !running;
            lblStatus.Text = running ? ("Running: " + caseId) : "Ready";
        }

        private void LogLine(string text)
        {
            if (txtLog.TextLength > 200_000)
            {
                txtLog.Clear();
            }
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }
    }
}
