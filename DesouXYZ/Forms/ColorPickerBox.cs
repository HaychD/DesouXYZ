using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DesouXYZ.Forms;

namespace DesouXYZ.Forms
{
    public partial class ColorPickerBox : Form
    {

        public string ColorCode = "FFFFFF"; // default color code (White)

        public ColorPickerBox()
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
        }

        private void ColorPicker_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape)
            {
                ColorCode = hexCode.Text;
                Close();
            }
            else if(e.KeyCode == Keys.X && e.Alt)
            {
                if (!timer1.Enabled)
                    timer1.Start();
                else
                {
                    timer1.Stop();
                    ColorCode = hexCode.Text;
                }
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
            => hexCode.Text = ColorConverter.GetHexFromColor(ColorConverter.GetPixelColor(MousePosition.X, MousePosition.Y)).ToString().ToUpper();

        private void HexCode_IconRightClick(object sender, EventArgs e)
        {
            ColorPickerForm colorPickerForm = new ColorPickerForm();
            colorPickerForm.ShowDialog();
            hexCode.Text = colorPickerForm.ColorCode;
        }
    }
}
