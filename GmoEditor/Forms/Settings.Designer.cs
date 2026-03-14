namespace GmoEditor
{
    partial class Settings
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
            this.MainPanel = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.RemoveBonesLbl = new System.Windows.Forms.Label();
            this.RemoveBonesAsk = new System.Windows.Forms.CheckBox();
            this.RemoveBonesNo = new System.Windows.Forms.CheckBox();
            this.RemoveBonesYes = new System.Windows.Forms.CheckBox();
            this.RecentFileLimitPnl = new System.Windows.Forms.Panel();
            this.RecentFilesLimitTxt = new System.Windows.Forms.TextBox();
            this.RecentFilesLimitLbl = new System.Windows.Forms.Label();
            this.RemWinPnl = new System.Windows.Forms.Panel();
            this.RemWinNo = new System.Windows.Forms.CheckBox();
            this.RemWinYes = new System.Windows.Forms.CheckBox();
            this.RemWinLbl = new System.Windows.Forms.Label();
            this.BGColorLbl = new System.Windows.Forms.Label();
            this.BGColorBtn = new System.Windows.Forms.Button();
            this.RotateModelsPnl = new System.Windows.Forms.Panel();
            this.RotateModelsLbl = new System.Windows.Forms.Label();
            this.RotateModelsNo = new System.Windows.Forms.CheckBox();
            this.RotateModelsYes = new System.Windows.Forms.CheckBox();
            this.SwapRBPnl = new System.Windows.Forms.Panel();
            this.SwapRBLbl = new System.Windows.Forms.Label();
            this.SwapRBNo = new System.Windows.Forms.CheckBox();
            this.SwapRBYes = new System.Windows.Forms.CheckBox();
            this.RestoreBtn = new System.Windows.Forms.Button();
            this.KeepExtensionPnl = new System.Windows.Forms.Panel();
            this.KeepExtensionLbl = new System.Windows.Forms.Label();
            this.KeepExtensionNo = new System.Windows.Forms.CheckBox();
            this.KeepExtensionYes = new System.Windows.Forms.CheckBox();
            this.ConvertTexturesPnl = new System.Windows.Forms.Panel();
            this.ConvertTexturesLbl = new System.Windows.Forms.Label();
            this.ConvertTexturesAsk = new System.Windows.Forms.CheckBox();
            this.ConvertTexturesNo = new System.Windows.Forms.CheckBox();
            this.ConvertTexturesYes = new System.Windows.Forms.CheckBox();
            this.MovePanel = new System.Windows.Forms.Panel();
            this.MinimalizeBox = new FontAwesome.Sharp.IconPictureBox();
            this.ExitBox = new FontAwesome.Sharp.IconPictureBox();
            this.VersionLbl = new System.Windows.Forms.Label();
            this.FileMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MainPanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.RecentFileLimitPnl.SuspendLayout();
            this.RemWinPnl.SuspendLayout();
            this.RotateModelsPnl.SuspendLayout();
            this.SwapRBPnl.SuspendLayout();
            this.KeepExtensionPnl.SuspendLayout();
            this.ConvertTexturesPnl.SuspendLayout();
            this.MovePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MinimalizeBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBox)).BeginInit();
            this.FileMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainPanel.Controls.Add(this.panel1);
            this.MainPanel.Controls.Add(this.RecentFileLimitPnl);
            this.MainPanel.Controls.Add(this.RemWinPnl);
            this.MainPanel.Controls.Add(this.BGColorLbl);
            this.MainPanel.Controls.Add(this.BGColorBtn);
            this.MainPanel.Controls.Add(this.RotateModelsPnl);
            this.MainPanel.Controls.Add(this.SwapRBPnl);
            this.MainPanel.Controls.Add(this.RestoreBtn);
            this.MainPanel.Controls.Add(this.KeepExtensionPnl);
            this.MainPanel.Controls.Add(this.ConvertTexturesPnl);
            this.MainPanel.Controls.Add(this.MovePanel);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainPanel.Location = new System.Drawing.Point(0, 0);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(580, 338);
            this.MainPanel.TabIndex = 4;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.RemoveBonesLbl);
            this.panel1.Controls.Add(this.RemoveBonesAsk);
            this.panel1.Controls.Add(this.RemoveBonesNo);
            this.panel1.Controls.Add(this.RemoveBonesYes);
            this.panel1.Location = new System.Drawing.Point(12, 253);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(186, 73);
            this.panel1.TabIndex = 3;
            // 
            // RemoveBonesLbl
            // 
            this.RemoveBonesLbl.BackColor = System.Drawing.Color.Transparent;
            this.RemoveBonesLbl.Dock = System.Windows.Forms.DockStyle.Top;
            this.RemoveBonesLbl.ForeColor = System.Drawing.Color.White;
            this.RemoveBonesLbl.Location = new System.Drawing.Point(0, 0);
            this.RemoveBonesLbl.Name = "RemoveBonesLbl";
            this.RemoveBonesLbl.Size = new System.Drawing.Size(186, 40);
            this.RemoveBonesLbl.TabIndex = 2;
            this.RemoveBonesLbl.Text = "Remove bones when\r\ntheir parent is removed";
            this.RemoveBonesLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // RemoveBonesAsk
            // 
            this.RemoveBonesAsk.AutoSize = true;
            this.RemoveBonesAsk.ForeColor = System.Drawing.Color.White;
            this.RemoveBonesAsk.Location = new System.Drawing.Point(126, 46);
            this.RemoveBonesAsk.Name = "RemoveBonesAsk";
            this.RemoveBonesAsk.Size = new System.Drawing.Size(54, 24);
            this.RemoveBonesAsk.TabIndex = 2;
            this.RemoveBonesAsk.Text = "Ask";
            this.RemoveBonesAsk.UseVisualStyleBackColor = true;
            this.RemoveBonesAsk.Click += new System.EventHandler(this.RemoveBonesAsk_Click);
            // 
            // RemoveBonesNo
            // 
            this.RemoveBonesNo.AutoSize = true;
            this.RemoveBonesNo.ForeColor = System.Drawing.Color.White;
            this.RemoveBonesNo.Location = new System.Drawing.Point(63, 46);
            this.RemoveBonesNo.Name = "RemoveBonesNo";
            this.RemoveBonesNo.Size = new System.Drawing.Size(51, 24);
            this.RemoveBonesNo.TabIndex = 1;
            this.RemoveBonesNo.Text = "No";
            this.RemoveBonesNo.UseVisualStyleBackColor = true;
            this.RemoveBonesNo.Click += new System.EventHandler(this.RemoveBonesNo_Click);
            // 
            // RemoveBonesYes
            // 
            this.RemoveBonesYes.AutoSize = true;
            this.RemoveBonesYes.ForeColor = System.Drawing.Color.White;
            this.RemoveBonesYes.Location = new System.Drawing.Point(5, 46);
            this.RemoveBonesYes.Name = "RemoveBonesYes";
            this.RemoveBonesYes.Size = new System.Drawing.Size(52, 24);
            this.RemoveBonesYes.TabIndex = 0;
            this.RemoveBonesYes.Text = "Yes";
            this.RemoveBonesYes.UseVisualStyleBackColor = true;
            this.RemoveBonesYes.Click += new System.EventHandler(this.RemoveBonesYes_Click);
            // 
            // RecentFileLimitPnl
            // 
            this.RecentFileLimitPnl.Controls.Add(this.RecentFilesLimitTxt);
            this.RecentFileLimitPnl.Controls.Add(this.RecentFilesLimitLbl);
            this.RecentFileLimitPnl.Location = new System.Drawing.Point(214, 173);
            this.RecentFileLimitPnl.Name = "RecentFileLimitPnl";
            this.RecentFileLimitPnl.Size = new System.Drawing.Size(183, 73);
            this.RecentFileLimitPnl.TabIndex = 5;
            // 
            // RecentFilesLimitTxt
            // 
            this.RecentFilesLimitTxt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.RecentFilesLimitTxt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.RecentFilesLimitTxt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.RecentFilesLimitTxt.ForeColor = System.Drawing.Color.White;
            this.RecentFilesLimitTxt.Location = new System.Drawing.Point(0, 46);
            this.RecentFilesLimitTxt.Name = "RecentFilesLimitTxt";
            this.RecentFilesLimitTxt.Size = new System.Drawing.Size(183, 27);
            this.RecentFilesLimitTxt.TabIndex = 6;
            this.RecentFilesLimitTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.RecentFilesLimitTxt.TextChanged += new System.EventHandler(this.RecentFilesLimitTxt_TextChanged);
            // 
            // RecentFilesLimitLbl
            // 
            this.RecentFilesLimitLbl.BackColor = System.Drawing.Color.Transparent;
            this.RecentFilesLimitLbl.Dock = System.Windows.Forms.DockStyle.Top;
            this.RecentFilesLimitLbl.ForeColor = System.Drawing.Color.White;
            this.RecentFilesLimitLbl.Location = new System.Drawing.Point(0, 0);
            this.RecentFilesLimitLbl.Name = "RecentFilesLimitLbl";
            this.RecentFilesLimitLbl.Size = new System.Drawing.Size(183, 42);
            this.RecentFilesLimitLbl.TabIndex = 3;
            this.RecentFilesLimitLbl.Text = "Recent files history limit\r\n(use 0 to turn off history)";
            this.RecentFilesLimitLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // RemWinPnl
            // 
            this.RemWinPnl.Controls.Add(this.RemWinNo);
            this.RemWinPnl.Controls.Add(this.RemWinYes);
            this.RemWinPnl.Controls.Add(this.RemWinLbl);
            this.RemWinPnl.Location = new System.Drawing.Point(214, 253);
            this.RemWinPnl.Name = "RemWinPnl";
            this.RemWinPnl.Size = new System.Drawing.Size(186, 73);
            this.RemWinPnl.TabIndex = 4;
            // 
            // RemWinNo
            // 
            this.RemWinNo.AutoSize = true;
            this.RemWinNo.ForeColor = System.Drawing.Color.White;
            this.RemWinNo.Location = new System.Drawing.Point(132, 46);
            this.RemWinNo.Name = "RemWinNo";
            this.RemWinNo.Size = new System.Drawing.Size(51, 24);
            this.RemWinNo.TabIndex = 1;
            this.RemWinNo.Text = "No";
            this.RemWinNo.UseVisualStyleBackColor = true;
            this.RemWinNo.Click += new System.EventHandler(this.RemWinNo_Click);
            // 
            // RemWinYes
            // 
            this.RemWinYes.AutoSize = true;
            this.RemWinYes.ForeColor = System.Drawing.Color.White;
            this.RemWinYes.Location = new System.Drawing.Point(8, 46);
            this.RemWinYes.Name = "RemWinYes";
            this.RemWinYes.Size = new System.Drawing.Size(52, 24);
            this.RemWinYes.TabIndex = 0;
            this.RemWinYes.Text = "Yes";
            this.RemWinYes.UseVisualStyleBackColor = true;
            this.RemWinYes.Click += new System.EventHandler(this.RemWinYes_Click);
            // 
            // RemWinLbl
            // 
            this.RemWinLbl.BackColor = System.Drawing.Color.Transparent;
            this.RemWinLbl.Dock = System.Windows.Forms.DockStyle.Top;
            this.RemWinLbl.ForeColor = System.Drawing.Color.White;
            this.RemWinLbl.Location = new System.Drawing.Point(0, 0);
            this.RemWinLbl.Name = "RemWinLbl";
            this.RemWinLbl.Size = new System.Drawing.Size(186, 42);
            this.RemWinLbl.TabIndex = 2;
            this.RemWinLbl.Text = "Remember window size and position";
            this.RemWinLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // BGColorLbl
            // 
            this.BGColorLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BGColorLbl.BackColor = System.Drawing.Color.Transparent;
            this.BGColorLbl.ForeColor = System.Drawing.Color.White;
            this.BGColorLbl.Location = new System.Drawing.Point(262, 98);
            this.BGColorLbl.Name = "BGColorLbl";
            this.BGColorLbl.Size = new System.Drawing.Size(138, 42);
            this.BGColorLbl.TabIndex = 3;
            this.BGColorLbl.Text = "Viewer Background Color";
            this.BGColorLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // BGColorBtn
            // 
            this.BGColorBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BGColorBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.BGColorBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.BGColorBtn.FlatAppearance.BorderSize = 0;
            this.BGColorBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BGColorBtn.ForeColor = System.Drawing.Color.White;
            this.BGColorBtn.Location = new System.Drawing.Point(214, 98);
            this.BGColorBtn.Name = "BGColorBtn";
            this.BGColorBtn.Size = new System.Drawing.Size(42, 42);
            this.BGColorBtn.TabIndex = 5;
            this.BGColorBtn.UseVisualStyleBackColor = false;
            this.BGColorBtn.Click += new System.EventHandler(this.BGColorBtn_Click);
            // 
            // RotateModelsPnl
            // 
            this.RotateModelsPnl.Controls.Add(this.RotateModelsLbl);
            this.RotateModelsPnl.Controls.Add(this.RotateModelsNo);
            this.RotateModelsPnl.Controls.Add(this.RotateModelsYes);
            this.RotateModelsPnl.Location = new System.Drawing.Point(214, 40);
            this.RotateModelsPnl.Name = "RotateModelsPnl";
            this.RotateModelsPnl.Size = new System.Drawing.Size(186, 52);
            this.RotateModelsPnl.TabIndex = 3;
            // 
            // RotateModelsLbl
            // 
            this.RotateModelsLbl.BackColor = System.Drawing.Color.Transparent;
            this.RotateModelsLbl.Dock = System.Windows.Forms.DockStyle.Top;
            this.RotateModelsLbl.ForeColor = System.Drawing.Color.White;
            this.RotateModelsLbl.Location = new System.Drawing.Point(0, 0);
            this.RotateModelsLbl.Name = "RotateModelsLbl";
            this.RotateModelsLbl.Size = new System.Drawing.Size(186, 20);
            this.RotateModelsLbl.TabIndex = 2;
            this.RotateModelsLbl.Text = "Rotate models by 180º";
            this.RotateModelsLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // RotateModelsNo
            // 
            this.RotateModelsNo.AutoSize = true;
            this.RotateModelsNo.ForeColor = System.Drawing.Color.White;
            this.RotateModelsNo.Location = new System.Drawing.Point(132, 23);
            this.RotateModelsNo.Name = "RotateModelsNo";
            this.RotateModelsNo.Size = new System.Drawing.Size(51, 24);
            this.RotateModelsNo.TabIndex = 1;
            this.RotateModelsNo.Text = "No";
            this.RotateModelsNo.UseVisualStyleBackColor = true;
            this.RotateModelsNo.Click += new System.EventHandler(this.RotateModelsNo_Click);
            // 
            // RotateModelsYes
            // 
            this.RotateModelsYes.AutoSize = true;
            this.RotateModelsYes.ForeColor = System.Drawing.Color.White;
            this.RotateModelsYes.Location = new System.Drawing.Point(8, 23);
            this.RotateModelsYes.Name = "RotateModelsYes";
            this.RotateModelsYes.Size = new System.Drawing.Size(52, 24);
            this.RotateModelsYes.TabIndex = 0;
            this.RotateModelsYes.Text = "Yes";
            this.RotateModelsYes.UseVisualStyleBackColor = true;
            this.RotateModelsYes.Click += new System.EventHandler(this.RotateModelsYes_Click);
            // 
            // SwapRBPnl
            // 
            this.SwapRBPnl.Controls.Add(this.SwapRBLbl);
            this.SwapRBPnl.Controls.Add(this.SwapRBNo);
            this.SwapRBPnl.Controls.Add(this.SwapRBYes);
            this.SwapRBPnl.Location = new System.Drawing.Point(12, 173);
            this.SwapRBPnl.Name = "SwapRBPnl";
            this.SwapRBPnl.Size = new System.Drawing.Size(183, 73);
            this.SwapRBPnl.TabIndex = 4;
            // 
            // SwapRBLbl
            // 
            this.SwapRBLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.SwapRBLbl.BackColor = System.Drawing.Color.Transparent;
            this.SwapRBLbl.ForeColor = System.Drawing.Color.White;
            this.SwapRBLbl.Location = new System.Drawing.Point(0, 0);
            this.SwapRBLbl.Name = "SwapRBLbl";
            this.SwapRBLbl.Size = new System.Drawing.Size(183, 42);
            this.SwapRBLbl.TabIndex = 3;
            this.SwapRBLbl.Text = "Swap Red and Blue\r\nchannels for GIM textures";
            this.SwapRBLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // SwapRBNo
            // 
            this.SwapRBNo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.SwapRBNo.AutoSize = true;
            this.SwapRBNo.ForeColor = System.Drawing.Color.White;
            this.SwapRBNo.Location = new System.Drawing.Point(129, 46);
            this.SwapRBNo.Name = "SwapRBNo";
            this.SwapRBNo.Size = new System.Drawing.Size(51, 24);
            this.SwapRBNo.TabIndex = 1;
            this.SwapRBNo.Text = "No";
            this.SwapRBNo.UseVisualStyleBackColor = true;
            this.SwapRBNo.Click += new System.EventHandler(this.SwapRBNo_Click);
            // 
            // SwapRBYes
            // 
            this.SwapRBYes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.SwapRBYes.AutoSize = true;
            this.SwapRBYes.ForeColor = System.Drawing.Color.White;
            this.SwapRBYes.Location = new System.Drawing.Point(8, 46);
            this.SwapRBYes.Name = "SwapRBYes";
            this.SwapRBYes.Size = new System.Drawing.Size(52, 24);
            this.SwapRBYes.TabIndex = 0;
            this.SwapRBYes.Text = "Yes";
            this.SwapRBYes.UseVisualStyleBackColor = true;
            this.SwapRBYes.Click += new System.EventHandler(this.SwapRBYes_Click);
            // 
            // RestoreBtn
            // 
            this.RestoreBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.RestoreBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.RestoreBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.RestoreBtn.FlatAppearance.BorderSize = 0;
            this.RestoreBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RestoreBtn.ForeColor = System.Drawing.Color.White;
            this.RestoreBtn.Location = new System.Drawing.Point(484, 272);
            this.RestoreBtn.Name = "RestoreBtn";
            this.RestoreBtn.Size = new System.Drawing.Size(84, 54);
            this.RestoreBtn.TabIndex = 4;
            this.RestoreBtn.Text = "Restore Default";
            this.RestoreBtn.UseVisualStyleBackColor = false;
            this.RestoreBtn.Click += new System.EventHandler(this.RestoreBtn_Click);
            // 
            // KeepExtensionPnl
            // 
            this.KeepExtensionPnl.Controls.Add(this.KeepExtensionLbl);
            this.KeepExtensionPnl.Controls.Add(this.KeepExtensionNo);
            this.KeepExtensionPnl.Controls.Add(this.KeepExtensionYes);
            this.KeepExtensionPnl.Location = new System.Drawing.Point(12, 98);
            this.KeepExtensionPnl.Name = "KeepExtensionPnl";
            this.KeepExtensionPnl.Size = new System.Drawing.Size(183, 69);
            this.KeepExtensionPnl.TabIndex = 3;
            // 
            // KeepExtensionLbl
            // 
            this.KeepExtensionLbl.BackColor = System.Drawing.Color.Transparent;
            this.KeepExtensionLbl.Dock = System.Windows.Forms.DockStyle.Top;
            this.KeepExtensionLbl.ForeColor = System.Drawing.Color.White;
            this.KeepExtensionLbl.Location = new System.Drawing.Point(0, 0);
            this.KeepExtensionLbl.Name = "KeepExtensionLbl";
            this.KeepExtensionLbl.Size = new System.Drawing.Size(183, 39);
            this.KeepExtensionLbl.TabIndex = 2;
            this.KeepExtensionLbl.Text = "Keep original texture\r\nextension after converting";
            this.KeepExtensionLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // KeepExtensionNo
            // 
            this.KeepExtensionNo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.KeepExtensionNo.AutoSize = true;
            this.KeepExtensionNo.ForeColor = System.Drawing.Color.White;
            this.KeepExtensionNo.Location = new System.Drawing.Point(129, 42);
            this.KeepExtensionNo.Name = "KeepExtensionNo";
            this.KeepExtensionNo.Size = new System.Drawing.Size(51, 24);
            this.KeepExtensionNo.TabIndex = 1;
            this.KeepExtensionNo.Text = "No";
            this.KeepExtensionNo.UseVisualStyleBackColor = true;
            this.KeepExtensionNo.Click += new System.EventHandler(this.KeepExtensionNo_Click);
            // 
            // KeepExtensionYes
            // 
            this.KeepExtensionYes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.KeepExtensionYes.AutoSize = true;
            this.KeepExtensionYes.ForeColor = System.Drawing.Color.White;
            this.KeepExtensionYes.Location = new System.Drawing.Point(8, 42);
            this.KeepExtensionYes.Name = "KeepExtensionYes";
            this.KeepExtensionYes.Size = new System.Drawing.Size(52, 24);
            this.KeepExtensionYes.TabIndex = 0;
            this.KeepExtensionYes.Text = "Yes";
            this.KeepExtensionYes.UseVisualStyleBackColor = true;
            this.KeepExtensionYes.Click += new System.EventHandler(this.KeepExtensionYes_Click);
            // 
            // ConvertTexturesPnl
            // 
            this.ConvertTexturesPnl.Controls.Add(this.ConvertTexturesLbl);
            this.ConvertTexturesPnl.Controls.Add(this.ConvertTexturesAsk);
            this.ConvertTexturesPnl.Controls.Add(this.ConvertTexturesNo);
            this.ConvertTexturesPnl.Controls.Add(this.ConvertTexturesYes);
            this.ConvertTexturesPnl.Location = new System.Drawing.Point(12, 40);
            this.ConvertTexturesPnl.Name = "ConvertTexturesPnl";
            this.ConvertTexturesPnl.Size = new System.Drawing.Size(186, 52);
            this.ConvertTexturesPnl.TabIndex = 1;
            // 
            // ConvertTexturesLbl
            // 
            this.ConvertTexturesLbl.AutoSize = true;
            this.ConvertTexturesLbl.BackColor = System.Drawing.Color.Transparent;
            this.ConvertTexturesLbl.Dock = System.Windows.Forms.DockStyle.Top;
            this.ConvertTexturesLbl.ForeColor = System.Drawing.Color.White;
            this.ConvertTexturesLbl.Location = new System.Drawing.Point(0, 0);
            this.ConvertTexturesLbl.Name = "ConvertTexturesLbl";
            this.ConvertTexturesLbl.Size = new System.Drawing.Size(186, 20);
            this.ConvertTexturesLbl.TabIndex = 2;
            this.ConvertTexturesLbl.Text = "Convert textures on import";
            // 
            // ConvertTexturesAsk
            // 
            this.ConvertTexturesAsk.AutoSize = true;
            this.ConvertTexturesAsk.ForeColor = System.Drawing.Color.White;
            this.ConvertTexturesAsk.Location = new System.Drawing.Point(129, 25);
            this.ConvertTexturesAsk.Name = "ConvertTexturesAsk";
            this.ConvertTexturesAsk.Size = new System.Drawing.Size(54, 24);
            this.ConvertTexturesAsk.TabIndex = 2;
            this.ConvertTexturesAsk.Text = "Ask";
            this.ConvertTexturesAsk.UseVisualStyleBackColor = true;
            this.ConvertTexturesAsk.Click += new System.EventHandler(this.ConvertTexturesAsk_Click);
            // 
            // ConvertTexturesNo
            // 
            this.ConvertTexturesNo.AutoSize = true;
            this.ConvertTexturesNo.ForeColor = System.Drawing.Color.White;
            this.ConvertTexturesNo.Location = new System.Drawing.Point(66, 25);
            this.ConvertTexturesNo.Name = "ConvertTexturesNo";
            this.ConvertTexturesNo.Size = new System.Drawing.Size(51, 24);
            this.ConvertTexturesNo.TabIndex = 1;
            this.ConvertTexturesNo.Text = "No";
            this.ConvertTexturesNo.UseVisualStyleBackColor = true;
            this.ConvertTexturesNo.Click += new System.EventHandler(this.ConvertTexturesNo_Click);
            // 
            // ConvertTexturesYes
            // 
            this.ConvertTexturesYes.AutoSize = true;
            this.ConvertTexturesYes.ForeColor = System.Drawing.Color.White;
            this.ConvertTexturesYes.Location = new System.Drawing.Point(8, 25);
            this.ConvertTexturesYes.Name = "ConvertTexturesYes";
            this.ConvertTexturesYes.Size = new System.Drawing.Size(52, 24);
            this.ConvertTexturesYes.TabIndex = 0;
            this.ConvertTexturesYes.Text = "Yes";
            this.ConvertTexturesYes.UseVisualStyleBackColor = true;
            this.ConvertTexturesYes.Click += new System.EventHandler(this.ConvertTexturesYes_Click);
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
            this.MovePanel.Size = new System.Drawing.Size(580, 34);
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
            this.MinimalizeBox.Location = new System.Drawing.Point(510, 0);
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
            this.ExitBox.Location = new System.Drawing.Point(548, 0);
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
            this.VersionLbl.Size = new System.Drawing.Size(580, 34);
            this.VersionLbl.TabIndex = 6;
            this.VersionLbl.Text = "Settings";
            this.VersionLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            // Settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ClientSize = new System.Drawing.Size(580, 338);
            this.Controls.Add(this.MainPanel);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "Settings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "GmoEditor";
            this.Load += new System.EventHandler(this.Settings_Load);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.MainPanel.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.RecentFileLimitPnl.ResumeLayout(false);
            this.RecentFileLimitPnl.PerformLayout();
            this.RemWinPnl.ResumeLayout(false);
            this.RemWinPnl.PerformLayout();
            this.RotateModelsPnl.ResumeLayout(false);
            this.RotateModelsPnl.PerformLayout();
            this.SwapRBPnl.ResumeLayout(false);
            this.SwapRBPnl.PerformLayout();
            this.KeepExtensionPnl.ResumeLayout(false);
            this.KeepExtensionPnl.PerformLayout();
            this.ConvertTexturesPnl.ResumeLayout(false);
            this.ConvertTexturesPnl.PerformLayout();
            this.MovePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MinimalizeBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBox)).EndInit();
            this.FileMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Panel MainPanel;
        private Panel MovePanel;
        private FontAwesome.Sharp.IconPictureBox ExitBox;
        private FontAwesome.Sharp.IconPictureBox MinimalizeBox;
        private Label VersionLbl;
        private ContextMenuStrip FileMenuStrip;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private Panel ConvertTexturesPnl;
        private CheckBox ConvertTexturesYes;
        private CheckBox ConvertTexturesAsk;
        private CheckBox ConvertTexturesNo;
        private Label ConvertTexturesLbl;
        private Panel KeepExtensionPnl;
        private Label KeepExtensionLbl;
        private CheckBox KeepExtensionNo;
        private CheckBox KeepExtensionYes;
        private Button RestoreBtn;
        private Panel SwapRBPnl;
        private Label SwapRBLbl;
        private CheckBox SwapRBNo;
        private CheckBox SwapRBYes;
        private Panel RotateModelsPnl;
        private Label RotateModelsLbl;
        private CheckBox RotateModelsNo;
        private CheckBox RotateModelsYes;
        private Label BGColorLbl;
        private Button BGColorBtn;
        private Panel RemWinPnl;
        private CheckBox RemWinNo;
        private CheckBox RemWinYes;
        private Label RemWinLbl;
        private Panel RecentFileLimitPnl;
        private Label RecentFilesLimitLbl;
        private TextBox RecentFilesLimitTxt;
        private Panel panel1;
        private Label RemoveBonesLbl;
        private CheckBox RemoveBonesAsk;
        private CheckBox RemoveBonesNo;
        private CheckBox RemoveBonesYes;
    }
}