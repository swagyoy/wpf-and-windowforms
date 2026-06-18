using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FHFHF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Random rnd = new Random();
        int move, bal, loss, wins;
        int a, b, c;

       

        private void label2_Click(object sender, EventArgs e)
        {

        }

        void gm_rs()
        {
            if (System.Convert.ToInt32(a & b) != c)
            {
                wins++;
                lbl_win.Text = "Выигрыш " + wins;
                textBox2.Text = bal.ToString();
                bal = Convert.ToInt32(textBox1.Text) * 2 + Convert.ToInt32(textBox2.Text);
                lbl_balance.Text = "Баланс: " + Convert.ToInt32(textBox1.Text) + "$";
                butplay.Text = "Продолжить игру";
                lbl_cs.Text = "Вы победели. Поздравляю.";
            }
            else
            {
                loss++;
                lbl_loss.Text = "Проигрыш: " + loss;
                textBox2.Text = bal.ToString();
                bal = Convert.ToInt32(textBox2.Text) - Convert.ToInt32(textBox1.Text);
                lbl_balance.Text = "Баланс: " + bal + "¥";
                butplay.Text = "Продолжить игру";
                pictureBox1.Image = Properties.Resources.trnerv;
                pictureBox2.Image = Properties.Resources.trnerv;
                pictureBox3.Image = Properties.Resources.trnerv;
                pictureBox11.Image = Properties.Resources.trnerv;
                pictureBox10.Image = Properties.Resources.trnerv;
            }

            if (Convert.ToInt32(textBox2.Text) <= 0)
            {
                butplay.Text = "новая игра";
                lbl_balance.Text = "баланс: $";
                lbl_win.Text = "wins: 0";
                lbl_loss.Text = "loss: 0";
                butbet.Enabled = false;
                textBox1.Text = "";
                textBox2.Text = "";
            }
        }

        private void lbl_balance_Click(object sender, EventArgs e)
        {

        }

        private void butplay_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("введите ставку и баланс.");
            }
            /*if (Convert.ToInt32(textBox1.Text) > Convert.ToInt32(textBox2.Text))
            {
                MessageBox.Show("ставка не может быть больше или равна баланса!.");
            }*/
            else
            {
                timer1.Enabled = true;
                textBox1.Enabled = false;
                textBox2.Enabled = false;
            }
        } 
         private void butbet_Click(object sender, EventArgs e)
        {
            textBox1.Enabled = true;
            textBox1.Text = "";
            butplay.Enabled = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            move++;
            if (move > 12)
            {
                a = rnd.Next(5);
                b = rnd.Next(5);
                c = rnd.Next(5);

                switch (a)
                {
                    case 1:
                        pictureBox1.Image = Properties.Resources._1p;
                        break;
                    case 2:
                        pictureBox1.Image = Properties.Resources._2p;
                        break;
                    case 3:
                        pictureBox1.Image = Properties.Resources._3p;
                        break;
                }
                switch (b)
                {
                    case 1:
                        pictureBox2.Image = Properties.Resources._1p;
                        break;
                    case 2:
                        pictureBox2.Image = Properties.Resources._2p;
                        break;
                    case 3:
                        pictureBox2.Image = Properties.Resources._3p;
                        break;
                }
                switch (c)
                {
                    case 1:
                        pictureBox3.Image = Properties.Resources._1p;
                        break;
                    case 2:
                        pictureBox3.Image = Properties.Resources._2p;
                        break;
                    case 3:
                        pictureBox3.Image = Properties.Resources._3p;
                        break;
                }
                
            }
            else
            {
                timer1.Enabled = false;
                move = 0;
                gm_rs();
            }
        }
    }
}
