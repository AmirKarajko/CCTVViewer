using System.Windows.Forms;

namespace CCTVViewer
{
    public partial class AddCameraForm : Form
    {
        public int channel = 0;

        public AddCameraForm()
        {
            InitializeComponent();
        }

        private void channelTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void channelTextBox_TextChanged(object sender, System.EventArgs e)
        {
            int parsedChannel;
            if (int.TryParse(channelTextBox.Text, out parsedChannel))
            {
                channel = parsedChannel;
            }
        }
    }
}
