namespace GmoEditor
{
    partial class RenderStateEditor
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
            this.FlipNormalPnl = new System.Windows.Forms.Panel();
            this.FlipNormalNum = new System.Windows.Forms.NumericUpDown();
            this.FlipNormalChk = new System.Windows.Forms.CheckBox();
            this.FlipFacePnl = new System.Windows.Forms.Panel();
            this.FlipFaceNum = new System.Windows.Forms.NumericUpDown();
            this.FlipFaceChk = new System.Windows.Forms.CheckBox();
            this.AlphaMaskPnl = new System.Windows.Forms.Panel();
            this.AlphaMaskNum = new System.Windows.Forms.NumericUpDown();
            this.AlphaMaskChk = new System.Windows.Forms.CheckBox();
            this.AlphaTestPnl = new System.Windows.Forms.Panel();
            this.AlphaTestNum = new System.Windows.Forms.NumericUpDown();
            this.AlphaTestChk = new System.Windows.Forms.CheckBox();
            this.DepthMaskPnl = new System.Windows.Forms.Panel();
            this.DepthMaskNum = new System.Windows.Forms.NumericUpDown();
            this.DepthMaskChk = new System.Windows.Forms.CheckBox();
            this.DepthTestPnl = new System.Windows.Forms.Panel();
            this.DepthTestNum = new System.Windows.Forms.NumericUpDown();
            this.DepthTestChk = new System.Windows.Forms.CheckBox();
            this.CullFacePnl = new System.Windows.Forms.Panel();
            this.CullFaceNum = new System.Windows.Forms.NumericUpDown();
            this.CullFaceChk = new System.Windows.Forms.CheckBox();
            this.TexturePnl = new System.Windows.Forms.Panel();
            this.TextureNum = new System.Windows.Forms.NumericUpDown();
            this.TextureChk = new System.Windows.Forms.CheckBox();
            this.FogPnl = new System.Windows.Forms.Panel();
            this.FogNum = new System.Windows.Forms.NumericUpDown();
            this.FogChk = new System.Windows.Forms.CheckBox();
            this.LightingPnl = new System.Windows.Forms.Panel();
            this.LightingNum = new System.Windows.Forms.NumericUpDown();
            this.LightingChk = new System.Windows.Forms.CheckBox();
            this.FileMenuStrip.SuspendLayout();
            this.MovePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MinimalizeBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBox)).BeginInit();
            this.MainPanel.SuspendLayout();
            this.FlipNormalPnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FlipNormalNum)).BeginInit();
            this.FlipFacePnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FlipFaceNum)).BeginInit();
            this.AlphaMaskPnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AlphaMaskNum)).BeginInit();
            this.AlphaTestPnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AlphaTestNum)).BeginInit();
            this.DepthMaskPnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DepthMaskNum)).BeginInit();
            this.DepthTestPnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DepthTestNum)).BeginInit();
            this.CullFacePnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CullFaceNum)).BeginInit();
            this.TexturePnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TextureNum)).BeginInit();
            this.FogPnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FogNum)).BeginInit();
            this.LightingPnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LightingNum)).BeginInit();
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
            this.MovePanel.Size = new System.Drawing.Size(402, 34);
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
            this.MinimalizeBox.Location = new System.Drawing.Point(332, 0);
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
            this.ExitBox.Location = new System.Drawing.Point(370, 0);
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
            this.VersionLbl.Size = new System.Drawing.Size(402, 34);
            this.VersionLbl.TabIndex = 6;
            this.VersionLbl.Text = "RenderState Editor";
            this.VersionLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainPanel.Controls.Add(this.FlipNormalPnl);
            this.MainPanel.Controls.Add(this.FlipFacePnl);
            this.MainPanel.Controls.Add(this.AlphaMaskPnl);
            this.MainPanel.Controls.Add(this.AlphaTestPnl);
            this.MainPanel.Controls.Add(this.DepthMaskPnl);
            this.MainPanel.Controls.Add(this.DepthTestPnl);
            this.MainPanel.Controls.Add(this.CullFacePnl);
            this.MainPanel.Controls.Add(this.TexturePnl);
            this.MainPanel.Controls.Add(this.FogPnl);
            this.MainPanel.Controls.Add(this.LightingPnl);
            this.MainPanel.Controls.Add(this.MovePanel);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainPanel.Location = new System.Drawing.Point(0, 0);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(402, 191);
            this.MainPanel.TabIndex = 4;
            // 
            // FlipNormalPnl
            // 
            this.FlipNormalPnl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.FlipNormalPnl.Controls.Add(this.FlipNormalNum);
            this.FlipNormalPnl.Controls.Add(this.FlipNormalChk);
            this.FlipNormalPnl.Location = new System.Drawing.Point(210, 156);
            this.FlipNormalPnl.Name = "FlipNormalPnl";
            this.FlipNormalPnl.Size = new System.Drawing.Size(178, 24);
            this.FlipNormalPnl.TabIndex = 5;
            // 
            // FlipNormalNum
            // 
            this.FlipNormalNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.FlipNormalNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FlipNormalNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FlipNormalNum.Enabled = false;
            this.FlipNormalNum.ForeColor = System.Drawing.Color.White;
            this.FlipNormalNum.Location = new System.Drawing.Point(127, 0);
            this.FlipNormalNum.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.FlipNormalNum.Name = "FlipNormalNum";
            this.FlipNormalNum.Size = new System.Drawing.Size(51, 23);
            this.FlipNormalNum.TabIndex = 1;
            this.FlipNormalNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.FlipNormalNum.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // FlipNormalChk
            // 
            this.FlipNormalChk.Dock = System.Windows.Forms.DockStyle.Left;
            this.FlipNormalChk.ForeColor = System.Drawing.Color.DimGray;
            this.FlipNormalChk.Location = new System.Drawing.Point(0, 0);
            this.FlipNormalChk.Name = "FlipNormalChk";
            this.FlipNormalChk.Size = new System.Drawing.Size(127, 24);
            this.FlipNormalChk.TabIndex = 0;
            this.FlipNormalChk.Text = "FLIP_NORMAL";
            this.FlipNormalChk.UseVisualStyleBackColor = true;
            this.FlipNormalChk.CheckedChanged += new System.EventHandler(this.FlipNormalChk_CheckedChanged);
            // 
            // FlipFacePnl
            // 
            this.FlipFacePnl.Controls.Add(this.FlipFaceNum);
            this.FlipFacePnl.Controls.Add(this.FlipFaceChk);
            this.FlipFacePnl.Location = new System.Drawing.Point(12, 157);
            this.FlipFacePnl.Name = "FlipFacePnl";
            this.FlipFacePnl.Size = new System.Drawing.Size(178, 24);
            this.FlipFacePnl.TabIndex = 4;
            // 
            // FlipFaceNum
            // 
            this.FlipFaceNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.FlipFaceNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FlipFaceNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FlipFaceNum.Enabled = false;
            this.FlipFaceNum.ForeColor = System.Drawing.Color.White;
            this.FlipFaceNum.Location = new System.Drawing.Point(127, 0);
            this.FlipFaceNum.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.FlipFaceNum.Name = "FlipFaceNum";
            this.FlipFaceNum.Size = new System.Drawing.Size(51, 23);
            this.FlipFaceNum.TabIndex = 1;
            this.FlipFaceNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.FlipFaceNum.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // FlipFaceChk
            // 
            this.FlipFaceChk.Dock = System.Windows.Forms.DockStyle.Left;
            this.FlipFaceChk.ForeColor = System.Drawing.Color.DimGray;
            this.FlipFaceChk.Location = new System.Drawing.Point(0, 0);
            this.FlipFaceChk.Name = "FlipFaceChk";
            this.FlipFaceChk.Size = new System.Drawing.Size(127, 24);
            this.FlipFaceChk.TabIndex = 0;
            this.FlipFaceChk.Text = "FLIP_FACE";
            this.FlipFaceChk.UseVisualStyleBackColor = true;
            this.FlipFaceChk.CheckedChanged += new System.EventHandler(this.FlipFaceChk_CheckedChanged);
            // 
            // AlphaMaskPnl
            // 
            this.AlphaMaskPnl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.AlphaMaskPnl.Controls.Add(this.AlphaMaskNum);
            this.AlphaMaskPnl.Controls.Add(this.AlphaMaskChk);
            this.AlphaMaskPnl.Location = new System.Drawing.Point(210, 128);
            this.AlphaMaskPnl.Name = "AlphaMaskPnl";
            this.AlphaMaskPnl.Size = new System.Drawing.Size(178, 24);
            this.AlphaMaskPnl.TabIndex = 3;
            // 
            // AlphaMaskNum
            // 
            this.AlphaMaskNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.AlphaMaskNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.AlphaMaskNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AlphaMaskNum.Enabled = false;
            this.AlphaMaskNum.ForeColor = System.Drawing.Color.White;
            this.AlphaMaskNum.Location = new System.Drawing.Point(127, 0);
            this.AlphaMaskNum.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.AlphaMaskNum.Name = "AlphaMaskNum";
            this.AlphaMaskNum.Size = new System.Drawing.Size(51, 23);
            this.AlphaMaskNum.TabIndex = 1;
            this.AlphaMaskNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // AlphaMaskChk
            // 
            this.AlphaMaskChk.Dock = System.Windows.Forms.DockStyle.Left;
            this.AlphaMaskChk.ForeColor = System.Drawing.Color.DimGray;
            this.AlphaMaskChk.Location = new System.Drawing.Point(0, 0);
            this.AlphaMaskChk.Name = "AlphaMaskChk";
            this.AlphaMaskChk.Size = new System.Drawing.Size(127, 24);
            this.AlphaMaskChk.TabIndex = 0;
            this.AlphaMaskChk.Text = "ALPHA_MASK";
            this.AlphaMaskChk.UseVisualStyleBackColor = true;
            this.AlphaMaskChk.CheckedChanged += new System.EventHandler(this.AlphaMaskChk_CheckedChanged);
            // 
            // AlphaTestPnl
            // 
            this.AlphaTestPnl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.AlphaTestPnl.Controls.Add(this.AlphaTestNum);
            this.AlphaTestPnl.Controls.Add(this.AlphaTestChk);
            this.AlphaTestPnl.Location = new System.Drawing.Point(210, 98);
            this.AlphaTestPnl.Name = "AlphaTestPnl";
            this.AlphaTestPnl.Size = new System.Drawing.Size(178, 24);
            this.AlphaTestPnl.TabIndex = 3;
            // 
            // AlphaTestNum
            // 
            this.AlphaTestNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.AlphaTestNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.AlphaTestNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AlphaTestNum.Enabled = false;
            this.AlphaTestNum.ForeColor = System.Drawing.Color.White;
            this.AlphaTestNum.Location = new System.Drawing.Point(127, 0);
            this.AlphaTestNum.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.AlphaTestNum.Name = "AlphaTestNum";
            this.AlphaTestNum.Size = new System.Drawing.Size(51, 23);
            this.AlphaTestNum.TabIndex = 1;
            this.AlphaTestNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // AlphaTestChk
            // 
            this.AlphaTestChk.Dock = System.Windows.Forms.DockStyle.Left;
            this.AlphaTestChk.ForeColor = System.Drawing.Color.DimGray;
            this.AlphaTestChk.Location = new System.Drawing.Point(0, 0);
            this.AlphaTestChk.Name = "AlphaTestChk";
            this.AlphaTestChk.Size = new System.Drawing.Size(127, 24);
            this.AlphaTestChk.TabIndex = 0;
            this.AlphaTestChk.Text = "ALPHA_TEST";
            this.AlphaTestChk.UseVisualStyleBackColor = true;
            this.AlphaTestChk.CheckedChanged += new System.EventHandler(this.AlphaTestChk_CheckedChanged);
            // 
            // DepthMaskPnl
            // 
            this.DepthMaskPnl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.DepthMaskPnl.Controls.Add(this.DepthMaskNum);
            this.DepthMaskPnl.Controls.Add(this.DepthMaskChk);
            this.DepthMaskPnl.Location = new System.Drawing.Point(210, 69);
            this.DepthMaskPnl.Name = "DepthMaskPnl";
            this.DepthMaskPnl.Size = new System.Drawing.Size(178, 24);
            this.DepthMaskPnl.TabIndex = 3;
            // 
            // DepthMaskNum
            // 
            this.DepthMaskNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.DepthMaskNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DepthMaskNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DepthMaskNum.Enabled = false;
            this.DepthMaskNum.ForeColor = System.Drawing.Color.White;
            this.DepthMaskNum.Location = new System.Drawing.Point(127, 0);
            this.DepthMaskNum.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.DepthMaskNum.Name = "DepthMaskNum";
            this.DepthMaskNum.Size = new System.Drawing.Size(51, 23);
            this.DepthMaskNum.TabIndex = 1;
            this.DepthMaskNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // DepthMaskChk
            // 
            this.DepthMaskChk.Dock = System.Windows.Forms.DockStyle.Left;
            this.DepthMaskChk.ForeColor = System.Drawing.Color.DimGray;
            this.DepthMaskChk.Location = new System.Drawing.Point(0, 0);
            this.DepthMaskChk.Name = "DepthMaskChk";
            this.DepthMaskChk.Size = new System.Drawing.Size(127, 24);
            this.DepthMaskChk.TabIndex = 0;
            this.DepthMaskChk.Text = "DEPTH_MASK";
            this.DepthMaskChk.UseVisualStyleBackColor = true;
            this.DepthMaskChk.CheckedChanged += new System.EventHandler(this.DepthMaskChk_CheckedChanged);
            // 
            // DepthTestPnl
            // 
            this.DepthTestPnl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.DepthTestPnl.Controls.Add(this.DepthTestNum);
            this.DepthTestPnl.Controls.Add(this.DepthTestChk);
            this.DepthTestPnl.Location = new System.Drawing.Point(210, 41);
            this.DepthTestPnl.Name = "DepthTestPnl";
            this.DepthTestPnl.Size = new System.Drawing.Size(178, 24);
            this.DepthTestPnl.TabIndex = 3;
            // 
            // DepthTestNum
            // 
            this.DepthTestNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.DepthTestNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DepthTestNum.Dock = System.Windows.Forms.DockStyle.Right;
            this.DepthTestNum.Enabled = false;
            this.DepthTestNum.ForeColor = System.Drawing.Color.White;
            this.DepthTestNum.Location = new System.Drawing.Point(127, 0);
            this.DepthTestNum.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.DepthTestNum.Name = "DepthTestNum";
            this.DepthTestNum.Size = new System.Drawing.Size(51, 23);
            this.DepthTestNum.TabIndex = 1;
            this.DepthTestNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // DepthTestChk
            // 
            this.DepthTestChk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DepthTestChk.ForeColor = System.Drawing.Color.DimGray;
            this.DepthTestChk.Location = new System.Drawing.Point(0, 0);
            this.DepthTestChk.Name = "DepthTestChk";
            this.DepthTestChk.Size = new System.Drawing.Size(178, 24);
            this.DepthTestChk.TabIndex = 0;
            this.DepthTestChk.Text = "DEPTH_TEST";
            this.DepthTestChk.UseVisualStyleBackColor = true;
            this.DepthTestChk.CheckedChanged += new System.EventHandler(this.DepthTestChk_CheckedChanged);
            // 
            // CullFacePnl
            // 
            this.CullFacePnl.Controls.Add(this.CullFaceNum);
            this.CullFacePnl.Controls.Add(this.CullFaceChk);
            this.CullFacePnl.Location = new System.Drawing.Point(12, 128);
            this.CullFacePnl.Name = "CullFacePnl";
            this.CullFacePnl.Size = new System.Drawing.Size(178, 24);
            this.CullFacePnl.TabIndex = 3;
            // 
            // CullFaceNum
            // 
            this.CullFaceNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.CullFaceNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.CullFaceNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CullFaceNum.Enabled = false;
            this.CullFaceNum.ForeColor = System.Drawing.Color.White;
            this.CullFaceNum.Location = new System.Drawing.Point(127, 0);
            this.CullFaceNum.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.CullFaceNum.Name = "CullFaceNum";
            this.CullFaceNum.Size = new System.Drawing.Size(51, 23);
            this.CullFaceNum.TabIndex = 1;
            this.CullFaceNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // CullFaceChk
            // 
            this.CullFaceChk.Dock = System.Windows.Forms.DockStyle.Left;
            this.CullFaceChk.ForeColor = System.Drawing.Color.DimGray;
            this.CullFaceChk.Location = new System.Drawing.Point(0, 0);
            this.CullFaceChk.Name = "CullFaceChk";
            this.CullFaceChk.Size = new System.Drawing.Size(127, 24);
            this.CullFaceChk.TabIndex = 0;
            this.CullFaceChk.Text = "CULL_FACE";
            this.CullFaceChk.UseVisualStyleBackColor = true;
            this.CullFaceChk.CheckedChanged += new System.EventHandler(this.CullFaceChk_CheckedChanged);
            // 
            // TexturePnl
            // 
            this.TexturePnl.Controls.Add(this.TextureNum);
            this.TexturePnl.Controls.Add(this.TextureChk);
            this.TexturePnl.Location = new System.Drawing.Point(12, 98);
            this.TexturePnl.Name = "TexturePnl";
            this.TexturePnl.Size = new System.Drawing.Size(178, 24);
            this.TexturePnl.TabIndex = 3;
            // 
            // TextureNum
            // 
            this.TextureNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.TextureNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TextureNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TextureNum.Enabled = false;
            this.TextureNum.ForeColor = System.Drawing.Color.White;
            this.TextureNum.Location = new System.Drawing.Point(127, 0);
            this.TextureNum.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.TextureNum.Name = "TextureNum";
            this.TextureNum.Size = new System.Drawing.Size(51, 23);
            this.TextureNum.TabIndex = 1;
            this.TextureNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // TextureChk
            // 
            this.TextureChk.Dock = System.Windows.Forms.DockStyle.Left;
            this.TextureChk.ForeColor = System.Drawing.Color.DimGray;
            this.TextureChk.Location = new System.Drawing.Point(0, 0);
            this.TextureChk.Name = "TextureChk";
            this.TextureChk.Size = new System.Drawing.Size(127, 24);
            this.TextureChk.TabIndex = 0;
            this.TextureChk.Text = "TEXTURE";
            this.TextureChk.UseVisualStyleBackColor = true;
            this.TextureChk.CheckedChanged += new System.EventHandler(this.TextureChk_CheckedChanged);
            // 
            // FogPnl
            // 
            this.FogPnl.Controls.Add(this.FogNum);
            this.FogPnl.Controls.Add(this.FogChk);
            this.FogPnl.Location = new System.Drawing.Point(12, 69);
            this.FogPnl.Name = "FogPnl";
            this.FogPnl.Size = new System.Drawing.Size(178, 24);
            this.FogPnl.TabIndex = 2;
            // 
            // FogNum
            // 
            this.FogNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.FogNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FogNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FogNum.Enabled = false;
            this.FogNum.ForeColor = System.Drawing.Color.White;
            this.FogNum.Location = new System.Drawing.Point(127, 0);
            this.FogNum.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.FogNum.Name = "FogNum";
            this.FogNum.Size = new System.Drawing.Size(51, 23);
            this.FogNum.TabIndex = 1;
            this.FogNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // FogChk
            // 
            this.FogChk.Dock = System.Windows.Forms.DockStyle.Left;
            this.FogChk.ForeColor = System.Drawing.Color.DimGray;
            this.FogChk.Location = new System.Drawing.Point(0, 0);
            this.FogChk.Name = "FogChk";
            this.FogChk.Size = new System.Drawing.Size(127, 24);
            this.FogChk.TabIndex = 0;
            this.FogChk.Text = "FOG";
            this.FogChk.UseVisualStyleBackColor = true;
            this.FogChk.CheckedChanged += new System.EventHandler(this.FogChk_CheckedChanged);
            // 
            // LightingPnl
            // 
            this.LightingPnl.Controls.Add(this.LightingNum);
            this.LightingPnl.Controls.Add(this.LightingChk);
            this.LightingPnl.Location = new System.Drawing.Point(12, 40);
            this.LightingPnl.Name = "LightingPnl";
            this.LightingPnl.Size = new System.Drawing.Size(178, 24);
            this.LightingPnl.TabIndex = 1;
            // 
            // LightingNum
            // 
            this.LightingNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.LightingNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.LightingNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LightingNum.Enabled = false;
            this.LightingNum.ForeColor = System.Drawing.Color.White;
            this.LightingNum.Location = new System.Drawing.Point(127, 0);
            this.LightingNum.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.LightingNum.Name = "LightingNum";
            this.LightingNum.Size = new System.Drawing.Size(51, 23);
            this.LightingNum.TabIndex = 1;
            this.LightingNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // LightingChk
            // 
            this.LightingChk.Dock = System.Windows.Forms.DockStyle.Left;
            this.LightingChk.ForeColor = System.Drawing.Color.DimGray;
            this.LightingChk.Location = new System.Drawing.Point(0, 0);
            this.LightingChk.Name = "LightingChk";
            this.LightingChk.Size = new System.Drawing.Size(127, 24);
            this.LightingChk.TabIndex = 0;
            this.LightingChk.Text = "LIGHTING";
            this.LightingChk.UseVisualStyleBackColor = true;
            this.LightingChk.CheckedChanged += new System.EventHandler(this.LightingChk_CheckedChanged);
            // 
            // RenderStateEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ClientSize = new System.Drawing.Size(402, 191);
            this.Controls.Add(this.MainPanel);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "RenderStateEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GmoEditor";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.RenderStateEditor_FormClosed);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.FileMenuStrip.ResumeLayout(false);
            this.MovePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MinimalizeBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBox)).EndInit();
            this.MainPanel.ResumeLayout(false);
            this.FlipNormalPnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.FlipNormalNum)).EndInit();
            this.FlipFacePnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.FlipFaceNum)).EndInit();
            this.AlphaMaskPnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AlphaMaskNum)).EndInit();
            this.AlphaTestPnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AlphaTestNum)).EndInit();
            this.DepthMaskPnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DepthMaskNum)).EndInit();
            this.DepthTestPnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DepthTestNum)).EndInit();
            this.CullFacePnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.CullFaceNum)).EndInit();
            this.TexturePnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TextureNum)).EndInit();
            this.FogPnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.FogNum)).EndInit();
            this.LightingPnl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.LightingNum)).EndInit();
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
        private Panel LightingPnl;
        private CheckBox LightingChk;
        private NumericUpDown LightingNum;
        private Panel AlphaMaskPnl;
        private NumericUpDown AlphaMaskNum;
        private CheckBox AlphaMaskChk;
        private Panel AlphaTestPnl;
        private NumericUpDown AlphaTestNum;
        private CheckBox AlphaTestChk;
        private Panel DepthMaskPnl;
        private NumericUpDown DepthMaskNum;
        private CheckBox DepthMaskChk;
        private Panel DepthTestPnl;
        private NumericUpDown DepthTestNum;
        private CheckBox DepthTestChk;
        private Panel CullFacePnl;
        private NumericUpDown CullFaceNum;
        private CheckBox CullFaceChk;
        private Panel TexturePnl;
        private NumericUpDown TextureNum;
        private CheckBox TextureChk;
        private Panel FogPnl;
        private NumericUpDown FogNum;
        private CheckBox FogChk;
        private Panel FlipNormalPnl;
        private NumericUpDown FlipNormalNum;
        private CheckBox FlipNormalChk;
        private Panel FlipFacePnl;
        private NumericUpDown FlipFaceNum;
        private CheckBox FlipFaceChk;
    }
}