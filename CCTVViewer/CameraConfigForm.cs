using System.Windows.Forms;

namespace CCTVViewer
{
    public partial class CameraConfigForm : Form
    {
        public string ip;
        public int port;
        public string username;
        public string password;

        public CameraConfigForm()
        {
            InitializeComponent();

            ipTextBox.Text = Properties.Settings.Default.IP;
            portTextBox.Text = Properties.Settings.Default.Port.ToString();
            usernameTextBox.Text = Properties.Settings.Default.Username;
            passwordTextBox.Text = Properties.Settings.Default.Password;
        }

        private void ipTextBox_TextChanged(object sender, System.EventArgs e)
        {
            ip = ipTextBox.Text;
        }

        private void portTextBox_TextChanged(object sender, System.EventArgs e)
        {
            port = int.TryParse(portTextBox.Text, out int p) ? p : 0;
        }

        private void usernameTextBox_TextChanged(object sender, System.EventArgs e)
        {
            username = usernameTextBox.Text;
        }

        private void passwordTextBox_TextChanged(object sender, System.EventArgs e)
        {
            password = passwordTextBox.Text;
        }
    }
}
