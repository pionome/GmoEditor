using static GmoEditor.TreeFunc;
using static GmoEditor.GmoTree;
using PiosGmoLibrary;
using PiosGmoLibrary.GmoChunks;
using static PiosGmoLibrary.GmoEnums;
using static PiosGmoLibrary.Functions;
using System.Runtime.InteropServices;
using System.Drawing.Imaging;
using FontAwesome.Sharp;
using System.Reflection;
using System.Diagnostics;
using System.Data;
using static GJ.IO.BitMapMethods;
using static GmoEditor.GmoTree.GmoModelTree;
using System.Text;

namespace GmoEditor
{
    public partial class BlindDataEditor : Form
    {
        private Size formSize;
        private FormWindowState PreviousWindowState = FormWindowState.Normal;
        public bool Confirmed = false;
        public List<GmoBlindData> Output = new();
        public BlindDataEditor(List<GmoBlindData> BlindData)
        {
            InitializeComponent();
            this.Padding = new Padding(2);
            this.BackColor = Color.FromArgb(32, 36, 35);
            formSize = this.ClientSize;
            Output = BlindData;
            PopulateBlindData(BlindData);
        }
        // dll imports
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);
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
        private void RenderStateEditor_FormClosed(object sender, FormClosedEventArgs e)
        {

        }
        private void PopulateBlindData(List<GmoBlindData> BlindData)
        {
            for (int i = 0; i < BlindData.Count; i++)
            {
                BlindDataGridView.Rows.Add();
                BlindDataGridView.Rows[i].Cells[0].Value = BlindData[i].BlindName;
                if (BlindData[i].Data?.Length > 0)
                {
                    StringBuilder output = new();
                    if (BlindData[i].BlindName == "per3Helper")
                    {
                        output.Append($" {BitConverter.ToInt32(BlindData[i].Data, 0)}");
                        for (int j = 1; j < BlindData[i].Data.Length / 4; j++)
                            output.Append($" {BitConverter.ToSingle(BlindData[i].Data, j * 4):f6}");
                    }
                    else if ((BlindData[i].BlindName == "BlindData"))
                    {
                        output.Append($" {BitConverter.ToInt32(BlindData[i].Data, 0)}");
                        output.Append($" \"{Encoding.GetEncoding("Shift-JIS").GetString(BlindData[i].Data, 4, BlindData[i].Data.Length - 4).Replace("\0","")}\"");
                    }
                    else if (BlindData[i].BlindName == "UserProperty")
                    {
                        string value = Encoding.GetEncoding("Shift-JIS").GetString(BlindData[i].Data);
                        output.Append($" \"{value.Replace("\0", "")}\"");
                    }
                    else
                    {
                        for (int j = 0; j < BlindData[i].Data.Length / 4; j++)
                            output.Append($" {BitConverter.ToInt32(BlindData[i].Data, j * 4)}");
                    }
                    BlindDataGridView.Rows[i].Cells[1].Value = output.ToString();
                }
            }
        }

        private void YesBtn_Click(object sender, EventArgs e)
        {
            Output = new();
            try
            {
                for (int i = 0; i < BlindDataGridView.Rows.Count; i++)
                {
                    if (!String.IsNullOrWhiteSpace(BlindDataGridView.Rows[i].Cells[0].Value?.ToString()))
                    {
                        List<byte> BlindBytes = new();
                        if (BlindDataGridView.Rows[i].Cells[1].Value != null)
                        {
                            string InputData = BlindDataGridView.Rows[i].Cells[1].Value.ToString();
                            InputData = InputData.Replace("\t", " ");
                            while (InputData.Contains("  "))
                                InputData = InputData.Replace("  ", " ");
                            while (!String.IsNullOrWhiteSpace(InputData))
                            {
                                if (InputData.StartsWith('\"'))
                                {
                                    BlindBytes.AddRange(Encoding.GetEncoding("Shift-JIS").GetBytes(ReadName(InputData)));
                                    BlindBytes.Add(0);

                                    int aligned = Align(BlindBytes.Count, 4) - BlindBytes.Count;
                                    for (int j = 0; j < aligned; j++)
                                        BlindBytes.Add(0);

                                    InputData = SkipName(InputData);
                                }
                                else
                                {
                                    if (InputData.Contains(' '))
                                    {
                                        if (InputData[..InputData.IndexOf(' ')].Contains('.'))
                                            BlindBytes.AddRange(BitConverter.GetBytes(FloatFromString(InputData)));
                                        else
                                            BlindBytes.AddRange(BitConverter.GetBytes(IntFromString(InputData)));
                                    }
                                    else
                                    {
                                        if (InputData.Contains('.'))
                                            BlindBytes.AddRange(BitConverter.GetBytes(FloatFromString(InputData)));
                                        else
                                            BlindBytes.AddRange(BitConverter.GetBytes(IntFromString(InputData)));
                                    }
                                    InputData = JumpToNextValue(InputData);
                                }
                            }
                        }
                        GmoBlindData bd = new GmoBlindData(null, BlindDataGridView.Rows[i].Cells[0].Value.ToString(), BlindBytes.ToArray());

                        Output.Add(bd);
                    }
                }
                PopulateBlindData(Output);
                Confirmed = true;
            }
            catch (Exception ex)
            {

            }
        }

        private void RemoveBtn_Click(object sender, EventArgs e)
        {
            if (BlindDataGridView.SelectedRows.Count > 0)
            {
                BlindDataGridView.Rows.Remove(BlindDataGridView.SelectedRows[0]);
            }
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            BlindDataGridView.Rows.Add();
        }
    }

}