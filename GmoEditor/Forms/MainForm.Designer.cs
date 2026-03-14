using OpenTK.Graphics;

namespace GmoEditor
{
    partial class MainForm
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
            this.MainSplit1 = new System.Windows.Forms.SplitContainer();
            this.MainSplit2 = new System.Windows.Forms.SplitContainer();
            this.MainTreeView = new System.Windows.Forms.TreeView();
            this.ChunkPropertyGrid = new System.Windows.Forms.PropertyGrid();
            this.MotionPnl = new System.Windows.Forms.Panel();
            this.MotionGrbx = new System.Windows.Forms.GroupBox();
            this.CloseAnimationBtn = new FontAwesome.Sharp.IconPictureBox();
            this.FrameLbl = new System.Windows.Forms.Label();
            this.BackwardBtn = new FontAwesome.Sharp.IconPictureBox();
            this.ForwardBtn = new FontAwesome.Sharp.IconPictureBox();
            this.PlayPauseBtn = new FontAwesome.Sharp.IconPictureBox();
            this.MotionLbl = new System.Windows.Forms.Label();
            this.MotionBar = new System.Windows.Forms.TrackBar();
            this.MovePanel = new System.Windows.Forms.Panel();
            this.MinimalizeBox = new FontAwesome.Sharp.IconPictureBox();
            this.MaximalizeBox = new FontAwesome.Sharp.IconPictureBox();
            this.ExitBox = new FontAwesome.Sharp.IconPictureBox();
            this.OptionsBtn = new System.Windows.Forms.Button();
            this.FileBtn = new System.Windows.Forms.Button();
            this.VersionLbl = new System.Windows.Forms.Label();
            this.FileMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MainSplit1)).BeginInit();
            this.MainSplit1.Panel1.SuspendLayout();
            this.MainSplit1.Panel2.SuspendLayout();
            this.MainSplit1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MainSplit2)).BeginInit();
            this.MainSplit2.Panel1.SuspendLayout();
            this.MainSplit2.Panel2.SuspendLayout();
            this.MainSplit2.SuspendLayout();
            this.MotionPnl.SuspendLayout();
            this.MotionGrbx.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CloseAnimationBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackwardBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ForwardBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PlayPauseBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MotionBar)).BeginInit();
            this.MovePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MinimalizeBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MaximalizeBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBox)).BeginInit();
            this.FileMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainPanel.Controls.Add(this.MainSplit1);
            this.MainPanel.Controls.Add(this.MovePanel);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainPanel.Location = new System.Drawing.Point(0, 0);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(1035, 507);
            this.MainPanel.TabIndex = 4;
            // 
            // MainSplit1
            // 
            this.MainSplit1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MainSplit1.CausesValidation = false;
            this.MainSplit1.Cursor = System.Windows.Forms.Cursors.VSplit;
            this.MainSplit1.Location = new System.Drawing.Point(0, 37);
            this.MainSplit1.Name = "MainSplit1";
            // 
            // MainSplit1.Panel1
            // 
            this.MainSplit1.Panel1.Controls.Add(this.MainSplit2);
            this.MainSplit1.Panel1MinSize = 0;
            // 
            // MainSplit1.Panel2
            // 
            this.MainSplit1.Panel2.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.MainSplit1.Panel2.CausesValidation = false;
            this.MainSplit1.Panel2.Controls.Add(this.MotionPnl);
            this.MainSplit1.Panel2.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.MainSplit1.Panel2MinSize = 0;
            this.MainSplit1.Size = new System.Drawing.Size(1035, 469);
            this.MainSplit1.SplitterDistance = 294;
            this.MainSplit1.SplitterWidth = 8;
            this.MainSplit1.TabIndex = 3;
            this.MainSplit1.TabStop = false;
            // 
            // MainSplit2
            // 
            this.MainSplit2.Cursor = System.Windows.Forms.Cursors.HSplit;
            this.MainSplit2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainSplit2.Location = new System.Drawing.Point(0, 0);
            this.MainSplit2.Name = "MainSplit2";
            this.MainSplit2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // MainSplit2.Panel1
            // 
            this.MainSplit2.Panel1.Controls.Add(this.MainTreeView);
            this.MainSplit2.Panel1MinSize = 0;
            // 
            // MainSplit2.Panel2
            // 
            this.MainSplit2.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainSplit2.Panel2.Controls.Add(this.ChunkPropertyGrid);
            this.MainSplit2.Panel2.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.MainSplit2.Panel2.ForeColor = System.Drawing.Color.White;
            this.MainSplit2.Panel2MinSize = 0;
            this.MainSplit2.Size = new System.Drawing.Size(294, 469);
            this.MainSplit2.SplitterDistance = 249;
            this.MainSplit2.SplitterWidth = 8;
            this.MainSplit2.TabIndex = 4;
            // 
            // MainTreeView
            // 
            this.MainTreeView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MainTreeView.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.MainTreeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainTreeView.ForeColor = System.Drawing.Color.White;
            this.MainTreeView.Location = new System.Drawing.Point(0, 0);
            this.MainTreeView.Name = "MainTreeView";
            this.MainTreeView.Size = new System.Drawing.Size(294, 249);
            this.MainTreeView.TabIndex = 1;
            this.MainTreeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.MainTreeView_AfterSelect);
            // 
            // ChunkPropertyGrid
            // 
            this.ChunkPropertyGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ChunkPropertyGrid.CategoryForeColor = System.Drawing.Color.White;
            this.ChunkPropertyGrid.CategorySplitterColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ChunkPropertyGrid.CommandsVisibleIfAvailable = false;
            this.ChunkPropertyGrid.DisabledItemForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ChunkPropertyGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ChunkPropertyGrid.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.ChunkPropertyGrid.HelpBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ChunkPropertyGrid.HelpForeColor = System.Drawing.Color.White;
            this.ChunkPropertyGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ChunkPropertyGrid.Location = new System.Drawing.Point(0, 0);
            this.ChunkPropertyGrid.Name = "ChunkPropertyGrid";
            this.ChunkPropertyGrid.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.ChunkPropertyGrid.SelectedItemWithFocusForeColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ChunkPropertyGrid.Size = new System.Drawing.Size(294, 212);
            this.ChunkPropertyGrid.TabIndex = 1;
            this.ChunkPropertyGrid.ToolbarVisible = false;
            this.ChunkPropertyGrid.ViewBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ChunkPropertyGrid.ViewForeColor = System.Drawing.Color.White;
            this.ChunkPropertyGrid.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(this.ChunkPropertyGrid_PropertyValueChanged);
            // 
            // MotionPnl
            // 
            this.MotionPnl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.MotionPnl.Controls.Add(this.MotionGrbx);
            this.MotionPnl.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.MotionPnl.Location = new System.Drawing.Point(0, 374);
            this.MotionPnl.Name = "MotionPnl";
            this.MotionPnl.Size = new System.Drawing.Size(733, 95);
            this.MotionPnl.TabIndex = 0;
            this.MotionPnl.Visible = false;
            // 
            // MotionGrbx
            // 
            this.MotionGrbx.Controls.Add(this.CloseAnimationBtn);
            this.MotionGrbx.Controls.Add(this.FrameLbl);
            this.MotionGrbx.Controls.Add(this.BackwardBtn);
            this.MotionGrbx.Controls.Add(this.ForwardBtn);
            this.MotionGrbx.Controls.Add(this.PlayPauseBtn);
            this.MotionGrbx.Controls.Add(this.MotionLbl);
            this.MotionGrbx.Controls.Add(this.MotionBar);
            this.MotionGrbx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MotionGrbx.Location = new System.Drawing.Point(0, 0);
            this.MotionGrbx.Name = "MotionGrbx";
            this.MotionGrbx.Size = new System.Drawing.Size(733, 95);
            this.MotionGrbx.TabIndex = 1;
            this.MotionGrbx.TabStop = false;
            // 
            // CloseAnimationBtn
            // 
            this.CloseAnimationBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CloseAnimationBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.CloseAnimationBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.CloseAnimationBtn.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.CloseAnimationBtn.IconColor = System.Drawing.Color.White;
            this.CloseAnimationBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.CloseAnimationBtn.IconSize = 23;
            this.CloseAnimationBtn.Location = new System.Drawing.Point(707, 3);
            this.CloseAnimationBtn.Name = "CloseAnimationBtn";
            this.CloseAnimationBtn.Size = new System.Drawing.Size(23, 23);
            this.CloseAnimationBtn.TabIndex = 11;
            this.CloseAnimationBtn.TabStop = false;
            this.CloseAnimationBtn.Click += new System.EventHandler(this.CloseAnimationBtn_Click);
            this.CloseAnimationBtn.MouseEnter += new System.EventHandler(this.PLayPauseBtn_MouseEnter);
            this.CloseAnimationBtn.MouseLeave += new System.EventHandler(this.PLayPauseBtn_MouseLeave);
            // 
            // FrameLbl
            // 
            this.FrameLbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.FrameLbl.ForeColor = System.Drawing.Color.White;
            this.FrameLbl.Location = new System.Drawing.Point(9, 6);
            this.FrameLbl.Name = "FrameLbl";
            this.FrameLbl.Size = new System.Drawing.Size(105, 20);
            this.FrameLbl.TabIndex = 10;
            this.FrameLbl.Text = "0 / 50";
            this.FrameLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // BackwardBtn
            // 
            this.BackwardBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BackwardBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.BackwardBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BackwardBtn.IconChar = FontAwesome.Sharp.IconChar.BackwardStep;
            this.BackwardBtn.IconColor = System.Drawing.Color.White;
            this.BackwardBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BackwardBtn.IconSize = 31;
            this.BackwardBtn.Location = new System.Drawing.Point(9, 37);
            this.BackwardBtn.Name = "BackwardBtn";
            this.BackwardBtn.Size = new System.Drawing.Size(31, 31);
            this.BackwardBtn.TabIndex = 9;
            this.BackwardBtn.TabStop = false;
            this.BackwardBtn.Click += new System.EventHandler(this.BackwardBtn_Click);
            this.BackwardBtn.MouseEnter += new System.EventHandler(this.PLayPauseBtn_MouseEnter);
            this.BackwardBtn.MouseLeave += new System.EventHandler(this.PLayPauseBtn_MouseLeave);
            // 
            // ForwardBtn
            // 
            this.ForwardBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ForwardBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ForwardBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ForwardBtn.IconChar = FontAwesome.Sharp.IconChar.ForwardStep;
            this.ForwardBtn.IconColor = System.Drawing.Color.White;
            this.ForwardBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ForwardBtn.IconSize = 31;
            this.ForwardBtn.Location = new System.Drawing.Point(83, 37);
            this.ForwardBtn.Name = "ForwardBtn";
            this.ForwardBtn.Size = new System.Drawing.Size(31, 31);
            this.ForwardBtn.TabIndex = 8;
            this.ForwardBtn.TabStop = false;
            this.ForwardBtn.Click += new System.EventHandler(this.ForwardBtn_Click);
            this.ForwardBtn.MouseEnter += new System.EventHandler(this.PLayPauseBtn_MouseEnter);
            this.ForwardBtn.MouseLeave += new System.EventHandler(this.PLayPauseBtn_MouseLeave);
            // 
            // PLayPauseBtn
            // 
            this.PlayPauseBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.PlayPauseBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.PlayPauseBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.PlayPauseBtn.IconChar = FontAwesome.Sharp.IconChar.Play;
            this.PlayPauseBtn.IconColor = System.Drawing.Color.White;
            this.PlayPauseBtn.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.PlayPauseBtn.IconSize = 31;
            this.PlayPauseBtn.Location = new System.Drawing.Point(46, 37);
            this.PlayPauseBtn.Name = "PLayPauseBtn";
            this.PlayPauseBtn.Size = new System.Drawing.Size(31, 31);
            this.PlayPauseBtn.TabIndex = 7;
            this.PlayPauseBtn.TabStop = false;
            this.PlayPauseBtn.Click += new System.EventHandler(this.PLayPauseBtn_Click);
            this.PlayPauseBtn.MouseEnter += new System.EventHandler(this.PLayPauseBtn_MouseEnter);
            this.PlayPauseBtn.MouseLeave += new System.EventHandler(this.PLayPauseBtn_MouseLeave);
            // 
            // MotionLbl
            // 
            this.MotionLbl.AutoSize = true;
            this.MotionLbl.ForeColor = System.Drawing.Color.White;
            this.MotionLbl.Location = new System.Drawing.Point(120, 6);
            this.MotionLbl.Name = "MotionLbl";
            this.MotionLbl.Size = new System.Drawing.Size(140, 20);
            this.MotionLbl.TabIndex = 1;
            this.MotionLbl.Text = "Motion 1: \"Dummy\"";
            // 
            // MotionBar
            // 
            this.MotionBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MotionBar.LargeChange = 1;
            this.MotionBar.Location = new System.Drawing.Point(120, 36);
            this.MotionBar.Maximum = 50;
            this.MotionBar.Name = "MotionBar";
            this.MotionBar.Size = new System.Drawing.Size(610, 56);
            this.MotionBar.TabIndex = 0;
            // 
            // MovePanel
            // 
            this.MovePanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MovePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.MovePanel.Controls.Add(this.MinimalizeBox);
            this.MovePanel.Controls.Add(this.MaximalizeBox);
            this.MovePanel.Controls.Add(this.ExitBox);
            this.MovePanel.Controls.Add(this.OptionsBtn);
            this.MovePanel.Controls.Add(this.FileBtn);
            this.MovePanel.Controls.Add(this.VersionLbl);
            this.MovePanel.Location = new System.Drawing.Point(0, 0);
            this.MovePanel.Name = "MovePanel";
            this.MovePanel.Size = new System.Drawing.Size(1035, 35);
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
            this.MinimalizeBox.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.MinimalizeBox.Location = new System.Drawing.Point(927, 0);
            this.MinimalizeBox.Margin = new System.Windows.Forms.Padding(0);
            this.MinimalizeBox.Name = "MinimalizeBox";
            this.MinimalizeBox.Size = new System.Drawing.Size(32, 32);
            this.MinimalizeBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.MinimalizeBox.TabIndex = 5;
            this.MinimalizeBox.TabStop = false;
            this.MinimalizeBox.Click += new System.EventHandler(this.MinimalizeBox_Click);
            this.MinimalizeBox.MouseEnter += new System.EventHandler(this.IconHover);
            this.MinimalizeBox.MouseLeave += new System.EventHandler(this.IconHoverLeave);
            // 
            // MaximalizeBox
            // 
            this.MaximalizeBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.MaximalizeBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.MaximalizeBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.MaximalizeBox.IconChar = FontAwesome.Sharp.IconChar.WindowMaximize;
            this.MaximalizeBox.IconColor = System.Drawing.Color.White;
            this.MaximalizeBox.IconFont = FontAwesome.Sharp.IconFont.Regular;
            this.MaximalizeBox.Location = new System.Drawing.Point(965, 0);
            this.MaximalizeBox.Name = "MaximalizeBox";
            this.MaximalizeBox.Size = new System.Drawing.Size(32, 32);
            this.MaximalizeBox.TabIndex = 4;
            this.MaximalizeBox.TabStop = false;
            this.MaximalizeBox.Click += new System.EventHandler(this.MaximalizeBox_Click);
            this.MaximalizeBox.MouseEnter += new System.EventHandler(this.IconHover);
            this.MaximalizeBox.MouseLeave += new System.EventHandler(this.IconHoverLeave);
            // 
            // ExitBox
            // 
            this.ExitBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ExitBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.ExitBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ExitBox.IconChar = FontAwesome.Sharp.IconChar.TimesRectangle;
            this.ExitBox.IconColor = System.Drawing.Color.White;
            this.ExitBox.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ExitBox.Location = new System.Drawing.Point(1003, 0);
            this.ExitBox.Name = "ExitBox";
            this.ExitBox.Size = new System.Drawing.Size(32, 32);
            this.ExitBox.TabIndex = 3;
            this.ExitBox.TabStop = false;
            this.ExitBox.Click += new System.EventHandler(this.ExitBox_Click);
            this.ExitBox.MouseEnter += new System.EventHandler(this.IconHover);
            this.ExitBox.MouseLeave += new System.EventHandler(this.IconHoverLeave);
            // 
            // OptionsBtn
            // 
            this.OptionsBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.OptionsBtn.FlatAppearance.BorderSize = 0;
            this.OptionsBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OptionsBtn.ForeColor = System.Drawing.Color.White;
            this.OptionsBtn.Location = new System.Drawing.Point(79, -11);
            this.OptionsBtn.Name = "OptionsBtn";
            this.OptionsBtn.Size = new System.Drawing.Size(70, 43);
            this.OptionsBtn.TabIndex = 1;
            this.OptionsBtn.Text = "Settings";
            this.OptionsBtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.OptionsBtn.UseVisualStyleBackColor = true;
            this.OptionsBtn.Click += new System.EventHandler(this.OptionsBtn_Click);
            // 
            // FileBtn
            // 
            this.FileBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.FileBtn.FlatAppearance.BorderSize = 0;
            this.FileBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FileBtn.ForeColor = System.Drawing.Color.White;
            this.FileBtn.Location = new System.Drawing.Point(3, -11);
            this.FileBtn.Name = "FileBtn";
            this.FileBtn.Size = new System.Drawing.Size(70, 43);
            this.FileBtn.TabIndex = 0;
            this.FileBtn.Text = "File";
            this.FileBtn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.FileBtn.UseVisualStyleBackColor = true;
            this.FileBtn.Click += new System.EventHandler(this.FileBtn_Click);
            // 
            // VersionLbl
            // 
            this.VersionLbl.BackColor = System.Drawing.Color.Transparent;
            this.VersionLbl.Dock = System.Windows.Forms.DockStyle.Top;
            this.VersionLbl.Enabled = false;
            this.VersionLbl.Location = new System.Drawing.Point(0, 0);
            this.VersionLbl.Name = "VersionLbl";
            this.VersionLbl.Size = new System.Drawing.Size(1035, 35);
            this.VersionLbl.TabIndex = 6;
            this.VersionLbl.Text = "GmoEditor X.X.X.X";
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
            this.newToolStripMenuItem.Click += new System.EventHandler(this.newToolStripMenuItem_Click);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openToolStripMenuItem.Size = new System.Drawing.Size(219, 24);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(219, 24);
            this.saveToolStripMenuItem.Text = "Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(219, 24);
            this.saveAsToolStripMenuItem.Text = "Save As";
            this.saveAsToolStripMenuItem.Click += new System.EventHandler(this.saveAsToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ClientSize = new System.Drawing.Size(1035, 507);
            this.Controls.Add(this.MainPanel);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.MinimumSize = new System.Drawing.Size(680, 370);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "GmoEditor";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.MainForm_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.MainForm_DragEnter);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.MainPanel.ResumeLayout(false);
            this.MainSplit1.Panel1.ResumeLayout(false);
            this.MainSplit1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MainSplit1)).EndInit();
            this.MainSplit1.ResumeLayout(false);
            this.MainSplit2.Panel1.ResumeLayout(false);
            this.MainSplit2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MainSplit2)).EndInit();
            this.MainSplit2.ResumeLayout(false);
            this.MotionPnl.ResumeLayout(false);
            this.MotionGrbx.ResumeLayout(false);
            this.MotionGrbx.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CloseAnimationBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BackwardBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ForwardBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PlayPauseBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MotionBar)).EndInit();
            this.MovePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MinimalizeBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MaximalizeBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBox)).EndInit();
            this.FileMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private TreeView MainTreeView;
        private Panel MainPanel;
        private Panel MovePanel;
        private Button FileBtn;
        private Button OptionsBtn;
        private FontAwesome.Sharp.IconPictureBox ExitBox;
        private FontAwesome.Sharp.IconPictureBox MinimalizeBox;
        private FontAwesome.Sharp.IconPictureBox MaximalizeBox;
        private Label VersionLbl;
        private SplitContainer MainSplit1;
        private SplitContainer MainSplit2;
        private ContextMenuStrip FileMenuStrip;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private PropertyGrid ChunkPropertyGrid;
        private Panel MotionPnl;
        private GroupBox MotionGrbx;
        private TrackBar MotionBar;
        private Label MotionLbl;
        private FontAwesome.Sharp.IconPictureBox PlayPauseBtn;
        private FontAwesome.Sharp.IconPictureBox ForwardBtn;
        private FontAwesome.Sharp.IconPictureBox BackwardBtn;
        private Label FrameLbl;
        private FontAwesome.Sharp.IconPictureBox CloseAnimationBtn;
    }
}