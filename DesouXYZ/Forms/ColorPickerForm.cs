using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesouXYZ.Forms
{
    public partial class ColorPickerForm : Form
    {

        public string ColorCode = "FFFFFF"; // default color (White)
        private bool IsClosing = false;

        public ColorPickerForm()
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();

            Guna.UI.Lib.GraphicsHelper.ShadowForm(this);
            Opacity = 0;
            timer1.Start();
        }

        private void ColorPickerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(!IsClosing)
            {
                e.Cancel = true;
                timer3.Start();
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (Opacity >= 1)
            {
                Opacity = 1;
                timer1.Stop();
            }
            else
                Opacity += 0.05;
        }

        private void Red_TextChanged(object sender, EventArgs e)
        {
            if(int.TryParse(red.Text, out int result))
                redSlider.Value = result;
        }

        private void Green_TextChanged(object sender, EventArgs e)
        {
            if(int.TryParse(green.Text, out int result))
                greenSlider.Value = result;
        }

        private void Blue_TextChanged(object sender, EventArgs e)
        {
            if(int.TryParse(blue.Text, out int result))
                blueSlider.Value = result;
        }

        private void Timer3_Tick(object sender, EventArgs e)
        {
            colorPanel.BackColor = Color.FromArgb(redSlider.Value, greenSlider.Value, blueSlider.Value);
            red.Text = redSlider.Value.ToString();
            green.Text = greenSlider.Value.ToString();
            blue.Text = blueSlider.Value.ToString();
        }

        private void Timer3_Tick_1(object sender, EventArgs e)
        {
            if (Opacity <= 0)
            {
                Opacity = 0;
                timer2.Stop();
                IsClosing = true;
                ColorCode = ColorConverter.GetHexFromRgb("rgb(" + red.Text + ", " + green.Text + ", " + blue.Text + ")");
                Close();
            }
            else
                Opacity -= 0.05;
        }
    }
}
