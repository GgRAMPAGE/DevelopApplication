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
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        public void MachineStart()
        {
            StatusLabel.Text = "Start";
        }

        public void MachineStop()
        {
            StatusLabel.Text = "Stop";
        }


        private void RunBtn_Click(object sender, EventArgs e)
        {
            MachineStart();

        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            MachineStop();
        }

        private void ModuleOneBtn_Click(object sender, EventArgs e)
        {
            Module1 form2 = new Module1();
            form2.Show();
            

        }
    }
}
