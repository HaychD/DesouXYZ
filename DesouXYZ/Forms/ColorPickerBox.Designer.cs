
namespace DesouXYZ.Forms
{
    partial class ColorPickerBox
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ColorPickerBox));
            this.hexCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // hexCode
            // 
            this.hexCode.Animated = true;
            this.hexCode.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(134)))), ((int)(((byte)(203)))));
            this.hexCode.BorderRadius = 5;
            this.hexCode.BorderThickness = 2;
            this.hexCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.hexCode.DefaultText = "";
            this.hexCode.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.hexCode.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.hexCode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.hexCode.DisabledState.Parent = this.hexCode;
            this.hexCode.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.hexCode.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(53)))));
            this.hexCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(134)))), ((int)(((byte)(203)))));
            this.hexCode.FocusedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(53)))));
            this.hexCode.FocusedState.ForeColor = System.Drawing.Color.White;
            this.hexCode.FocusedState.Parent = this.hexCode;
            this.hexCode.FocusedState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.hexCode.ForeColor = System.Drawing.Color.White;
            this.hexCode.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(29)))), ((int)(((byte)(35)))));
            this.hexCode.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(44)))), ((int)(((byte)(53)))));
            this.hexCode.HoverState.ForeColor = System.Drawing.Color.White;
            this.hexCode.HoverState.Parent = this.hexCode;
            this.hexCode.HoverState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.hexCode.IconLeft = ((System.Drawing.Image)(resources.GetObject("hexCode.IconLeft")));
            this.hexCode.IconRight = ((System.Drawing.Image)(resources.GetObject("hexCode.IconRight")));
            this.hexCode.Location = new System.Drawing.Point(12, 12);
            this.hexCode.Name = "hexCode";
            this.hexCode.PasswordChar = '\0';
            this.hexCode.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.hexCode.PlaceholderText = "Hex (FFFFFF)";
            this.hexCode.ReadOnly = true;
            this.hexCode.SelectedText = "";
            this.hexCode.ShadowDecoration.Parent = this.hexCode;
            this.hexCode.Size = new System.Drawing.Size(200, 37);
            this.hexCode.TabIndex = 1;
            this.hexCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.hexCode.IconRightClick += new System.EventHandler(this.HexCode_IconRightClick);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // ColorPickerBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Purple;
            this.ClientSize = new System.Drawing.Size(227, 61);
            this.Controls.Add(this.hexCode);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ColorPickerBox";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DesouXYZ | ColorPickerBox";
            this.TransparencyKey = System.Drawing.Color.Purple;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ColorPicker_KeyDown);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox hexCode;
        private System.Windows.Forms.Timer timer1;
    }
}