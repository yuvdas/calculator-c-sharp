using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculator
{
    public partial class Form1 : Form
    {
        double num1, num2, num3;//first and second inputs saved, holds results of calculations
        String sign;//saves maths operators
        public Form1()
        {
            InitializeComponent();
        }

        private void zero_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 0;
        }//displays number clicked on

        private void one_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 1;
        }//displays number clicked on

        private void two_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 2;
        }//displays number clicked on

        private void three_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 3;
        }//displays number clicked on

        private void four_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 4;
        }//displays number clicked on

        private void five_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 5;
        }//displays number clicked on

        private void six_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 6;
        }//displays number clicked on

        private void seven_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 7;
        }//displays number clicked on

        private void eight_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 8;
        }//displays number clicked on

        private void nine_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + 9;
        }//displays number clicked on

        private void dot_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + ".";
        }//displays decimal point clicked on

        private void divide_Click(object sender, EventArgs e)
        {
            sign = "divide";
            num1 = double.Parse(textBox1.Text);
            textBox1.Text = "";
        }//saves operator to sign, saves first number, wipes textbox

        private void multiply_Click(object sender, EventArgs e)
        {
            sign = "multiply";
            num1 = double.Parse(textBox1.Text);
            textBox1.Text = "";
        }//saves operator to sign, saves first number, wipes textbox

        private void minus_Click(object sender, EventArgs e)
        {
            sign = "minus";
            num1 = double.Parse(textBox1.Text);
            textBox1.Text = "";
        }//saves operator to sign, saves first number, wipes textbox

        private void plus_Click(object sender, EventArgs e)
        {
            sign = "plus";
            num1 = double.Parse(textBox1.Text);
            textBox1.Text = "";
        }//saves operator to sign, saves first number, wipes textbox
        
        private void equals_Click(object sender, EventArgs e)
        {
            num2 = double.Parse(textBox1.Text);//saves second number to float
            if (sign == "plus")//if operator is addition
            {
                num3 = num1 + num2;
                textBox1.Text = num3.ToString();//displays result
            }
            else if (sign == "minus")//if operator is subtraction
            {
                num3 = num1 - num2;
                textBox1.Text = num3.ToString();//displays result
            }
            else if (sign == "multiply")//if operator is multiplication
            {
                num3 = num1 * num2;
                textBox1.Text = num3.ToString();//displays result
            }
            else if (sign == "divide")//if operator is division
            {
                num3 = num1 / num2;
                textBox1.Text = num3.ToString();//displays result
            }
        }//determines and displays result of calculations
    }
}
