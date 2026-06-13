namespace _10_Color_Pick_app
{
    partial class Form1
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
            this.tb_red = new System.Windows.Forms.TrackBar();
            this.tb_Blue = new System.Windows.Forms.TrackBar();
            this.tb_Green = new System.Windows.Forms.TrackBar();
            this.ConfirmPick = new System.Windows.Forms.Button();
            this.Reset = new System.Windows.Forms.Button();
            this.pl_ColorModel = new System.Windows.Forms.Panel();
            this.rb_RGB = new System.Windows.Forms.RadioButton();
            this.rb_CMY = new System.Windows.Forms.RadioButton();
            this.lb_RedValue = new System.Windows.Forms.Label();
            this.lb_GreenValue = new System.Windows.Forms.Label();
            this.lb_BlueValue = new System.Windows.Forms.Label();
            this.lb_BluePercent = new System.Windows.Forms.Label();
            this.lb_GreenPercent = new System.Windows.Forms.Label();
            this.lb_RedPercent = new System.Windows.Forms.Label();
            this.lbl_BlueText = new System.Windows.Forms.Label();
            this.lbl_GreenText = new System.Windows.Forms.Label();
            this.lbl_RedText = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tb_red)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tb_Blue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tb_Green)).BeginInit();
            this.pl_ColorModel.SuspendLayout();
            this.SuspendLayout();
            // 
            // tb_red
            // 
            this.tb_red.BackColor = System.Drawing.Color.IndianRed;
            this.tb_red.LargeChange = 25;
            this.tb_red.Location = new System.Drawing.Point(12, 93);
            this.tb_red.Maximum = 255;
            this.tb_red.Name = "tb_red";
            this.tb_red.Size = new System.Drawing.Size(753, 45);
            this.tb_red.TabIndex = 1;
            this.tb_red.Scroll += new System.EventHandler(this.tb_red_Scroll);
            // 
            // tb_Blue
            // 
            this.tb_Blue.BackColor = System.Drawing.Color.Blue;
            this.tb_Blue.LargeChange = 25;
            this.tb_Blue.Location = new System.Drawing.Point(12, 270);
            this.tb_Blue.Maximum = 255;
            this.tb_Blue.Name = "tb_Blue";
            this.tb_Blue.Size = new System.Drawing.Size(753, 45);
            this.tb_Blue.TabIndex = 3;
            this.tb_Blue.Scroll += new System.EventHandler(this.tb_Blue_Scroll);
            // 
            // tb_Green
            // 
            this.tb_Green.BackColor = System.Drawing.Color.Green;
            this.tb_Green.LargeChange = 25;
            this.tb_Green.Location = new System.Drawing.Point(12, 183);
            this.tb_Green.Maximum = 255;
            this.tb_Green.Name = "tb_Green";
            this.tb_Green.Size = new System.Drawing.Size(753, 45);
            this.tb_Green.TabIndex = 2;
            this.tb_Green.Scroll += new System.EventHandler(this.tb_Green_Scroll);
            // 
            // ConfirmPick
            // 
            this.ConfirmPick.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConfirmPick.Location = new System.Drawing.Point(12, 355);
            this.ConfirmPick.Name = "ConfirmPick";
            this.ConfirmPick.Size = new System.Drawing.Size(285, 66);
            this.ConfirmPick.TabIndex = 0;
            this.ConfirmPick.Text = "pick color";
            this.ConfirmPick.UseVisualStyleBackColor = true;
            this.ConfirmPick.Click += new System.EventHandler(this.button1_Click);
            // 
            // Reset
            // 
            this.Reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Reset.Location = new System.Drawing.Point(480, 355);
            this.Reset.Name = "Reset";
            this.Reset.Size = new System.Drawing.Size(285, 66);
            this.Reset.TabIndex = 4;
            this.Reset.Text = "Reset to default";
            this.Reset.UseVisualStyleBackColor = true;
            this.Reset.Click += new System.EventHandler(this.button2_Click);
            // 
            // pl_ColorModel
            // 
            this.pl_ColorModel.Controls.Add(this.rb_CMY);
            this.pl_ColorModel.Controls.Add(this.rb_RGB);
            this.pl_ColorModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pl_ColorModel.Location = new System.Drawing.Point(12, 13);
            this.pl_ColorModel.Name = "pl_ColorModel";
            this.pl_ColorModel.Size = new System.Drawing.Size(285, 56);
            this.pl_ColorModel.TabIndex = 5;
            // 
            // rb_RGB
            // 
            this.rb_RGB.AutoSize = true;
            this.rb_RGB.Location = new System.Drawing.Point(22, 21);
            this.rb_RGB.Name = "rb_RGB";
            this.rb_RGB.Size = new System.Drawing.Size(119, 24);
            this.rb_RGB.TabIndex = 0;
            this.rb_RGB.TabStop = true;
            this.rb_RGB.Tag = "RGB";
            this.rb_RGB.Text = "RGB Model";
            this.rb_RGB.UseVisualStyleBackColor = true;
            this.rb_RGB.CheckedChanged += new System.EventHandler(this.rb_RGB_CheckedChanged);
            // 
            // rb_CMY
            // 
            this.rb_CMY.AutoSize = true;
            this.rb_CMY.Location = new System.Drawing.Point(159, 21);
            this.rb_CMY.Name = "rb_CMY";
            this.rb_CMY.Size = new System.Drawing.Size(118, 24);
            this.rb_CMY.TabIndex = 1;
            this.rb_CMY.TabStop = true;
            this.rb_CMY.Tag = "CMY";
            this.rb_CMY.Text = "CMY Model";
            this.rb_CMY.UseVisualStyleBackColor = true;
            this.rb_CMY.CheckedChanged += new System.EventHandler(this.rb_CMY_CheckedChanged);
            // 
            // lb_RedValue
            // 
            this.lb_RedValue.AutoSize = true;
            this.lb_RedValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_RedValue.Location = new System.Drawing.Point(18, 70);
            this.lb_RedValue.Name = "lb_RedValue";
            this.lb_RedValue.Size = new System.Drawing.Size(19, 20);
            this.lb_RedValue.TabIndex = 6;
            this.lb_RedValue.Text = "0";
            // 
            // lb_GreenValue
            // 
            this.lb_GreenValue.AutoSize = true;
            this.lb_GreenValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_GreenValue.Location = new System.Drawing.Point(21, 160);
            this.lb_GreenValue.Name = "lb_GreenValue";
            this.lb_GreenValue.Size = new System.Drawing.Size(19, 20);
            this.lb_GreenValue.TabIndex = 7;
            this.lb_GreenValue.Text = "0";
            // 
            // lb_BlueValue
            // 
            this.lb_BlueValue.AutoSize = true;
            this.lb_BlueValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_BlueValue.Location = new System.Drawing.Point(21, 247);
            this.lb_BlueValue.Name = "lb_BlueValue";
            this.lb_BlueValue.Size = new System.Drawing.Size(19, 20);
            this.lb_BlueValue.TabIndex = 8;
            this.lb_BlueValue.Text = "0";
            // 
            // lb_BluePercent
            // 
            this.lb_BluePercent.AutoSize = true;
            this.lb_BluePercent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_BluePercent.Location = new System.Drawing.Point(729, 247);
            this.lb_BluePercent.Name = "lb_BluePercent";
            this.lb_BluePercent.Size = new System.Drawing.Size(39, 20);
            this.lb_BluePercent.TabIndex = 11;
            this.lb_BluePercent.Text = "0 %";
            // 
            // lb_GreenPercent
            // 
            this.lb_GreenPercent.AutoSize = true;
            this.lb_GreenPercent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_GreenPercent.Location = new System.Drawing.Point(729, 160);
            this.lb_GreenPercent.Name = "lb_GreenPercent";
            this.lb_GreenPercent.Size = new System.Drawing.Size(39, 20);
            this.lb_GreenPercent.TabIndex = 10;
            this.lb_GreenPercent.Text = "0 %";
            // 
            // lb_RedPercent
            // 
            this.lb_RedPercent.AutoSize = true;
            this.lb_RedPercent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_RedPercent.Location = new System.Drawing.Point(726, 70);
            this.lb_RedPercent.Name = "lb_RedPercent";
            this.lb_RedPercent.Size = new System.Drawing.Size(39, 20);
            this.lb_RedPercent.TabIndex = 9;
            this.lb_RedPercent.Text = "0 %";
            // 
            // lbl_BlueText
            // 
            this.lbl_BlueText.AutoSize = true;
            this.lbl_BlueText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_BlueText.Location = new System.Drawing.Point(358, 247);
            this.lbl_BlueText.Name = "lbl_BlueText";
            this.lbl_BlueText.Size = new System.Drawing.Size(14, 20);
            this.lbl_BlueText.TabIndex = 14;
            this.lbl_BlueText.Text = ".";
            // 
            // lbl_GreenText
            // 
            this.lbl_GreenText.AutoSize = true;
            this.lbl_GreenText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_GreenText.Location = new System.Drawing.Point(358, 160);
            this.lbl_GreenText.Name = "lbl_GreenText";
            this.lbl_GreenText.Size = new System.Drawing.Size(14, 20);
            this.lbl_GreenText.TabIndex = 13;
            this.lbl_GreenText.Text = ".";
            // 
            // lbl_RedText
            // 
            this.lbl_RedText.AutoSize = true;
            this.lbl_RedText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_RedText.Location = new System.Drawing.Point(355, 70);
            this.lbl_RedText.Name = "lbl_RedText";
            this.lbl_RedText.Size = new System.Drawing.Size(14, 20);
            this.lbl_RedText.TabIndex = 12;
            this.lbl_RedText.Text = ".";
            // 
            // Form1
            // 
            this.AcceptButton = this.ConfirmPick;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_BlueText);
            this.Controls.Add(this.lbl_GreenText);
            this.Controls.Add(this.lbl_RedText);
            this.Controls.Add(this.lb_BluePercent);
            this.Controls.Add(this.lb_GreenPercent);
            this.Controls.Add(this.lb_RedPercent);
            this.Controls.Add(this.lb_BlueValue);
            this.Controls.Add(this.lb_GreenValue);
            this.Controls.Add(this.lb_RedValue);
            this.Controls.Add(this.pl_ColorModel);
            this.Controls.Add(this.Reset);
            this.Controls.Add(this.ConfirmPick);
            this.Controls.Add(this.tb_Green);
            this.Controls.Add(this.tb_Blue);
            this.Controls.Add(this.tb_red);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tb_red)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tb_Blue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tb_Green)).EndInit();
            this.pl_ColorModel.ResumeLayout(false);
            this.pl_ColorModel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TrackBar tb_red;
        private System.Windows.Forms.TrackBar tb_Blue;
        private System.Windows.Forms.TrackBar tb_Green;
        private System.Windows.Forms.Button ConfirmPick;
        private System.Windows.Forms.Button Reset;
        private System.Windows.Forms.Panel pl_ColorModel;
        private System.Windows.Forms.RadioButton rb_CMY;
        private System.Windows.Forms.RadioButton rb_RGB;
        private System.Windows.Forms.Label lb_RedValue;
        private System.Windows.Forms.Label lb_GreenValue;
        private System.Windows.Forms.Label lb_BlueValue;
        private System.Windows.Forms.Label lb_BluePercent;
        private System.Windows.Forms.Label lb_GreenPercent;
        private System.Windows.Forms.Label lb_RedPercent;
        private System.Windows.Forms.Label lbl_BlueText;
        private System.Windows.Forms.Label lbl_GreenText;
        private System.Windows.Forms.Label lbl_RedText;
    }
}

