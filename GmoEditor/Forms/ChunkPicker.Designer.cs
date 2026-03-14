namespace GmoEditor
{
    partial class ChunkPicker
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
            this.ChunkListBox = new System.Windows.Forms.ListBox();
            this.PickerPanel = new System.Windows.Forms.Panel();
            this.FileMenuStrip.SuspendLayout();
            this.MovePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MinimalizeBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBox)).BeginInit();
            this.MainPanel.SuspendLayout();
            this.PickerPanel.SuspendLayout();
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
            this.MovePanel.Size = new System.Drawing.Size(574, 34);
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
            this.MinimalizeBox.Location = new System.Drawing.Point(504, 0);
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
            this.ExitBox.Location = new System.Drawing.Point(542, 0);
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
            this.VersionLbl.Size = new System.Drawing.Size(574, 34);
            this.VersionLbl.TabIndex = 6;
            this.VersionLbl.Text = "GmoEditor";
            this.VersionLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainPanel.Controls.Add(this.MovePanel);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainPanel.Location = new System.Drawing.Point(0, 0);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(574, 348);
            this.MainPanel.TabIndex = 4;
            // 
            // YesBtn
            // 
            this.YesBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.YesBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.YesBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.YesBtn.FlatAppearance.BorderSize = 0;
            this.YesBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.YesBtn.ForeColor = System.Drawing.Color.White;
            this.YesBtn.Location = new System.Drawing.Point(493, 264);
            this.YesBtn.Name = "YesBtn";
            this.YesBtn.Size = new System.Drawing.Size(69, 35);
            this.YesBtn.TabIndex = 5;
            this.YesBtn.Text = "OK";
            this.YesBtn.UseVisualStyleBackColor = false;
            this.YesBtn.Click += new System.EventHandler(this.YesBtn_Click);
            // 
            // ChunkListBox
            // 
            this.ChunkListBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ChunkListBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ChunkListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ChunkListBox.ForeColor = System.Drawing.Color.White;
            this.ChunkListBox.FormattingEnabled = true;
            this.ChunkListBox.ItemHeight = 20;
            this.ChunkListBox.Location = new System.Drawing.Point(0, 0);
            this.ChunkListBox.Name = "ChunkListBox";
            this.ChunkListBox.Size = new System.Drawing.Size(574, 311);
            this.ChunkListBox.TabIndex = 1;
            // 
            // PickerPanel
            // 
            this.PickerPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PickerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.PickerPanel.Controls.Add(this.YesBtn);
            this.PickerPanel.Controls.Add(this.ChunkListBox);
            this.PickerPanel.Location = new System.Drawing.Point(0, 37);
            this.PickerPanel.Name = "PickerPanel";
            this.PickerPanel.Size = new System.Drawing.Size(574, 311);
            this.PickerPanel.TabIndex = 5;
            // 
            // ChunkPicker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ClientSize = new System.Drawing.Size(574, 348);
            this.Controls.Add(this.PickerPanel);
            this.Controls.Add(this.MainPanel);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.MinimumSize = new System.Drawing.Size(280, 238);
            this.Name = "ChunkPicker";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GmoEditor";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.RenderStateEditor_FormClosed);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.FileMenuStrip.ResumeLayout(false);
            this.MovePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MinimalizeBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBox)).EndInit();
            this.MainPanel.ResumeLayout(false);
            this.PickerPanel.ResumeLayout(false);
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
        private ListBox ChunkListBox;
        private Button YesBtn;
        private Panel PickerPanel;
    }
}