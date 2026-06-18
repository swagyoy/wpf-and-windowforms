using hlr.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hlr
{

    public partial class Form1 : Form
    {
        Form2 flvl = new Form2();
        Form3 slvl = new Form3();
        Form4 tlvl = new Form4();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("good luck!");
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            flvl.ShowDialog();

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            slvl.ShowDialog();
           
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            tlvl.ShowDialog();
            
        }
    }
}
