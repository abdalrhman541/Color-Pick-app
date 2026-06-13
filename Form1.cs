using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _10_Color_Pick_app
{

    public partial class Form1 : Form
    {
        private int red, green, blue;
        public Form1()
        {
            InitializeComponent();
        }


        private Color GetCMYColor(int cyan , int magenta , int yellow)
        {
            cyan = 255 - cyan;
            magenta = 255 - magenta;
            yellow = 255 - yellow;
            return Color.FromArgb(cyan, magenta, yellow);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChangeColor();
        }

        private void button2_Click(object sender, EventArgs e)
        {
             ResetForm();
        }

        private void ResetForm()
        {
            this.BackColor = SystemColors.Control;
            tb_red.Value = 0;
            tb_Green.Value = 0;
            tb_Blue.Value = 0;
            rb_RGB.Checked = true;
            lb_BluePercent.Text = "0%";
            lb_RedPercent.Text = "0%";
            lb_GreenPercent.Text = "0%";
            lb_BlueValue.Text = "0";
            lb_RedValue.Text = "0";
            lb_GreenValue.Text = "0";
        }

        private void rb_RGB_CheckedChanged(object sender, EventArgs e)
        {
            tb_red.BackColor = Color.Red;
            tb_Green.BackColor = Color.Green;
            tb_Blue.BackColor = Color.Blue;
            lbl_BlueText.Text = "Blue";
            lbl_GreenText.Text = "Green";
            lbl_RedText.Text = "Red";

        }

        private void rb_CMY_CheckedChanged(object sender, EventArgs e)
        {
            tb_red.BackColor = Color.Cyan;
            tb_Green.BackColor = Color.Magenta;
            tb_Blue.BackColor = Color.Yellow;
            lbl_BlueText.Text = "Yellow";
            lbl_GreenText.Text = "Magenta";
            lbl_RedText.Text = "Cyan";
        }

        private void tb_red_Scroll(object sender, EventArgs e)
        {
            int value = tb_red.Value;
            lb_RedValue.Text = Convert.ToString(value);
            lb_RedPercent.Text = Convert.ToString((value * 100) / 255) + "%";
        }

        private void tb_Green_Scroll(object sender, EventArgs e)
        {
            int value = tb_Green.Value;
            lb_GreenValue.Text = Convert.ToString(value);
            lb_GreenPercent.Text = Convert.ToString((value * 100) / 255) + "%";
        }

        private void tb_Blue_Scroll(object sender, EventArgs e)
        {
            int value = tb_Blue.Value;
            lb_BlueValue.Text = Convert.ToString(value);
            lb_BluePercent.Text = Convert.ToString((value * 100) / 255) + "%";
        }

        private void ChangeColor()
        {
            red = Convert.ToInt32(tb_red.Value);
            green = Convert.ToInt32(tb_Green.Value);
            blue = Convert.ToInt32(tb_Blue.Value);

            if (rb_RGB.Checked)
            {
                this.BackColor = Color.FromArgb(red, green, blue);
            }
            else if (rb_CMY.Checked)
            {
                this.BackColor = GetCMYColor(red, green, blue);
            }
            else
            {
                this.BackColor = SystemColors.Control;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
