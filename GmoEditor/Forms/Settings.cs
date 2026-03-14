using static GmoEditor.TreeFunc;
using static GmoEditor.GmoTree;
using PiosGmoLibrary;
using System.Runtime.InteropServices;
using System.Drawing.Imaging;
using FontAwesome.Sharp;
using System.Reflection;
using System.Diagnostics;
using System.Data;
using static GJ.IO.BitMapMethods;
using static GmoEditor.GmoTree.GmoModelTree;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GmoEditor
{
    public partial class Settings : Form
    {
        private Size formSize;
        private FormWindowState PreviousWindowState = FormWindowState.Normal;
        public Config config;
        public Settings(Config cnf)
        {
            InitializeComponent();
            this.Padding = new Padding(2);
            this.BackColor = Color.FromArgb(32, 36, 35);
            formSize = this.ClientSize;
            config = cnf;
        }
        // dlll imports
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
           int nLeftRect,     // x-coordinate of upper-left corner
           int nTopRect,      // y-coordinate of upper-left corner
           int nRightRect,    // x-coordinate of lower-right corner
           int nBottomRect,   // y-coordinate of lower-right corner
           int nWidthEllipse, // width of ellipse
           int nHeightEllipse // height of ellipse
        );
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
                    this.Padding = new Padding(10, 10, 10, 9); //9 at the bottom to not have a 1 pixel border
                }
                else
                {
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
            Close();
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

        private void Settings_Load(object sender, EventArgs e)
        {
            LoadConfig();
        }

        void LoadConfig()
        {
            if (config.ConvertTextures == Config.YesNoAsk.Yes)
                ConvertTexturesYes_Click(ConvertTexturesYes, new());
            else if (config.ConvertTextures == Config.YesNoAsk.No)
                ConvertTexturesNo_Click(ConvertTexturesNo, new());
            else if (config.ConvertTextures == Config.YesNoAsk.Ask)
                ConvertTexturesAsk_Click(ConvertTexturesAsk, new());

            if (config.KeepOriginalExtensionAfterConverting)
                KeepExtensionYes_Click(KeepExtensionYes, new());
            else
                KeepExtensionNo_Click(KeepExtensionNo, new());

            if (config.SwapGimRB)
                SwapRBYes_Click(SwapRBYes, new());
            else
                SwapRBNo_Click(SwapRBNo, new());

            if (config.RotateModels)
                RotateModelsYes_Click(RotateModelsYes, new());
            else
                RotateModelsNo_Click(RotateModelsNo, new());
            if (config.RememberWindowSizeAndPos)
                RemWinYes_Click(RotateModelsYes, new());
            else
                RemWinNo_Click(RotateModelsNo, new());

            if (config.RemoveBones == Config.YesNoAsk.Yes)
                RemoveBonesYes_Click(RemoveBonesYes, new());
            else if (config.RemoveBones == Config.YesNoAsk.No)
                RemoveBonesNo_Click(RemoveBonesNo, new());
            else if (config.RemoveBones == Config.YesNoAsk.Ask)
                RemoveBonesAsk_Click(RemoveBonesAsk, new());

            BGColorBtn.BackColor = config.BackgroundColor;

            RecentFilesLimitTxt.Text = config.RecentFilesLimit.ToString();
        }

        private void ConvertTexturesYes_Click(object sender, EventArgs e)
        {
            ConvertTexturesYes.Checked = true;
            ConvertTexturesNo.Checked = false;
            ConvertTexturesAsk.Checked = false;
            config.ConvertTextures = Config.YesNoAsk.Yes;
        }

        private void ConvertTexturesNo_Click(object sender, EventArgs e)
        {
            ConvertTexturesYes.Checked = false;
            ConvertTexturesNo.Checked = true;
            ConvertTexturesAsk.Checked = false;
            config.ConvertTextures = Config.YesNoAsk.No;
        }

        private void ConvertTexturesAsk_Click(object sender, EventArgs e)
        {
            ConvertTexturesYes.Checked = false;
            ConvertTexturesNo.Checked = false;
            ConvertTexturesAsk.Checked = true;
            config.ConvertTextures = Config.YesNoAsk.Ask;
        }

        private void KeepExtensionYes_Click(object sender, EventArgs e)
        {
            KeepExtensionYes.Checked = true;
            KeepExtensionNo.Checked = false;
            config.KeepOriginalExtensionAfterConverting = true;
        }

        private void KeepExtensionNo_Click(object sender, EventArgs e)
        {
            KeepExtensionYes.Checked = false;
            KeepExtensionNo.Checked = true;
            config.KeepOriginalExtensionAfterConverting = false;
        }

        private void RestoreBtn_Click(object sender, EventArgs e)
        {
            config = new();
            LoadConfig();
        }

        private void SwapRBYes_Click(object sender, EventArgs e)
        {
            SwapRBYes.Checked = true;
            SwapRBNo.Checked = false;
            config.SwapGimRB = true;
        }

        private void SwapRBNo_Click(object sender, EventArgs e)
        {
            SwapRBYes.Checked = false;
            SwapRBNo.Checked = true;
            config.SwapGimRB = false;
        }

        private void RotateModelsYes_Click(object sender, EventArgs e)
        {
            RotateModelsYes.Checked = true;
            RotateModelsNo.Checked = false;
            config.RotateModels = true;
        }

        private void RotateModelsNo_Click(object sender, EventArgs e)
        {
            RotateModelsYes.Checked = false;
            RotateModelsNo.Checked = true;
            config.RotateModels = false;
        }

        private void BGColorBtn_Click(object sender, EventArgs e)
        {
            ColorDialog CD = new ColorDialog();
            CD.Color = config.BackgroundColor;
            if (CD.ShowDialog() == DialogResult.OK)
            {
                config.BackgroundColor = CD.Color;
                BGColorBtn.BackColor = CD.Color;
            }
        }
        private void RemWinYes_Click(object sender, EventArgs e)
        {
            RemWinYes.Checked = true;
            RemWinNo.Checked = false;
            config.RememberWindowSizeAndPos = true;
        }

        private void RemWinNo_Click(object sender, EventArgs e)
        {
            RemWinYes.Checked = false;
            RemWinNo.Checked = true;
            config.RememberWindowSizeAndPos = false;
        }

        private void RecentFilesLimitTxt_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(RecentFilesLimitTxt.Text, out int num))
                config.RecentFilesLimit = num;
        }

        private void RemoveBonesYes_Click(object sender, EventArgs e)
        {
            RemoveBonesYes.Checked = true;
            RemoveBonesNo.Checked = false;
            RemoveBonesAsk.Checked = false;
            config.RemoveBones = Config.YesNoAsk.Yes;
        }

        private void RemoveBonesNo_Click(object sender, EventArgs e)
        {
            RemoveBonesYes.Checked = false;
            RemoveBonesNo.Checked = true;
            RemoveBonesAsk.Checked = false;
            config.RemoveBones = Config.YesNoAsk.No;
        }

        private void RemoveBonesAsk_Click(object sender, EventArgs e)
        {
            RemoveBonesYes.Checked = false;
            RemoveBonesNo.Checked = false;
            RemoveBonesAsk.Checked = true;
            config.RemoveBones = Config.YesNoAsk.Ask;
        }
    }

    public class Config
    {
        public static Config? Read(string path)
        {
            return JsonConvert.DeserializeObject<Config>(File.ReadAllText(path));
        }
        public void Save(string path)
        {
            string JsonToWrite = JsonConvert.SerializeObject(this, Formatting.Indented);
            File.WriteAllText(path,JsonToWrite);
        }
        public Config()
        {
            ConvertTextures = YesNoAsk.Ask;
            KeepOriginalExtensionAfterConverting = false;
            SwapGimRB = true;
            RotateModels = true;
            BackgroundColor = Color.DeepSkyBlue;
            RememberWindowSizeAndPos = true;
            RememberSliderPos = true;
            RecentFilesLimit = 10;
            RemoveBones = YesNoAsk.Ask;
        }
        [JsonConverter(typeof(StringEnumConverter))]
        public enum YesNoAsk
        {
            Yes,
            No,
            Ask
        }
        public bool KeepOriginalExtensionAfterConverting;
        public YesNoAsk ConvertTextures;
        public bool SwapGimRB;
        public bool RotateModels;
        public Color BackgroundColor;
        public bool RememberWindowSizeAndPos;
        public bool RememberSliderPos;
        public int RecentFilesLimit;
        public YesNoAsk RemoveBones;
    }
}