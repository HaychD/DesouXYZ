
namespace DesouXYZ.Forms
{
    partial class SesssionSetterBox
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.sessionIdTxt = new Guna.UI2.WinForms.Guna2TextBox();
            this.SuspendLayout();
            // 
            // sessionIdTxt
            // 
            this.sessionIdTxt.Animated = true;
            this.sessionIdTxt.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(134)))), ((int)(((byte)(203)))));
            this.sessionIdTxt.BorderRadius = 5;
            this.sessionIdTxt.BorderThickness = 2;
            this.sessionIdTxt.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.sessionIdTxt.DefaultText = "";
            this.sessionIdTxt.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.sessionIdTxt.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.sessionIdTxt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.sessionIdTxt.DisabledState.Parent = this.sessionIdTxt;
            this.sessionIdTxt.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.sessionIdTxt.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(53)))));
            this.sessionIdTxt.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(134)))), ((int)(((byte)(203)))));
            this.sessionIdTxt.FocusedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(53)))));
            this.sessionIdTxt.FocusedState.ForeColor = System.Drawing.Color.White;
            this.sessionIdTxt.FocusedState.Parent = this.sessionIdTxt;
            this.sessionIdTxt.FocusedState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.sessionIdTxt.ForeColor = System.Drawing.Color.White;
            this.sessionIdTxt.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(29)))), ((int)(((byte)(35)))));
            this.sessionIdTxt.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(53)))));
            this.sessionIdTxt.HoverState.ForeColor = System.Drawing.Color.White;
            this.sessionIdTxt.HoverState.Parent = this.sessionIdTxt;
            this.sessionIdTxt.HoverState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.sessionIdTxt.Location = new System.Drawing.Point(12, 12);
            this.sessionIdTxt.Name = "sessionIdTxt";
            this.sessionIdTxt.PasswordChar = '\0';
            this.sessionIdTxt.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.sessionIdTxt.PlaceholderText = "Session ID";
            this.sessionIdTxt.SelectedText = "";
            this.sessionIdTxt.ShadowDecoration.Parent = this.sessionIdTxt;
            this.sessionIdTxt.Size = new System.Drawing.Size(279, 37);
            this.sessionIdTxt.TabIndex = 2;
            this.sessionIdTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // SesssionSetterBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Purple;
            this.ClientSize = new System.Drawing.Size(303, 61);
            this.Controls.Add(this.sessionIdTxt);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SesssionSetterBox";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DesouXYZ | SesssionSetterBox";
            this.TransparencyKey = System.Drawing.Color.Purple;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SesssionSetterBox_KeyDown);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2TextBox sessionIdTxt;
    }
}