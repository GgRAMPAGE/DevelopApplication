using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DevelopApplication
{
    public partial class Module1 : Form
    {
        public Module1()
        {
            InitializeComponent();
        }

        public int Addition(int number,int number2)
        {
            return number + number2;
            
        }


        public int Multi(int number, int number2)
        {
            return number * number2;

        }




        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void button1_Click(object sender, EventArgs e)
        {

            int num1, num2;

            num1= int.Parse(cal1.Text);
            num2 = int.Parse(cal2.Text);
            int result = Addition(num1,num2);
            Ans.Text = result.ToString();




        }

        private void cal2_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void Ans_TextChanged(object sender, EventArgs e)
        {


        }

        private void Multiply_Click(object sender, EventArgs e)
        {
            int num1, num2;

            num1 = int.Parse(cal1.Text);
            num2 = int.Parse(cal2.Text);
            int result = Multi(num1, num2);
            Ans.Text = result.ToString();

        }
    }
}
