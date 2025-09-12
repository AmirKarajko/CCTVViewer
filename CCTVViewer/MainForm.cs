using System;
using System.Windows.Forms;

namespace CCTVViewer
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void addCameraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddCameraForm addCameraForm = new AddCameraForm();
            addCameraForm.ShowDialog();

            if (addCameraForm.DialogResult == DialogResult.OK)
            {
                int columns = 0;

                if (tableLayoutPanel.Controls.Count < 3)
                {
                    columns = tableLayoutPanel.Controls.Count + 1;
                }
                else
                {
                    columns = 3;
                }

                int index = tableLayoutPanel.Controls.Count;
                int row = index / columns;
                int col = index % columns;

                if (tableLayoutPanel.ColumnCount != columns)
                {
                    tableLayoutPanel.ColumnCount = columns;
                    tableLayoutPanel.ColumnStyles.Clear();
                    for (int i = 0; i < columns; i++)
                        tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
                }

                if (row >= tableLayoutPanel.RowCount)
                    tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

                var camera = new CameraControl {
                    ipAddress = addCameraForm.ipAddress,
                    port = addCameraForm.port,
                    channel = addCameraForm.channel,
                    username = addCameraForm.username,
                    password = addCameraForm.password,
                    Dock = DockStyle.Fill
                };
                tableLayoutPanel.Controls.Add(camera, col, row);
            }
        }

        private void removeCameraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tableLayoutPanel.Controls.Count > 0)
            {
                var lastControl = tableLayoutPanel.Controls[tableLayoutPanel.Controls.Count - 1];
                tableLayoutPanel.Controls.Remove(lastControl);
                lastControl.Dispose();                
            }
        }

        private void searchVideoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchVideoForm searchVideoForm = new SearchVideoForm();
            searchVideoForm.Show();
        }
    }
}
