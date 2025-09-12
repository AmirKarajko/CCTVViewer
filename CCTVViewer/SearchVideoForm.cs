using System;
using System.Net.Http;
using System.Windows.Forms;
using System.Xml;

namespace CCTVViewer
{
    public partial class SearchVideoForm : Form
    {
        private readonly string cameraIP = Properties.Settings.Default.IP;
        private readonly string username = Properties.Settings.Default.Username;
        private readonly string password = Properties.Settings.Default.Password;
        private readonly string baseDownloadUrl;

        public SearchVideoForm()
        {
            InitializeComponent();

            baseDownloadUrl = "http://" + cameraIP + "/cgi-bin/flv.cgi";

            InitializeDataGridView();

            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        }

        private void InitializeDataGridView()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = false;

            var channelCol = new DataGridViewTextBoxColumn { Name = "Channel", HeaderText = "Channel", ReadOnly = true };
            var timeRangeCol = new DataGridViewTextBoxColumn { Name = "TimeRange", HeaderText = "Time Range", ReadOnly = true };

            var urlCol = new DataGridViewTextBoxColumn
            {
                Name = "DownloadUrl",
                HeaderText = "Download URL",
                Visible = false
            };

            var buttonCol = new DataGridViewButtonColumn
            {
                Name = "DownloadButton",
                HeaderText = "Action",
                Text = "Download",
                UseColumnTextForButtonValue = true,
                ReadOnly = false
            };

            dataGridView1.Columns.AddRange(channelCol, timeRangeCol, urlCol, buttonCol);

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = false; // Buttons require editable grid but set readonly per column
        }

        private async void searchButton_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePicker1.Value.Date;
            string dateStr = selectedDate.ToString("yyyy-MM-dd");
            string beginTime = "0:0:0";
            string endTime = "23:59:59";

            string rawXml = $"<juan ver=\"0\" squ=\"abcdef\" dir=\"0\" enc=\"1\">" +
                            $"<recsearch usr=\"{username}\" pwd=\"{password}\" channels=\"15\" types=\"15\" " +
                            $"date=\"{dateStr}\" begin=\"{beginTime}\" end=\"{endTime}\" " +
                            $"session_index=\"0\" session_count=\"10\"/></juan>";

            // Use Uri.EscapeDataString instead of HttpUtility.UrlEncode
            string encodedXml = Uri.EscapeDataString(rawXml);
            string url = $"http://{cameraIP}/cgi-bin/gw.cgi?xml={encodedXml}";

            dataGridView1.Rows.Clear();

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string responseXml = await client.GetStringAsync(url);

                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(responseXml);

                    XmlNodeList sNodes = xmlDoc.SelectNodes("//s");

                    if (sNodes != null && sNodes.Count > 0)
                    {
                        Random rndGen = new Random();

                        foreach (XmlNode sNode in sNodes)
                        {
                            string data = sNode.InnerText?.Trim();
                            string[] parts = data.Split('|');

                            if (parts.Length >= 6)
                            {
                                string channel = parts[0];
                                string recordId = parts[1];

                                if (long.TryParse(parts[4], out long startTimestamp) &&
                                    long.TryParse(parts[5], out long endTimestamp))
                                {
                                    DateTime startTimeParsed = DateTimeOffset.FromUnixTimeSeconds(startTimestamp).LocalDateTime;
                                    DateTime endTimeParsed = DateTimeOffset.FromUnixTimeSeconds(endTimestamp).LocalDateTime;

                                    string downloadUrl = $"{baseDownloadUrl}?u={username}&p={password}&mode=time&chn={channel}" +
                                                         $"&begin={startTimestamp}&end={endTimestamp}&download=1&rnd={rndGen.NextDouble():F16}";

                                    int rowIndex = dataGridView1.Rows.Add();
                                    var row = dataGridView1.Rows[rowIndex];

                                    row.Cells["Channel"].Value = $"Channel {channel}";
                                    row.Cells["TimeRange"].Value = $"{startTimeParsed:HH:mm:ss} - {endTimeParsed:HH:mm:ss}";
                                    row.Cells["DownloadUrl"].Value = downloadUrl;
                                }
                                else
                                {
                                    dataGridView1.Rows.Add($"Channel {channel}", "Invalid timestamps", "");
                                }
                            }
                            else
                            {
                                dataGridView1.Rows.Add("Unexpected data format", data, "");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("No <s> elements found in the response XML.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "DownloadButton")
            {
                string url = dataGridView1.Rows[e.RowIndex].Cells["DownloadUrl"].Value?.ToString();
                if (!string.IsNullOrEmpty(url))
                {
                    using (SaveFileDialog sfd = new SaveFileDialog())
                    {
                        // Suggest a default file name based on Channel and timestamp (optional)
                        string channel = dataGridView1.Rows[e.RowIndex].Cells["Channel"].Value?.ToString() ?? "video";
                        string timeRange = dataGridView1.Rows[e.RowIndex].Cells["TimeRange"].Value?.ToString()?.Replace(":", "-").Replace(" ", "_") ?? "";

                        sfd.FileName = $"{channel}_{timeRange}.flv"; // or .mp4 depending on format
                        sfd.Filter = "Video files (*.flv;*.mp4)|*.flv;*.mp4|All files (*.*)|*.*";
                        sfd.Title = "Save Video File";

                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            try
                            {
                                using (var webClient = new System.Net.WebClient())
                                {
                                    // Optional: You can hook up events for progress here if needed
                                    await webClient.DownloadFileTaskAsync(new Uri(url), sfd.FileName);
                                }
                                MessageBox.Show("Download completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Download failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }

    }
}
