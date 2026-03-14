using static GmoEditor.TreeFunc;
using static GmoEditor.GmoTree;
using PiosGmoLibrary;
using PiosGmoLibrary.GmoChunks;
using System.Runtime.InteropServices;
using System.Drawing.Imaging;
using FontAwesome.Sharp;
using System.Reflection;
using System.Diagnostics;
using System.Data;
using Newtonsoft.Json;
using static GJ.IO.BitMapMethods;
using static GmoEditor.GmoTree.GmoModelTree;
using OpenTK.Graphics;
using static PiosGmoLibrary.GmoEnums;
using System.Numerics;

namespace GmoEditor
{
    public partial class MainForm : Form
    {
#pragma warning disable CS8622 // Nullability of reference types in type of parameter doesn't match the target delegate (possibly because of nullability attributes).
        private static TreeNode? SelectedNode;
        private Size formSize;
        private static bool PlayingAnimation = false;
        private static bool MotionActive = false;
        private FormWindowState PreviousWindowState = FormWindowState.Normal;
        private OpenTK.GLControl glControl;
        static GmoModelTree? model;
        string CurrentPath;
        EFormat? ExportFormat;
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        private static GmoModelViewer Viewer;
        private static Config config;
        private static TreeView tree;
        private static PropertyGrid chunkPropertyGrid;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        readonly static string ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
        readonly static string ResourcesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
        readonly static string WindowPosPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "windowpos");
        readonly static string RecentFilesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RecentFiles.txt");
        readonly static string GmoConvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Resources\GmoConv\Gmoconv.exe");
        public List<string> RecentlyOpen;
        public enum EFormat
        {
            Gmo,
            Gms,
            Dae
        }
        public void CreateGLControl()
        {
            this.MainSplit1.Panel2.Controls.Add(this.glControl);
            this.glControl.BackColor = System.Drawing.Color.Black;
            this.glControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.glControl.Location = new System.Drawing.Point(0, 0);
            this.glControl.Margin = new System.Windows.Forms.Padding(5);
            this.glControl.Name = "glControl";
            this.glControl.Size = new System.Drawing.Size(733, 469);
            this.glControl.TabIndex = 2;
            this.glControl.VSync = false;
            this.glControl.Load += new System.EventHandler(this.glControl_Load);
        }
        private void glControl_Load(object sender, EventArgs e)
        {
            Viewer = new GmoModelViewer(glControl, MotionBar, FrameLbl, ResourcesPath, config.BackgroundColor);
            Viewer.ApplyConfig(config);
            Viewer.SwapGim = config.SwapGimRB;
            if (CurrentPath != string.Empty)
                LoadGmo(CurrentPath);
        }
        public MainForm(string Path = "")
        {
            InitializeComponent();
            if (File.Exists(ConfigPath))
            {
                Config? conf = Config.Read(ConfigPath);
                if (conf == null)
                    config = new();
                else
                    config = conf;
            }
            else
            {
                config = new();
                config.Save(ConfigPath);
            }
            try
            {

                if (File.Exists(RecentFilesPath))
                {
                    RecentlyOpen = File.ReadAllLines(RecentFilesPath).ToList();
                    EnsureRecentListLength();
                }
                else
                    RecentlyOpen = new();
            }
            catch { RecentlyOpen = new(); }

            KeyPreview = true;
            this.glControl = new OpenTK.GLControl(new GraphicsMode(32, 24));
            CreateGLControl();
            Main = this;
            //Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, formSize.Width, formSize.Height, 20, 20));
            this.Padding = new Padding(2);
            this.BackColor = Color.FromArgb(32, 36, 35);

            try
            {
                if (File.Exists(WindowPosPath))
                {
                    string[] WinPos = File.ReadAllLines(WindowPosPath);
                    int xS = int.Parse(WinPos[0]);
                    int yS = int.Parse(WinPos[1]);
                    if (config.RememberWindowSizeAndPos)
                    {
                        this.ClientSize = new Size(xS + 18, yS + 47);
                        this.Top = int.Parse(WinPos[2]);
                        this.Left = int.Parse(WinPos[3]);
                        if (bool.Parse(WinPos[4]))
                            this.WindowState = FormWindowState.Maximized;
                        MainSplit1.SplitterDistance = int.Parse(WinPos[5]);
                        MainSplit2.SplitterDistance = int.Parse(WinPos[6]);
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine(ex + "while reading windowPos"); }

            formSize = this.ClientSize;
            FileMenuStrip.Renderer = new StripColorsRenderer();
            FileMenuStrip.ForeColor = Color.White;
            MainTreeView.NodeMouseClick += MainTreeView_NodeMouseClick;
            MotionGrbx.Paint += delegate (object o, PaintEventArgs p)
            {
                p.Graphics.Clear(Color.FromArgb(58, 65, 65));
                Pen pen = new Pen(SystemColors.ControlDark, 1);
                p.Graphics.DrawRectangle(pen, 1,1, MotionGrbx.Width-2, MotionGrbx.Height-2);
            };
#if DEBUG
            VersionLbl.Text = $"GmoEditor {Assembly.GetExecutingAssembly().GetName().Version} DEBUG";
#else
            VersionLbl.Text = $"GmoEditor {Assembly.GetExecutingAssembly().GetName().Version}";
#endif
            SelectedNode = null;
            tree = MainTreeView;
            chunkPropertyGrid = ChunkPropertyGrid;
            MainSplit1.Panel2.BackColor = config.BackgroundColor;
            CurrentPath = Path;
        }

        // dll imports
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                CheckFileExists = true,
                Multiselect = false,
                Title = "Select an fbx file to open",
                Filter = "Fbx file (*.fbx)|*.fbx"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                GmoModelTree? import = ConvertToGmo(dialog.FileName);
                if (import != null)
                {
                    model = import;
                    ReloadTree(true);
                }
                else
                {
                    MessageWindow window = new("ERROR", "Error while converting gmo data");
                    window.ShowDialog();
                }
            }
        }
        private void EnsureRecentListLength()
        {
            while (RecentlyOpen.Count > config.RecentFilesLimit)
            {
                RecentlyOpen.RemoveAt(RecentlyOpen.Count-1);
            }
            openToolStripMenuItem.DropDownItems.Clear();
            for (int i = 0; i < RecentlyOpen.Count; i++)
            {
                openToolStripMenuItem.DropDownItems.Add(RecentlyOpen[i]);
                openToolStripMenuItem.DropDownItems[^1].ForeColor = Color.White;
                openToolStripMenuItem.DropDownItems[^1].Tag = i;
                openToolStripMenuItem.DropDownItems[^1].Click += OpenSpecificFile_Click;
            }
            try
            {
                File.WriteAllLines(RecentFilesPath, RecentlyOpen);
            }
            catch
            {
                Debug.WriteLine("Unable to save RecentFiles.txt");
            }
        }
        private void AddToRecentList(string Value)
        {
            int index = RecentlyOpen.IndexOf(Value);
            if (index > -1)
            {
                RecentlyOpen.RemoveAt(index);
            }
            RecentlyOpen.Insert(0, Value);
            EnsureRecentListLength();
        }
        private static GmoModelTree? ConvertToGmo(string FileName)
        {
            string TempGmoPath = Path.Combine(Path.GetTempPath(), "temp.gmo");
            Process process = new Process();
            process.StartInfo.FileName = GmoConvPath;
            process.StartInfo.Arguments = $"\"{FileName}\" -o \"{TempGmoPath}\"";
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process.StartInfo.CreateNoWindow = true;
            process.Start();
            if (process.WaitForExit(1000 * 60 * 2) && File.Exists(TempGmoPath))
            {
                GmoFile New = new GmoFile(TempGmoPath);
                File.Delete(TempGmoPath);
                New.MakeChunkNamesUnique();
                GmoArrayFormat f = New.ApplyVertexOffsets();
                GmoModelTree Import = new(New, f);
                Import.Name = Path.GetFileNameWithoutExtension(FileName);
                for (int i = 0; i < Import.TextureCount; i++)
                {
                    if (!String.IsNullOrEmpty(Import.Textures[i].FileName) && File.Exists(Import.Textures[i].FileName))
                    {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
                        string ex = Path.GetExtension(Import.Textures[i].FileName)[1..].ToLower();
#pragma warning restore CS8602 // Dereference of a possibly null reference.
                        if (!Enum.TryParse(ex, out ImgType ext))
                            ext = ImgType.png;
                        try
                        {
#pragma warning disable CS8604 // Possible null reference argument.
                            Bitmap Texture = ImportBitmap(Import.Textures[i].FileName, ext);
#pragma warning restore CS8604 // Possible null reference argument.
                            Import.Textures[i].FileImage = new(null, Tim2FromBitmap(Texture).Save());
                            Import.Textures[i].CheckFormat();
                            ReloadTree();
                        }
                        catch
                        {

                        }
                    }
                }
                return Import;
            }
            else return null;
        }
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FileMenuStrip.Close();
            OpenFileDialog dialog = new OpenFileDialog
            {
                CheckFileExists = true,
                Multiselect = false,
                Title = "Select a gmo file to open",
                Filter = "Gmo file (*.gmo)|*.gmo|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadGmo(dialog.FileName);
            }
        }
        public void LoadGmo(string path)
        {
            using (BinaryReader reader = new(File.OpenRead(path)))
            {
                long[] GmoOffsets = FindOffsets(reader, 776424783); //GMO magic
                if (GmoOffsets.Length == 0)
                {
                    MessageWindow window = new("ERROR", "No GMO data found in selected file");
                    window.ShowDialog();
                }
                else
                {
                    AddToRecentList(path);
                    GmoFile? current = null;
                    ExportFormat = EFormat.Gmo;
                    if (GmoOffsets.Length == 1)
                    {
                        reader.BaseStream.Position = GmoOffsets[0];
                        current = new GmoFile(reader);
                        if (GmoOffsets[0] == 0)
                            CurrentPath = path;
                    }
                    else
                    {
                        List<GmoFile> GmoFiles = new();
                        for (int i = 0; i < GmoOffsets.Length; i++)
                        {
                            try
                            {
                                reader.BaseStream.Position = GmoOffsets[i];
                                GmoFiles.Add(new GmoFile(reader));
                            }
                            catch
                            {

                            }
                        }
                        if (GmoFiles.Count == 0)
                        {
                            MessageWindow window = new("ERROR", "Error while trying to load GMO data");
                            window.ShowDialog();
                            return;
                        }
                        else if (GmoFiles.Count == 1)
                        {
                            current = GmoFiles[0];
                        }
                        else
                        {
                            string[] Gmos = new string[GmoFiles.Count];
                            for (int i = 0; i < GmoFiles.Count;i++)
                            {
                                string GmoName = GmoFiles[i].FileChunk.Name;
                                if (GmoName == string.Empty && GmoFiles[i].FileChunk.Children.Count > 0)
                                    GmoName = GmoFiles[i].FileChunk.Children.Last().Name;
                                if (GmoName == string.Empty)
                                    GmoName = $"{Path.GetFileNameWithoutExtension(path)}_{i + 1}";
                                Gmos[i] = GmoName;
                            }
                            ChunkPicker Picker = new ChunkPicker(Gmos, "Select gmo file to load", selectedIndex: 0);
                            if (Picker.ShowDialog() == DialogResult.OK)
                            {
                                current = GmoFiles[Picker.SelectedIndex];
                            }
                        }
                    }
                    if (current != null)
                    {
                        current.MakeChunkNamesUnique();
                        GmoArrayFormat f = current.ApplyVertexOffsets();
                        model = new(current, f);
                        ReloadTree(true);
                    }
                }
            }
        }
        public static List<GmoModelTree> ImportGmo(string path)
        {
            List<GmoModelTree> GmoFiles = new();
            using (BinaryReader reader = new BinaryReader(File.OpenRead(path)))
            {
                long[] GmoOffsets = FindOffsets(reader, 776424783); //GMO magic
                for (int o = 0; o < GmoOffsets.Length; o++)
                {
                    for (int i = 0; i < GmoOffsets.Length; i++)
                    {
                        try
                        {
                            reader.BaseStream.Position = GmoOffsets[i];
                            GmoFile impFile = new GmoFile(reader);
                            impFile.ApplyVertexOffsets();
                            GmoFiles.Add(new (impFile));
                        }
                        catch
                        {

                        }
                    }
                }
            }
            return GmoFiles;
        }
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (model != null)
            {
                if (!String.IsNullOrEmpty(CurrentPath) && ExportFormat != null)
                {
                    GmoFile m = model.ToGmo();
                    if (ExportFormat == EFormat.Gmo)
                    {
                        m.Save(CurrentPath);
                    }
                    else if (ExportFormat == EFormat.Gms)
                    {
                        File.WriteAllText(CurrentPath, m.SaveAsText());
                    }
                }
                else
                {
                    saveAsToolStripMenuItem_Click(sender, e);
                }
            }
        }
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (model != null)
            {
                SaveFileDialog dialog = new SaveFileDialog
                {
                    Title = "Save your model file",
                    Filter = "Gmo file (*.gmo)|*.gmo|Gms file (*.gms)|*.gms"
                };
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    GmoFile m = model.ToGmo();
                    CurrentPath = dialog.FileName;
                    if (dialog.FilterIndex == 1)
                    {
                        ExportFormat = EFormat.Gmo;
                        m.Save(CurrentPath);
                    }
                    else if (dialog.FilterIndex == 2)
                    {
                        ExportFormat = EFormat.Gms;
                        File.WriteAllText(CurrentPath, m.SaveAsText());
                    }
                }
            }
        }
        private class StripColorsRenderer : ToolStripProfessionalRenderer
        {
            public StripColorsRenderer() : base(new StripColors()) { }
            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) { }
        }
        private class StripColors : ProfessionalColorTable
        {
            public override Color MenuItemSelected => Color.FromArgb(58, 65, 65);
            public override Color MenuBorder => MenuItemSelected;
            public override Color MenuItemPressedGradientBegin => MenuItemSelected;
            public override Color MenuItemPressedGradientEnd => MenuItemSelected;
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(32, 36, 35);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(32, 36, 35);
            public override Color MenuItemBorder => MenuItemSelected;
            public override Color StatusStripBorder => MenuItemSelected;
            public override Color ToolStripBorder => MenuItemSelected;
            public override Color ToolStripDropDownBackground => MenuItemSelected;
            public override Color ImageMarginGradientBegin => MenuItemSelected;
            public override Color ImageMarginGradientMiddle => MenuItemSelected;
            public override Color ImageMarginGradientEnd => MenuItemSelected;
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCCALCSIZE = 0x0083;//Standar Title Bar - Snap Window
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_MINIMIZE = 0xF020; //Minimize form (Before)
            const int SC_RESTORE = 0xF120; //Restore form (Before)
            const int WM_NCHITTEST = 0x0084;//Win32, Mouse Input Notification: Determine what part of the window corresponds to a point, allows to resize the form.
            const int resizeAreaSize = 10;
            #region Form Resize
            // Resize/WM_NCHITTEST values
            const int HTCLIENT = 1; //Represents the client area of the window
            const int HTLEFT = 10;  //Left border of a window, allows resize horizontally to the left
            const int HTRIGHT = 11; //Right border of a window, allows resize horizontally to the right
            const int HTTOP = 12;   //Upper-horizontal border of a window, allows resize vertically up
            const int HTTOPLEFT = 13;//Upper-left corner of a window border, allows resize diagonally to the left
            const int HTTOPRIGHT = 14;//Upper-right corner of a window border, allows resize diagonally to the right
            const int HTBOTTOM = 15; //Lower-horizontal border of a window, allows resize vertically down
            const int HTBOTTOMLEFT = 16;//Lower-left corner of a window border, allows resize diagonally to the left
            const int HTBOTTOMRIGHT = 17;//Lower-right corner of a window border, allows resize diagonally to the right
            if (m.Msg == WM_NCHITTEST)
            { //If the windows m is WM_NCHITTEST
                base.WndProc(ref m);
                if (this.WindowState == FormWindowState.Normal)//Resize the form if it is in normal state
                {
                    if ((int)m.Result == HTCLIENT)//If the result of the m (mouse pointer) is in the client area of the window
                    {
                        Point screenPoint = new Point(m.LParam.ToInt32()); //Gets screen point coordinates(X and Y coordinate of the pointer)                           
                        Point clientPoint = this.PointToClient(screenPoint); //Computes the location of the screen point into client coordinates                          
                        if (clientPoint.Y <= resizeAreaSize)//If the pointer is at the top of the form (within the resize area- X coordinate)
                        {
                            if (clientPoint.X <= resizeAreaSize) //If the pointer is at the coordinate X=0 or less than the resizing area(X=10) in 
                                m.Result = (IntPtr)HTTOPLEFT; //Resize diagonally to the left
                            else if (clientPoint.X < (this.Size.Width - resizeAreaSize))//If the pointer is at the coordinate X=11 or less than the width of the form(X=Form.Width-resizeArea)
                                m.Result = (IntPtr)HTTOP; //Resize vertically up
                            else //Resize diagonally to the right
                                m.Result = (IntPtr)HTTOPRIGHT;
                        }
                        else if (clientPoint.Y <= (this.Size.Height - resizeAreaSize)) //If the pointer is inside the form at the Y coordinate(discounting the resize area size)
                        {
                            if (clientPoint.X <= resizeAreaSize)//Resize horizontally to the left
                                m.Result = (IntPtr)HTLEFT;
                            else if (clientPoint.X > (this.Width - resizeAreaSize))//Resize horizontally to the right
                                m.Result = (IntPtr)HTRIGHT;
                        }
                        else
                        {
                            if (clientPoint.X <= resizeAreaSize)//Resize diagonally to the left
                                m.Result = (IntPtr)HTBOTTOMLEFT;
                            else if (clientPoint.X < (this.Size.Width - resizeAreaSize)) //Resize vertically down
                                m.Result = (IntPtr)HTBOTTOM;
                            else //Resize diagonally to the right
                                m.Result = (IntPtr)HTBOTTOMRIGHT;
                        }
                    }
                }
                return;
            }
            #endregion
            if (m.Msg == WM_NCCALCSIZE && m.WParam.ToInt32() == 1)
            {
                return;
            }
            if (m.Msg == WM_SYSCOMMAND)
            {
                int wParam = (m.WParam.ToInt32() & 0xFFF0);
                if (wParam == SC_MINIMIZE)  //Before
                    formSize = this.ClientSize;
                if (wParam == SC_RESTORE)// Restored form(Before)
                    this.Size = formSize;
            }
            base.WndProc(ref m);
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (WindowState != PreviousWindowState)
            {
                if (WindowState == FormWindowState.Maximized)
                {
                    MaximalizeBox.IconChar = IconChar.WindowRestore;
                    this.Padding = new Padding(10, 10, 10, 9); //9 at the bottom to not have a 1 pixel border
                }
                else
                {
                    MaximalizeBox.IconChar = IconChar.WindowMaximize;
                    this.Padding = new Padding(2);
                }
                PreviousWindowState = WindowState;
            }

        }

        private void MovePanel_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void MinimalizeBox_Click(object sender, EventArgs e)
        {
            formSize = this.ClientSize;
            this.WindowState = FormWindowState.Minimized;
        }

        private void MaximalizeBox_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                formSize = this.ClientSize;
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                this.Size = formSize;
            }
        }

        private void ExitBox_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void IconHover(object sender, EventArgs e)
        {
            IconPictureBox b = (IconPictureBox)sender;
            b.BackColor = Color.FromArgb(58, 65, 65);
        }
        private void IconHoverLeave(object sender, EventArgs e)
        {
            IconPictureBox b = (IconPictureBox)sender;
            b.BackColor = Color.FromArgb(32, 36, 35);
        }

        private void FileBtn_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            Point menuLocation = b.Location;
            menuLocation.Y += 42;
            FileMenuStrip.Show(this, menuLocation);
        }
        private void MainTreeView_NodeMouseClick(object? sender, TreeNodeMouseClickEventArgs e)
        {
            SelectedNode = e.Node;
            MainTreeView.SelectedNode = e.Node;
        }
        private static void CloseMotion()
        {
            PauseAnimation();
            Viewer.DisableMotion();
            MotionActive = false;
            Main.MotionPnl.Visible = false;
        }
        private void MainTreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            SelectedNode = e.Node;
            Viewer.DisableTexture();
            if (e.Node != null)
            {
                if (e.Node.Tag != null)
                {
                    ChunkPropertyGrid.SelectedObject = e.Node.Tag;
                    if (e.Node.Tag is GmoTreeTexture tex)
                    {
                        if (tex.Texture != null)
                        {
                            Viewer.CurrentTexture = tex.Name;
                            Viewer.DisableOnlyBones();
                            glControl.Invalidate();
                            CloseMotion();
                        }
                        else
                        {
                            Viewer.DisableOnlyBones();
                            Viewer.Reset();
                        }
                    }
                    else
                    {
                        if (e.Node.Tag is GmoModelTree)
                        {
                            CloseMotion();
                            Viewer.Reset();
                        }
                        else if (e.Node.Tag is GmoTreePart part)
                        {
                            CloseMotion();
                            Viewer.SetPart(part);
                        }
                        else if (e.Node.Tag is GmoTreeMesh mesh)
                        {
                            CloseMotion();
                            Viewer.SetMesh(mesh);
                        }
                        else if (e.Node.Tag is GmoTreeArrays arrays)
                        {
                            CloseMotion();
                            Viewer.SetArrays(arrays);
                        }
                        else if (e.Node.Tag is GmoTreeDrawArrays drawArrays)
                        {
                            CloseMotion();
                            Viewer.SetDrawArrays(drawArrays);
                        }
                        else if (e.Node.Tag is GmoTreeMaterial material)
                        {
                            CloseMotion();
                            Viewer.SetMaterial(material.Name);
                        }
                        else if (e.Node.Tag is GmoTreeLayer)
                        {
                            CloseMotion();
                            GmoTreeMaterial m = (GmoTreeMaterial)e.Node.Parent.Tag;
                            Viewer.SetMaterial(m.Name);
                        }
                        else if (e.Node.Tag is GmoTreeMotion motion)
                        {
                            Viewer.EnableModel();
                            Viewer.Reset();
                            MotionActive = true;
                            Viewer.SetMotion(motion.Tree.Motions.IndexOf(motion));
                            MotionLbl.Text = motion.Name;
                            MotionPnl.Visible = true;
                            PlayAnimation();
                        }
                        else if (e.Node.Tag is GmoTreeBone bone)
                        {
                            Viewer.EnableOnlyBones(bone.Name);
                        }
                        else
                        {
                            Viewer.DisableOnlyBones();
                            Viewer.Reset();
                        }
                    }
                }
                else
                {
                    ChunkPropertyGrid.SelectedObject = new Object();
                    if (e.Node.Text == "Bones" && e.Node.Parent.Tag is GmoModelTree)
                    {
                        Viewer.EnableOnlyBones();
                    }
                    else if (e.Node.Text == "Meshes" && e.Node.Parent.Tag is GmoTreePart part)
                    {
                        CloseMotion();
                        Viewer.SetPart(part);
                    }
                    else if (e.Node.Text == "Arrays" && e.Node.Parent.Tag is GmoTreePart part1)
                    {
                        CloseMotion();
                        GmoTreePart p = part1;
                        Viewer.SetArraysList(p.Arrays);
                    }
                    else
                    {
                        Viewer.EnableModel();
                        Viewer.Reset();
                    }
                }
            }
            else
            {
                ChunkPropertyGrid.SelectedObject = new Object();
                Viewer.DisableOnlyBones();
            }
        }
        private void OptionsBtn_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings(config);
            settings.ShowDialog();
            config = settings.config;
            config.Save(ConfigPath);

            if (Viewer.SwapGim != config.SwapGimRB)
            {
                Viewer.SwapGim = config.SwapGimRB;
                if (model != null)
                    Viewer.LoadTextures(model.Textures);
            }
            EnsureRecentListLength();
            Viewer.ApplyConfig(config);
        }
        public static GridItem? FindItem(GridItem item, string? name)
        {
            foreach (GridItem itemChild in item.GridItems)
            {
                if (itemChild.Label == name)
                {
                    return itemChild;
                }
                else
                {
                    GridItem? i = FindItem(itemChild, name);
                    if (i != null)
                        return i;
                }
            }
            return null;
        }
        public static void ReloadTree(bool FullReset = false, string NewName = "", string AddedName = "")
        {
            PauseAnimation();
            Viewer.DisableMotion();
            CloseMotion();
            Main.MotionPnl.Visible = false;
            MotionActive = false;

            if (model != null)
            {
                model.UpdateColorFormat();
                TreeViewState OldState = tree.GetExpandedNodes(NewName, AddedName);
                PopulateGmoTree(tree, model);
                string? itemName = string.Empty;
                if (chunkPropertyGrid.SelectedGridItem != null)
                {
                    itemName = chunkPropertyGrid.SelectedGridItem.Label;
                }
                chunkPropertyGrid.SelectedObject = new Object();
                Viewer.ResetCamera();
                Viewer.LoadTextures(model.Textures);
                Viewer.SetModel(model);
                if (!FullReset)
                    tree.SetExpandedNodes(OldState);
                chunkPropertyGrid.Select();
                if (itemName != string.Empty && chunkPropertyGrid.SelectedGridItem != null)
                {
                    GridItem Parent = chunkPropertyGrid.SelectedGridItem;
                    while (Parent.Parent != null)
                        Parent = Parent.Parent;
                    GridItem? selected = FindItem(Parent, itemName);
                    if (selected != null)
                        chunkPropertyGrid.SelectedGridItem = selected;
                }
            }
        }
        private void MainForm_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data != null)
            {
                string path = ((string[])e.Data.GetData(DataFormats.FileDrop, false))[0];
                if (File.Exists(path))
                    LoadGmo(path);
            }
        }

        private void MainForm_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

