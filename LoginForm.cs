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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String username = UserName.Text;
            String password = PassWord.Text;

            if(username == "AKAY" && password == "1234")
            {
                MessageBox.Show("Logged in Success");

                MainMenu form2 = new MainMenu();
                form2.Show();
                
                this.Hide();

            }

            else
            {
                MessageBox.Show("Logged in Fail");
            }
            
        }

        private void lblHelloWorld_Click(object sender, EventArgs e)
        {

        }
    }
}
