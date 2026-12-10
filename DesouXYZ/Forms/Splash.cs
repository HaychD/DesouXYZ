using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace DesouXYZ
{
    public partial class Splash : Form
    {
        public Splash()
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();

            Guna.UI.Lib.GraphicsHelper.ShadowForm(this);
            Opacity = 0;
            timer1.Start();
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if(Opacity >= 1)
            {
                Opacity = 1;
                timer1.Stop();
                backgroundWorker1.RunWorkerAsync();
            }
            else
                Opacity += 0.05;
        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            if(Opacity <= 0)
            {
                Opacity = 0;
                timer2.Stop();
                Hide();
                MainFrm main = new MainFrm();
                main.Show();
            }
            else
                Opacity -= 0.05;
        }

        private void BackgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
            => Thread.Sleep(2500);

        private void BackgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
            => timer2.Start();
    }
}
