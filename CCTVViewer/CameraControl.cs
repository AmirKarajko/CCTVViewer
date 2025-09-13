using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace CCTVViewer
{
    public partial class CameraControl : UserControl
    {
        public string ipAddress;
        public int port;
        public int channel;
        public string username;
        public string password;

        public CameraControl()
        {
            InitializeComponent();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            // "http://192.168.0.18/cgi-bin/snapshot.cgi?chn=0&u=admin&p=admin"
            string cameraURL = "http://" + ipAddress + "/cgi-bin/snapshot.cgi?chn=" + channel + "&u=" + username + "&p=" + password;
            groupBox.Text = "Camera: " + channel;

            string exeDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string outputPath = Path.Combine(exeDirectory, channel + "_snapshot.png");

            try
            {
                using (WebClient client = new WebClient())
                {
                    client.DownloadDataCompleted += (s, ev) =>
                    {
                        if (ev.Error != null)
                        {
                            // MessageBox.Show("Error downloading image: " + ev.Error.Message);
                            return;
                        }

                        this.Invoke((MethodInvoker)delegate
                        {
                            try
                            {
                                using (MemoryStream ms = new MemoryStream(ev.Result))
                                {
                                    pictureBox.Image?.Dispose();

                                    Image img = Image.FromStream(ms);
                                    pictureBox.Image = new Bitmap(img);
                                    pictureBox.BackColor = Color.Black;
                                    pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                                }
                            }
                            catch (Exception ex)
                            {
                                // MessageBox.Show("Error loading image: " + ex.Message);
                            }
                        });

                        client.DownloadFileAsync(new Uri(cameraURL), outputPath);
                    };
                    client.DownloadDataAsync(new Uri(cameraURL));
                }
            }
            catch (Exception ex)
            {
                // MessageBox.Show("Error downloading image: " + ex.Message);
            }
        }

        private void pictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                contextMenuStrip1.Show(this, e.Location);
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Parent?.Controls.Remove(this);
        }

        private void copyImageToClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetImage(pictureBox.Image);
        }
    }
}
