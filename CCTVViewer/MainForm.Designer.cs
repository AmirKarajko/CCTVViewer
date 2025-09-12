namespace CCTVViewer
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cameraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.configurationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.addCameraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeCameraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.searchVideoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.cameraLayoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.singleViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quadView22ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cameraView44ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cameraView88ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.cameraToolStripMenuItem,
            this.cameraLayoutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(670, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(92, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // cameraToolStripMenuItem
            // 
            this.cameraToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.configurationToolStripMenuItem,
            this.toolStripSeparator2,
            this.addCameraToolStripMenuItem,
            this.removeCameraToolStripMenuItem,
            this.toolStripSeparator1,
            this.searchVideoToolStripMenuItem});
            this.cameraToolStripMenuItem.Name = "cameraToolStripMenuItem";
            this.cameraToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.cameraToolStripMenuItem.Text = "Camera";
            // 
            // configurationToolStripMenuItem
            // 
            this.configurationToolStripMenuItem.Name = "configurationToolStripMenuItem";
            this.configurationToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.configurationToolStripMenuItem.Text = "Configuration";
            this.configurationToolStripMenuItem.Click += new System.EventHandler(this.configurationToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(177, 6);
            // 
            // addCameraToolStripMenuItem
            // 
            this.addCameraToolStripMenuItem.Name = "addCameraToolStripMenuItem";
            this.addCameraToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.addCameraToolStripMenuItem.Text = "Add Camera";
            this.addCameraToolStripMenuItem.Click += new System.EventHandler(this.addCameraToolStripMenuItem_Click);
            // 
            // removeCameraToolStripMenuItem
            // 
            this.removeCameraToolStripMenuItem.Name = "removeCameraToolStripMenuItem";
            this.removeCameraToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.removeCameraToolStripMenuItem.Text = "Remove Camera";
            this.removeCameraToolStripMenuItem.Click += new System.EventHandler(this.removeCameraToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // searchVideoToolStripMenuItem
            // 
            this.searchVideoToolStripMenuItem.Name = "searchVideoToolStripMenuItem";
            this.searchVideoToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.searchVideoToolStripMenuItem.Text = "Search Video";
            this.searchVideoToolStripMenuItem.Click += new System.EventHandler(this.searchVideoToolStripMenuItem_Click);
            // 
            // tableLayoutPanel
            // 
            this.tableLayoutPanel.ColumnCount = 1;
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.Location = new System.Drawing.Point(0, 24);
            this.tableLayoutPanel.Name = "tableLayoutPanel";
            this.tableLayoutPanel.RowCount = 1;
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel.Size = new System.Drawing.Size(670, 289);
            this.tableLayoutPanel.TabIndex = 4;
            // 
            // cameraLayoutToolStripMenuItem
            // 
            this.cameraLayoutToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.singleViewToolStripMenuItem,
            this.quadView22ToolStripMenuItem,
            this.cameraView44ToolStripMenuItem,
            this.cameraView88ToolStripMenuItem});
            this.cameraLayoutToolStripMenuItem.Name = "cameraLayoutToolStripMenuItem";
            this.cameraLayoutToolStripMenuItem.Size = new System.Drawing.Size(99, 20);
            this.cameraLayoutToolStripMenuItem.Text = "Camera Layout";
            // 
            // singleViewToolStripMenuItem
            // 
            this.singleViewToolStripMenuItem.Name = "singleViewToolStripMenuItem";
            this.singleViewToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.singleViewToolStripMenuItem.Text = "Single View";
            this.singleViewToolStripMenuItem.Click += new System.EventHandler(this.singleViewToolStripMenuItem_Click);
            // 
            // quadView22ToolStripMenuItem
            // 
            this.quadView22ToolStripMenuItem.Name = "quadView22ToolStripMenuItem";
            this.quadView22ToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.quadView22ToolStripMenuItem.Text = "Quad View (2×2)";
            this.quadView22ToolStripMenuItem.Click += new System.EventHandler(this.quadView22ToolStripMenuItem_Click);
            // 
            // cameraView44ToolStripMenuItem
            // 
            this.cameraView44ToolStripMenuItem.Name = "cameraView44ToolStripMenuItem";
            this.cameraView44ToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.cameraView44ToolStripMenuItem.Text = "16-Camera View (4×4)";
            this.cameraView44ToolStripMenuItem.Click += new System.EventHandler(this.cameraView44ToolStripMenuItem_Click);
            // 
            // cameraView88ToolStripMenuItem
            // 
            this.cameraView88ToolStripMenuItem.Name = "cameraView88ToolStripMenuItem";
            this.cameraView88ToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.cameraView88ToolStripMenuItem.Text = "64-Camera View (8×8)";
            this.cameraView88ToolStripMenuItem.Click += new System.EventHandler(this.cameraView88ToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(670, 313);
            this.Controls.Add(this.tableLayoutPanel);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "CCTV Viewer";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cameraToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addCameraToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem removeCameraToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem searchVideoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem configurationToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem cameraLayoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem singleViewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quadView22ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cameraView44ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cameraView88ToolStripMenuItem;
    }
}

