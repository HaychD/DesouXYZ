using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DesouXYZ.AMF;

namespace DesouXYZ.Forms
{
    public partial class SesssionSetterBox : Form
    {
        public SesssionSetterBox()
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
        }

        private void SesssionSetterBox_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape)
            {
                if(MessageBox.Show("Do you confirm this to be a valid sessionID?", "DesouXYZ | Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Server.sessionId = sessionIdTxt.Text;
                    Close();
                }
            }
        }
    }
}