#pragma warning disable CS8604 // Possible null reference argument.
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
        private void ChunkPropertyGrid_PropertyValueChanged(object sender, PropertyValueChangedEventArgs e)
        {
            if (e.ChangedItem != null && e.ChangedItem.Label == "Name")
                ReloadTree(NewName:(string)e.ChangedItem.Value);
            else
                ReloadTree();
        }
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning restore CS8604 // Possible null reference argument.
        public static long[] FindOffsets(BinaryReader reader, int value)
        {
            List<long> offsets = new List<long>();
            long startPosition = reader.BaseStream.Position;
            long endPosition = reader.BaseStream.Length - sizeof(int);

            while (reader.BaseStream.Position <= endPosition)
            {
                if (reader.ReadInt32() == value)
                    offsets.Add(reader.BaseStream.Position - sizeof(int));
            }

            reader.BaseStream.Position = startPosition;
            return offsets.ToArray();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            string[] winpos = { this.ClientSize.Width.ToString(), this.ClientSize.Height.ToString(),
                this.Top.ToString(), this.Left.ToString(),
                (this.WindowState == FormWindowState.Maximized) ? true.ToString() : false.ToString(),
            MainSplit1.SplitterDistance.ToString(), MainSplit2.SplitterDistance.ToString()};
            File.WriteAllLines(WindowPosPath,winpos);
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                if (e.Shift && e.KeyCode == Keys.S)
                    saveAsToolStripMenuItem_Click(sender, e);
                else if (e.KeyCode == Keys.S)
                    saveToolStripMenuItem_Click(sender, e);
                else if (e.KeyCode == Keys.O)
                    openToolStripMenuItem_Click(sender, e);
                else if (e.KeyCode == Keys.N)
                    newToolStripMenuItem_Click(sender, e);
            }
            if (e.KeyCode == Keys.Space && MotionActive)
                ToggleAnimation();
        }
        private static void PlayAnimation()
        {
            PlayingAnimation = true;
            Viewer.PlayAnimation();
            Main.PlayPauseBtn.IconChar = IconChar.Pause;
        }
        private static void PauseAnimation()
        {
            PlayingAnimation = false;
            Viewer.PauseAnimation();
            Main.PlayPauseBtn.IconChar = IconChar.Play;
        }
        private static void ToggleAnimation()
        {
            if (PlayingAnimation)
                PauseAnimation();
            else
                PlayAnimation();
        }
        private void PLayPauseBtn_Click(object sender, EventArgs e)
        {
            ToggleAnimation();
        }

        private void PLayPauseBtn_MouseEnter(object sender, EventArgs e)
        {
            IconPictureBox SenderControl = (IconPictureBox)sender;
            SenderControl.IconColor = Color.LightGray;
        }

        private void PLayPauseBtn_MouseLeave(object sender, EventArgs e)
        {
            IconPictureBox SenderControl = (IconPictureBox)sender;
            SenderControl.IconColor = Color.White;
        }

        private void ForwardBtn_Click(object sender, EventArgs e)
        {
            if (PlayingAnimation)
                PauseAnimation();
            Viewer.AdvanceFrame();
        }

        private void BackwardBtn_Click(object sender, EventArgs e)
        {
            if (PlayingAnimation)
                PauseAnimation();
            Viewer.RetreatFrame();
        }

        private void CloseAnimationBtn_Click(object sender, EventArgs e)
        {
            PauseAnimation();
            Viewer.DisableMotion();
            MotionPnl.Visible = false;
            MotionActive = false;
        }
#pragma warning restore CS8622 // Nullability of reference types in type of parameter doesn't match the target delegate (possibly because of nullability attributes).
    }
}