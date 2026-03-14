using System.Runtime.InteropServices;
using FontAwesome.Sharp;

namespace GmoEditor
{
    public partial class StringInput : Form
    {
        public string InputString = String.Empty;
        public StringInput(string Title, string Caption)
        {
            InitializeComponent();
            TitleLbl.Text = Title;
            MainText.Text = Caption;
            this.Padding = new Padding(2);
            this.BackColor = Color.FromArgb(32, 36, 35);

            InputTextBox.Focus();
            this.ActiveControl = InputTextBox;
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
 
            if (m.Msg == WM_NCCALCSIZE && m.WParam.ToInt32() == 1)
            {
                return;
            }
            base.WndProc(ref m);
        }

        private void MovePanel_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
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

        private void OkBtn_Click(object sender, EventArgs e)
        {
            if (InputTextBox.Text != String.Empty)
            {
                InputString = InputTextBox.Text;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void ExitBox_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void InputTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void InputTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(InputTextBox.Text) && e.KeyChar == (char)Keys.Enter)
                OkBtn_Click(sender, e);
        }
    }
}