using System;
using System.Drawing;
using System.Windows.Forms;

namespace CCTVViewer
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            ToggleAddCameraButtonInTableLayoutPanel();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void addCameraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAddCameraForm();
        }

        private void ShowAddCameraForm()
        {
            using (var addCameraForm = new AddCameraForm())
            {
                var result = addCameraForm.ShowDialog();

                if (addCameraForm.DialogResult == DialogResult.OK)
                {
                    var camera = new CameraControl
                    {
                        ipAddress = Properties.Settings.Default.IP,
                        port = Properties.Settings.Default.Port,
                        channel = addCameraForm.channel,
                        username = Properties.Settings.Default.Username,
                        password = Properties.Settings.Default.Password,
                        Dock = DockStyle.Fill
                    };
                    tableLayoutPanel.Controls.Add(camera);

                    updateCameraLayout(Properties.Settings.Default.Camera_GridSize);
                }
            }
        }

        private void removeCameraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tableLayoutPanel.Controls.Count > 0)
            {
                var lastControl = tableLayoutPanel.Controls[tableLayoutPanel.Controls.Count - 1];
                tableLayoutPanel.Controls.Remove(lastControl);
                lastControl.Dispose();
                updateCameraLayout(Properties.Settings.Default.Camera_GridSize);
            }
        }

        private void searchVideoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchVideoForm searchVideoForm = new SearchVideoForm();
            searchVideoForm.Show();
        }

        private void configurationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CameraConfigForm cameraConfigControl = new CameraConfigForm();
            cameraConfigControl.ShowDialog();

            if (cameraConfigControl.DialogResult == DialogResult.OK)
            {
                Properties.Settings.Default.IP = cameraConfigControl.ip;
                Properties.Settings.Default.Port = cameraConfigControl.port;
                Properties.Settings.Default.Username = cameraConfigControl.username;
                Properties.Settings.Default.Password = cameraConfigControl.password;
                Properties.Settings.Default.Save();
            }
        }

        private void updateCameraLayout(int gridSize)
        {
            ToggleAddCameraButtonInTableLayoutPanel();

            if (gridSize <= 0) gridSize = 1;

            int controlCount = tableLayoutPanel.Controls.Count;
            if (controlCount == 0)
            {
                tableLayoutPanel.RowCount = 0;
                tableLayoutPanel.ColumnCount = 0;
                tableLayoutPanel.RowStyles.Clear();
                tableLayoutPanel.ColumnStyles.Clear();
                return;
            }

            int columns = gridSize;
            int rows = (int)Math.Ceiling((double)controlCount / columns);

            tableLayoutPanel.ColumnCount = columns;
            tableLayoutPanel.RowCount = rows;

            tableLayoutPanel.ColumnStyles.Clear();
            for (int i = 0; i < columns; i++)
            {
                tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
            }

            tableLayoutPanel.RowStyles.Clear();
            for (int i = 0; i < rows; i++)
            {
                tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));
            }

            for (int i = 0; i < controlCount; i++)
            {
                int row = i / columns;
                int col = i % columns;
                tableLayoutPanel.SetRow(tableLayoutPanel.Controls[i], row);
                tableLayoutPanel.SetColumn(tableLayoutPanel.Controls[i], col);
            }
        }

        private void singleViewToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            updateCameraLayout(1);
            Properties.Settings.Default.Camera_GridSize = 1;
            Properties.Settings.Default.Save();
        }

        private void quadView22ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            updateCameraLayout(2);
            Properties.Settings.Default.Camera_GridSize = 2;
            Properties.Settings.Default.Save();
        }

        private void cameraView44ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            updateCameraLayout(4);
            Properties.Settings.Default.Camera_GridSize = 4;
            Properties.Settings.Default.Save();
        }

        private void cameraView88ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            updateCameraLayout(8);
            Properties.Settings.Default.Camera_GridSize = 8;
            Properties.Settings.Default.Save();
        }

        private void ToggleAddCameraButtonInTableLayoutPanel()
        {
            if (tableLayoutPanel.Controls.Count == 0)
            {
                Button addCameraButton = new Button();
                addCameraButton.Text = "Add Camera";
                addCameraButton.Size = new Size(200, 60);
                addCameraButton.Margin = new Padding(0);
                addCameraButton.Dock = DockStyle.None;
                addCameraButton.Anchor = AnchorStyles.None;

                addCameraButton.Click += (s, e) => ShowAddCameraForm();

                tableLayoutPanel.Controls.Add(addCameraButton);
                return;
            }

            foreach (Control ctrl in tableLayoutPanel.Controls)
            {
                if (ctrl is Button addCameraButton && addCameraButton.Text == "Add Camera")
                {
                    tableLayoutPanel.Controls.Remove(addCameraButton);
                    addCameraButton.Dispose();
                    break;
                }
            }
        }

    }
}