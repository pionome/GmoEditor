namespace GmoEditor
{
    partial class TransformWindow
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.FileMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MovePanel = new System.Windows.Forms.Panel();
            this.MinimalizeBox = new FontAwesome.Sharp.IconPictureBox();
            this.ExitBox = new FontAwesome.Sharp.IconPictureBox();
            this.VersionLbl = new System.Windows.Forms.Label();
            this.MainPanel = new System.Windows.Forms.Panel();
            this.YesBtn = new System.Windows.Forms.Button();
            this.SclZTextBox = new System.Windows.Forms.TextBox();
            this.SclYTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SclXTextBox = new System.Windows.Forms.TextBox();
            this.RotZTextBox = new System.Windows.Forms.TextBox();
            this.RotYTextBox = new System.Windows.Forms.TextBox();
            this.RotationLbl = new System.Windows.Forms.Label();
            this.RotXTextBox = new System.Windows.Forms.TextBox();
            this.PosZTextBox = new System.Windows.Forms.TextBox();
            this.PosYTextBox = new System.Windows.Forms.TextBox();
            this.PosLbl = new System.Windows.Forms.Label();
            this.PosXTextBox = new System.Windows.Forms.TextBox();
            this.FileMenuStrip.SuspendLayout();
            this.MovePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MinimalizeBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBox)).BeginInit();
            this.MainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // FileMenuStrip
            // 
            this.FileMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.FileMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem});
            this.FileMenuStrip.Name = "FileMenuStrip";
            this.FileMenuStrip.Size = new System.Drawing.Size(220, 100);
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.newToolStripMenuItem.Size = new System.Drawing.Size(219, 24);
            this.newToolStripMenuItem.Text = "New";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openToolStripMenuItem.Size = new System.Drawing.Size(219, 24);
            this.openToolStripMenuItem.Text = "Open";
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(219, 24);
            this.saveToolStripMenuItem.Text = "Save";
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(219, 24);
            this.saveAsToolStripMenuItem.Text = "Save As";
            // 
            // MovePanel
            // 
            this.MovePanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MovePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.MovePanel.Controls.Add(this.MinimalizeBox);
            this.MovePanel.Controls.Add(this.ExitBox);
            this.MovePanel.Controls.Add(this.VersionLbl);
            this.MovePanel.Location = new System.Drawing.Point(0, 0);
            this.MovePanel.Name = "MovePanel";
            this.MovePanel.Size = new System.Drawing.Size(308, 34);
            this.MovePanel.TabIndex = 0;
            this.MovePanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MovePanel_MouseDown);
            // 
            // MinimalizeBox
            // 
            this.MinimalizeBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.MinimalizeBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.MinimalizeBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.MinimalizeBox.IconChar = FontAwesome.Sharp.IconChar.WindowMinimize;
            this.MinimalizeBox.IconColor = System.Drawing.Color.White;
            this.MinimalizeBox.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.MinimalizeBox.Location = new System.Drawing.Point(238, 0);
            this.MinimalizeBox.Name = "MinimalizeBox";
            this.MinimalizeBox.Size = new System.Drawing.Size(32, 32);
            this.MinimalizeBox.TabIndex = 5;
            this.MinimalizeBox.TabStop = false;
            this.MinimalizeBox.Click += new System.EventHandler(this.MinimalizeBox_Click);
            this.MinimalizeBox.MouseEnter += new System.EventHandler(this.IconHover);
            this.MinimalizeBox.MouseLeave += new System.EventHandler(this.IconHoverLeave);
            // 
            // ExitBox
            // 
            this.ExitBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ExitBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.ExitBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ExitBox.IconChar = FontAwesome.Sharp.IconChar.TimesRectangle;
            this.ExitBox.IconColor = System.Drawing.Color.White;
            this.ExitBox.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ExitBox.Location = new System.Drawing.Point(276, 0);
            this.ExitBox.Name = "ExitBox";
            this.ExitBox.Size = new System.Drawing.Size(32, 32);
            this.ExitBox.TabIndex = 3;
            this.ExitBox.TabStop = false;
            this.ExitBox.Click += new System.EventHandler(this.ExitBox_Click);
            this.ExitBox.MouseEnter += new System.EventHandler(this.IconHover);
            this.ExitBox.MouseLeave += new System.EventHandler(this.IconHoverLeave);
            // 
            // VersionLbl
            // 
            this.VersionLbl.BackColor = System.Drawing.Color.Transparent;
            this.VersionLbl.Dock = System.Windows.Forms.DockStyle.Top;
            this.VersionLbl.Enabled = false;
            this.VersionLbl.Location = new System.Drawing.Point(0, 0);
            this.VersionLbl.Name = "VersionLbl";
            this.VersionLbl.Size = new System.Drawing.Size(308, 34);
            this.VersionLbl.TabIndex = 6;
            this.VersionLbl.Text = "Tranform Editor";
            this.VersionLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainPanel.Controls.Add(this.YesBtn);
            this.MainPanel.Controls.Add(this.SclZTextBox);
            this.MainPanel.Controls.Add(this.SclYTextBox);
            this.MainPanel.Controls.Add(this.label1);
            this.MainPanel.Controls.Add(this.SclXTextBox);
            this.MainPanel.Controls.Add(this.RotZTextBox);
            this.MainPanel.Controls.Add(this.RotYTextBox);
            this.MainPanel.Controls.Add(this.RotationLbl);
            this.MainPanel.Controls.Add(this.RotXTextBox);
            this.MainPanel.Controls.Add(this.PosZTextBox);
            this.MainPanel.Controls.Add(this.PosYTextBox);
            this.MainPanel.Controls.Add(this.PosLbl);
            this.MainPanel.Controls.Add(this.PosXTextBox);
            this.MainPanel.Controls.Add(this.MovePanel);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainPanel.Location = new System.Drawing.Point(0, 0);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(308, 270);
            this.MainPanel.TabIndex = 4;
            // 
            // YesBtn
            // 
            this.YesBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.YesBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.YesBtn.FlatAppearance.BorderSize = 0;
            this.YesBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.YesBtn.ForeColor = System.Drawing.Color.White;
            this.YesBtn.Location = new System.Drawing.Point(99, 227);
            this.YesBtn.Name = "YesBtn";
            this.YesBtn.Size = new System.Drawing.Size(111, 35);
            this.YesBtn.TabIndex = 19;
            this.YesBtn.Text = "Apply";
            this.YesBtn.UseVisualStyleBackColor = false;
            this.YesBtn.Click += new System.EventHandler(this.YesBtn_Click);
            // 
            // SclZTextBox
            // 
            this.SclZTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.SclZTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SclZTextBox.ForeColor = System.Drawing.Color.White;
            this.SclZTextBox.Location = new System.Drawing.Point(210, 188);
            this.SclZTextBox.Name = "SclZTextBox";
            this.SclZTextBox.Size = new System.Drawing.Size(87, 27);
            this.SclZTextBox.TabIndex = 18;
            this.SclZTextBox.Text = "1.0";
            this.SclZTextBox.TextChanged += new System.EventHandler(this.TextBox_TextChanged1);
            // 
            // SclYTextBox
            // 
            this.SclYTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.SclYTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SclYTextBox.ForeColor = System.Drawing.Color.White;
            this.SclYTextBox.Location = new System.Drawing.Point(110, 188);
            this.SclYTextBox.Name = "SclYTextBox";
            this.SclYTextBox.Size = new System.Drawing.Size(87, 27);
            this.SclYTextBox.TabIndex = 17;
            this.SclYTextBox.Text = "1.0";
            this.SclYTextBox.TextChanged += new System.EventHandler(this.TextBox_TextChanged1);
            // 
            // label1
            // 
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(10, 159);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 26);
            this.label1.TabIndex = 16;
            this.label1.Text = "Scale:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SclXTextBox
            // 
            this.SclXTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.SclXTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SclXTextBox.ForeColor = System.Drawing.Color.White;
            this.SclXTextBox.Location = new System.Drawing.Point(10, 188);
            this.SclXTextBox.Name = "SclXTextBox";
            this.SclXTextBox.Size = new System.Drawing.Size(90, 27);
            this.SclXTextBox.TabIndex = 15;
            this.SclXTextBox.Text = "1.0";
            this.SclXTextBox.TextChanged += new System.EventHandler(this.TextBox_TextChanged1);
            // 
            // RotZTextBox
            // 
            this.RotZTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.RotZTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.RotZTextBox.ForeColor = System.Drawing.Color.White;
            this.RotZTextBox.Location = new System.Drawing.Point(210, 127);
            this.RotZTextBox.Name = "RotZTextBox";
            this.RotZTextBox.Size = new System.Drawing.Size(87, 27);
            this.RotZTextBox.TabIndex = 14;
            this.RotZTextBox.Text = "0.0";
            this.RotZTextBox.TextChanged += new System.EventHandler(this.TextBox_TextChanged0);
            // 
            // RotYTextBox
            // 
            this.RotYTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.RotYTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.RotYTextBox.ForeColor = System.Drawing.Color.White;
            this.RotYTextBox.Location = new System.Drawing.Point(110, 127);
            this.RotYTextBox.Name = "RotYTextBox";
            this.RotYTextBox.Size = new System.Drawing.Size(87, 27);
            this.RotYTextBox.TabIndex = 13;
            this.RotYTextBox.Text = "0.0";
            this.RotYTextBox.TextChanged += new System.EventHandler(this.TextBox_TextChanged0);
            // 
            // RotationLbl
            // 
            this.RotationLbl.ForeColor = System.Drawing.Color.White;
            this.RotationLbl.Location = new System.Drawing.Point(10, 98);
            this.RotationLbl.Name = "RotationLbl";
            this.RotationLbl.Size = new System.Drawing.Size(80, 26);
            this.RotationLbl.TabIndex = 12;
            this.RotationLbl.Text = "Rotation:";
            this.RotationLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // RotXTextBox
            // 
            this.RotXTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.RotXTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.RotXTextBox.ForeColor = System.Drawing.Color.White;
            this.RotXTextBox.Location = new System.Drawing.Point(10, 127);
            this.RotXTextBox.Name = "RotXTextBox";
            this.RotXTextBox.Size = new System.Drawing.Size(90, 27);
            this.RotXTextBox.TabIndex = 11;
            this.RotXTextBox.Text = "0.0";
            this.RotXTextBox.TextChanged += new System.EventHandler(this.TextBox_TextChanged0);
            // 
            // PosZTextBox
            // 
            this.PosZTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.PosZTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PosZTextBox.ForeColor = System.Drawing.Color.White;
            this.PosZTextBox.Location = new System.Drawing.Point(210, 67);
            this.PosZTextBox.Name = "PosZTextBox";
            this.PosZTextBox.Size = new System.Drawing.Size(87, 27);
            this.PosZTextBox.TabIndex = 10;
            this.PosZTextBox.Text = "0.0";
            this.PosZTextBox.TextChanged += new System.EventHandler(this.TextBox_TextChanged0);
            // 
            // PosYTextBox
            // 
            this.PosYTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.PosYTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PosYTextBox.ForeColor = System.Drawing.Color.White;
            this.PosYTextBox.Location = new System.Drawing.Point(110, 67);
            this.PosYTextBox.Name = "PosYTextBox";
            this.PosYTextBox.Size = new System.Drawing.Size(87, 27);
            this.PosYTextBox.TabIndex = 9;
            this.PosYTextBox.Text = "0.0";
            this.PosYTextBox.TextChanged += new System.EventHandler(this.TextBox_TextChanged0);
            // 
            // PosLbl
            // 
            this.PosLbl.ForeColor = System.Drawing.Color.White;
            this.PosLbl.Location = new System.Drawing.Point(10, 38);
            this.PosLbl.Name = "PosLbl";
            this.PosLbl.Size = new System.Drawing.Size(80, 26);
            this.PosLbl.TabIndex = 8;
            this.PosLbl.Text = "Position:";
            this.PosLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PosXTextBox
            // 
            this.PosXTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.PosXTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PosXTextBox.ForeColor = System.Drawing.Color.White;
            this.PosXTextBox.Location = new System.Drawing.Point(10, 67);
            this.PosXTextBox.Name = "PosXTextBox";
            this.PosXTextBox.Size = new System.Drawing.Size(90, 27);
            this.PosXTextBox.TabIndex = 6;
            this.PosXTextBox.Text = "0.0";
            this.PosXTextBox.TextChanged += new System.EventHandler(this.TextBox_TextChanged0);
            this.PosXTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBox_TextChanged0);
            // 
            // TransformWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ClientSize = new System.Drawing.Size(308, 270);
            this.Controls.Add(this.MainPanel);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "TransformWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GmoEditor";
            this.TopMost = true;
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.FileMenuStrip.ResumeLayout(false);
            this.MovePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MinimalizeBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBox)).EndInit();
            this.MainPanel.ResumeLayout(false);
            this.MainPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private ContextMenuStrip FileMenuStrip;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private Panel MovePanel;
        private FontAwesome.Sharp.IconPictureBox MinimalizeBox;
        private FontAwesome.Sharp.IconPictureBox ExitBox;
        private Label VersionLbl;
        private Panel MainPanel;
        private TextBox PosXTextBox;
        private Label PosLbl;
        private TextBox PosZTextBox;
        private TextBox PosYTextBox;
        private TextBox SclZTextBox;
        private TextBox SclYTextBox;
        private Label label1;
        private TextBox SclXTextBox;
        private TextBox RotZTextBox;
        private TextBox RotYTextBox;
        private Label RotationLbl;
        private TextBox RotXTextBox;
        private Button YesBtn;
    }
}