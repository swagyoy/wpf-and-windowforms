using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace evve
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Random rdm = new Random();
        int move, bal, los, win;
        int a, b, c, d, w, f, g, h, i, j, k, l, m, n, o;

        void gam_res()
        {

            if (System.Convert.ToInt32(a & b & d & f) == c)
            {
                win++;
                lbl_win.Text = "Выигрыш: " + win;
                bal = Convert.ToInt32(textBox2.Text) * 2 + Convert.ToInt32(textBox1.Text);
                textBox1.Text = bal.ToString();
                lbl_bal.Text = "Баланс: " + bal + "$";
                btn_play.Text = "Продолжить игру";
                lbl_cs.Text = "Вы выиграли.";
                btn_bet.Enabled = true;
            }
            else
            {
                lbl_cs.Text = "Не повезло.";
                los++;
                lbl_loss.Text = "Проигрыш: " + los;
                bal = Convert.ToInt32(textBox1.Text) - Convert.ToInt32(textBox2.Text);
                textBox1.Text = bal.ToString();
                lbl_bal.Text = "Баланс: " + bal + "$";
                textBox2.Enabled = true;

                pictureBox1.Image = Properties.Resources.trnerv;
                pictureBox2.Image = Properties.Resources.trnerv;
                pictureBox3.Image = Properties.Resources.trnerv;
                pictureBox4.Image = Properties.Resources.trnerv;
                pictureBox5.Image = Properties.Resources.trnerv;
                pictureBox6.Image = Properties.Resources.trnerv;
                pictureBox7.Image = Properties.Resources.trnerv;
                pictureBox8.Image = Properties.Resources.trnerv;
                pictureBox9.Image = Properties.Resources.trnerv;
                pictureBox10.Image = Properties.Resources.trnerv;
                pictureBox11.Image = Properties.Resources.trnerv;
                pictureBox12.Image = Properties.Resources.trnerv;
                pictureBox13.Image = Properties.Resources.trnerv;
                pictureBox14.Image = Properties.Resources.trnerv;
                pictureBox15.Image = Properties.Resources.trnerv;
            }
            if(Convert.ToInt32(textBox1.Text) <= 0 && Convert.ToInt32(textBox1.Text) == 0)
            {
                lbl_bal.Text = "Баланс: $";
                btn_bet.Enabled = false;
                btn_play.Text = "Новая игра";
                lbl_cs.Text = "Вы проиграли.";
                textBox1.Enabled = true;
                textBox2.Enabled = true;
                btn_play.Enabled = true;
                lbl_win.Text = "Выигрыш: 0";
                lbl_loss.Text = "Проигрыш: 0";
                btn_bet.Enabled = false;
                textBox1.Text = "";
                textBox2.Text = "";
            }
        }

        private void btn_play_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Вы не ввели баланс и ставку.");
            }
            if (Convert.ToInt32(textBox2.Text) > Convert.ToInt32(textBox1.Text))
            {
                MessageBox.Show("Cтавка не может быть больше баланса.");
            }
            else
            {
                timer1.Enabled = true;
                textBox1.Enabled = false;
                textBox2.Enabled = false;
            }
        }

        private void btn_bet_Click(object sender, EventArgs e)
        {
            textBox2.Enabled = true;
            textBox2.Text = "";
            btn_play.Text = "Играть";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            move++;
            if (move < 25)
            {
                a = rdm.Next(5);
                b = rdm.Next(5);
                c = rdm.Next(5);
                d = rdm.Next(5);
                f = rdm.Next(5);
                w = rdm.Next(5);
                g = rdm.Next(5);
                h = rdm.Next(5);
                i = rdm.Next(5);
                j = rdm.Next(5);
                k = rdm.Next(5);
                l = rdm .Next(5);
                m = rdm.Next(5);
                n = rdm.Next(5);
                o = rdm.Next(5);
                switch (a)
                {
                    case 1:
                        pictureBox1.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox1.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox1.Image = Properties.Resources.reibl;
                        break;
                }
                switch (b)
                {
                    case 1:
                        pictureBox2.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox2.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox2.Image = Properties.Resources.reibl;
                        break;
                }
                switch (c)
                {
                    case 1:
                        pictureBox3.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox3.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox3.Image = Properties.Resources.reibl;
                        break;
                }
                switch (d)
                {
                    case 1:
                        pictureBox4.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox4.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox4.Image = Properties.Resources.reibl;
                        break;
                }
                switch (f)
                {
                    case 1:
                        pictureBox5.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox5.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox5.Image = Properties.Resources.reibl;
                        break;
                }
                switch (w)
                {
                    case 1:
                        pictureBox6.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox6.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox6.Image = Properties.Resources.reibl;
                        break;
                }
                switch (g)
                {
                    case 1:
                        pictureBox7.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox7.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox7.Image = Properties.Resources.reibl;
                        break;
                }
                switch (h)
                {
                    case 1:
                        pictureBox8.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox8.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox8.Image = Properties.Resources.reibl;
                        break;
                }
                switch (i)
                {
                    case 1:
                        pictureBox9.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox9.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox9.Image = Properties.Resources.reibl;
                        break;
                }
                switch (j)
                {
                    case 1:
                        pictureBox10.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox10.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox10.Image = Properties.Resources.reibl;
                        break;
                }
                switch (k)
                {
                    case 1:
                        pictureBox11.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox11.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox11.Image = Properties.Resources.reibl;
                        break;
                }
                switch (l)
                {
                    case 1:
                        pictureBox12.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox12.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox12.Image = Properties.Resources.reibl;
                        break;
                }
                switch (m)
                {
                    case 1:
                        pictureBox13.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox13.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox13.Image = Properties.Resources.reibl;
                        break;
                }
                switch (n)
                {
                    case 1:
                        pictureBox14.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox14.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox14.Image = Properties.Resources.reibl;
                        break;
                }
                switch (o)
                {
                    case 1:
                        pictureBox15.Image = Properties.Resources.asred;
                        break;
                    case 2:
                        pictureBox15.Image = Properties.Resources.sipeo;
                        break;
                    case 3:
                        pictureBox15.Image = Properties.Resources.reibl;
                        break;
                }

            }
            else
            {
                timer1.Enabled = false;
                move = 0;
                gam_res();
            }
        }
    }
}
