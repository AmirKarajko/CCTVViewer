using System.Windows.Forms;

namespace CCTVViewer
{
    public partial class AddCameraForm : Form
    {
        public string ipAddress
        {
            get { return ipTextBox.Text; }
        }

        public int port
        {
            get
            {
                if (int.TryParse(portTextBox.Text, out int portValue))
                {
                    return portValue;
                }
                return 80; // Default port
            }
        }

        public int channel
        {
            get
            {
                if (int.TryParse(channelTextBox.Text, out int channelValue))
                {
                    return channelValue;
                }
                return 0; // Default channel
            }
        }

        public string username
        {
            get { return usernameTextBox.Text; }
        }

        public string password
        {
            get { return passwordTextBox.Text; }
        }

        public AddCameraForm()
        {
            InitializeComponent();
        }
    }
}
