using static GmoEditor.TreeFunc;
using static GmoEditor.GmoTree;
using PiosGmoLibrary;
using PiosGmoLibrary.GmoChunks;
using static PiosGmoLibrary.GmoEnums;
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
    public partial class RenderStateEditor : Form
    {
        private Size formSize;
        private FormWindowState PreviousWindowState = FormWindowState.Normal;
        public List<GmoRenderState> OutputStates = new();
        public RenderStateEditor(List<GmoRenderState> InputStates)
        {
            InitializeComponent();
            this.Padding = new Padding(2);
            this.BackColor = Color.FromArgb(32, 36, 35);
            formSize = this.ClientSize;

            for (int i = 0; i < InputStates.Count; i++)
            {
                switch (InputStates[i].State)
                {
                    case GmoState.LIGHTING:
                        LightingChk.Checked = true;
                        LightingNum.Value = InputStates[i].Value;
                        break;
                    case GmoState.FOG:
                        FogChk.Checked = true;
                        FogNum.Value = InputStates[i].Value;
                        break;
                    case GmoState.TEXTURE:
                        TextureChk.Checked = true;
                        TextureNum.Value = InputStates[i].Value;
                        break;
                    case GmoState.CULL_FACE:
                        CullFaceChk.Checked = true;
                        CullFaceNum.Value = InputStates[i].Value;
                        break;
                    case GmoState.DEPTH_TEST:
                        DepthTestChk.Checked = true;
                        DepthTestNum.Value = InputStates[i].Value;
                        break;
                    case GmoState.DEPTH_MASK:
                        DepthMaskChk.Checked = true;
                        DepthMaskNum.Value = InputStates[i].Value;
                        break;
                    case GmoState.ALPHA_TEST:
                        AlphaTestChk.Checked = true;
                        AlphaTestNum.Value = InputStates[i].Value;
                        break;
                    case GmoState.ALPHA_MASK:
                        AlphaMaskChk.Checked = true;
                        AlphaMaskNum.Value = InputStates[i].Value;
                        break;
                    case GmoState.FLIP_FACE:
                        FlipFaceChk.Checked = true;
                        FlipFaceNum.Value = InputStates[i].Value;
                        break;
                    case GmoState.FLIP_NORMAL:
                        FlipNormalChk.Checked = true;
                        FlipNormalNum.Value = InputStates[i].Value;
                        break;
                }
            }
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

        private void LightingChk_CheckedChanged(object sender, EventArgs e)
        {
            if (LightingChk.Checked)
            {
                LightingNum.Enabled = true;
                LightingChk.ForeColor = Color.White;
            }
            else
            {
                LightingNum.Enabled = false;
                LightingNum.Value = 0;
                LightingChk.ForeColor = Color.DimGray;
            }
        }

        private void FogChk_CheckedChanged(object sender, EventArgs e)
        {
            if (FogChk.Checked)
            {
                FogNum.Enabled = true;
                FogChk.ForeColor = Color.White;
            }
            else
            {
                FogNum.Enabled = false;
                FogNum.Value = 0;
                FogChk.ForeColor = Color.DimGray;
            }
        }

        private void TextureChk_CheckedChanged(object sender, EventArgs e)
        {
            if (TextureChk.Checked)
            {
                TextureNum.Enabled = true;
                TextureChk.ForeColor = Color.White;
            }
            else
            {
                TextureNum.Enabled = false;
                TextureNum.Value = 0;
                TextureChk.ForeColor = Color.DimGray;
            }
        }

        private void CullFaceChk_CheckedChanged(object sender, EventArgs e)
        {
            if (CullFaceChk.Checked)
            {
                CullFaceNum.Enabled = true;
                CullFaceChk.ForeColor = Color.White;
            }
            else
            {
                CullFaceNum.Enabled = false;
                CullFaceNum.Value = 0;
                CullFaceChk.ForeColor = Color.DimGray;
            }
        }

        private void AlphaMaskChk_CheckedChanged(object sender, EventArgs e)
        {
            if (AlphaMaskChk.Checked)
            {
                AlphaMaskNum.Enabled = true;
                AlphaMaskChk.ForeColor = Color.White;
            }
            else
            {
                AlphaMaskNum.Enabled = false;
                AlphaMaskNum.Value = 0;
                AlphaMaskChk.ForeColor = Color.DimGray;
            }
        }

        private void DepthTestChk_CheckedChanged(object sender, EventArgs e)
        {
            if (DepthTestChk.Checked)
            {
                DepthTestNum.Enabled = true;
                DepthTestChk.ForeColor = Color.White;
            }
            else
            {
                DepthTestNum.Enabled = false;
                DepthTestNum.Value = 0;
                DepthTestChk.ForeColor = Color.DimGray;
            }
        }

        private void AlphaTestChk_CheckedChanged(object sender, EventArgs e)
        {
            if (AlphaTestChk.Checked)
            {
                AlphaTestNum.Enabled = true;
                AlphaTestChk.ForeColor = Color.White;
            }
            else
            {
                AlphaTestNum.Enabled = false;
                AlphaTestNum.Value = 0;
                AlphaTestChk.ForeColor = Color.DimGray;
            }
        }

        private void DepthMaskChk_CheckedChanged(object sender, EventArgs e)
        {
            if (DepthMaskChk.Checked)
            {
                DepthMaskNum.Enabled = true;
                DepthMaskChk.ForeColor = Color.White;
            }
            else
            {
                DepthMaskNum.Enabled = false;
                DepthMaskNum.Value = 0;
                DepthMaskChk.ForeColor = Color.DimGray;
            }
        }

        private void FlipFaceChk_CheckedChanged(object sender, EventArgs e)
        {
            if (FlipFaceChk.Checked)
            {
                FlipFaceNum.Enabled = true;
                FlipFaceChk.ForeColor = Color.White;
            }
            else
            {
                FlipFaceNum.Enabled = false;
                FlipFaceNum.Value = 1;
                FlipFaceChk.ForeColor = Color.DimGray;
            }
        }
        private void FlipNormalChk_CheckedChanged(object sender, EventArgs e)
        {
            if (FlipNormalChk.Checked)
            {
                FlipNormalNum.Enabled = true;
                FlipNormalChk.ForeColor = Color.White;
            }
            else
            {
                FlipNormalNum.Enabled = false;
                FlipNormalNum.Value = 1;
                FlipNormalChk.ForeColor = Color.DimGray;
            }
        }
        private void RenderStateEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (LightingChk.Checked)
                OutputStates.Add(new GmoRenderState(null, GmoState.LIGHTING, (int)LightingNum.Value));
            if (FogChk.Checked)
                OutputStates.Add(new GmoRenderState(null, GmoState.FOG, (int)FogNum.Value));
            if (TextureChk.Checked)
                OutputStates.Add(new GmoRenderState(null, GmoState.TEXTURE, (int)TextureNum.Value));
            if (CullFaceChk.Checked)
                OutputStates.Add(new GmoRenderState(null, GmoState.CULL_FACE, (int)CullFaceNum.Value));
            if (DepthTestChk.Checked)
                OutputStates.Add(new GmoRenderState(null, GmoState.DEPTH_TEST, (int)DepthTestNum.Value));
            if (DepthMaskChk.Checked)
                OutputStates.Add(new GmoRenderState(null, GmoState.DEPTH_MASK, (int)DepthMaskNum.Value));
            if (AlphaTestChk.Checked)
                OutputStates.Add(new GmoRenderState(null, GmoState.ALPHA_TEST, (int)AlphaTestNum.Value));
            if (AlphaMaskChk.Checked)
                OutputStates.Add(new GmoRenderState(null, GmoState.ALPHA_MASK, (int)AlphaMaskNum.Value));
            if (FlipFaceChk.Checked)
                OutputStates.Add(new GmoRenderState(null, GmoState.FLIP_FACE, (int)FlipFaceNum.Value));
            if (FlipNormalChk.Checked)
                OutputStates.Add(new GmoRenderState(null, GmoState.FLIP_NORMAL, (int)FlipNormalNum.Value));
        }
    }

}