using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace рулетка
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        }

        Random rnd = new Random();
        int move, wins, balance, loss;
        int a, b, c, d, q, f, g, h, i, j, k, l, m, n, o;

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {
        }

        void Game_Result()
        {
            

            if (System.Convert.ToInt32(a & b & j & k) == c)
            {
                wins ++;
                lbl_win.Text = "wins: " + wins;
                balance = Convert.ToInt32(textBox1.Text) * 2 + Convert.ToInt32(textBox2.Text);
                textBox2.Text = balance.ToString();
                lbl_balance.Text = "баланс: " + balance + "¥";
                btn_play.Text = "продолжить игру";

                lbl_dialog.Text = "- ого, ты выиграл!";
                pictureBox16.Image = Properties.Resources.kafka;
            }
            else
            {
                loss++;
                lbl_lose.Text = "loss: " + loss;
                balance = Convert.ToInt32(textBox2.Text) - Convert.ToInt32(textBox1.Text);
                textBox2.Text = balance.ToString();
                lbl_balance.Text = "баланс: " + balance + "¥";
                btn_play.Text = "продолжить игру";
                pictureBox1.Image = Properties.Resources.stelaron;
                pictureBox2.Image = Properties.Resources.stelaron;
                pictureBox3.Image = Properties.Resources.stelaron;
                pictureBox11.Image = Properties.Resources.stelaron;
                pictureBox10.Image = Properties.Resources.stelaron;

                lbl_dialog.Text = "- увы, ты проиграл.";
                pictureBox16.Image = Properties.Resources.blade;
            }

            if (Convert.ToInt32(textBox2.Text) <= 0)
            {
                lbl_dialog.Text = "- теперь ты \nокончательно \nпроиграл. сочувствую.";
                textBox1.Enabled = true;
                textBox2.Enabled = true;
                btn_play.Text = "новая игра";
                btn_play.Enabled = true;
                lbl_balance.Text = "баланс: ¥";
                lbl_win.Text = "wins: 0";
                lbl_lose.Text = "loss: 0";
                btn_bid.Enabled = false;
                textBox1.Text = "";
                textBox2.Text = "";

                pictureBox16.Image = Properties.Resources.danh;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_play_Click(object sender, EventArgs e)
        { 
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("введите ставку и баланс.");
            }
            if(Convert.ToInt32(textBox1.Text) > Convert.ToInt32(textBox2.Text))
            {
                MessageBox.Show("ставка не может быть больше или равна баланса!.");
            }
            else
            {  
                timer1.Enabled = true;
                textBox1.Enabled = false;
                textBox2.Enabled = false;
            }


            /*
            if (stv > bl)
            {
                MessageBox.Show("ставка не может быть больше вашего баланса! пожалуйста, введите корректные данные.");
            }
            else
            {
                timer1.Enabled = false;
            }*/
        }

        private void btn_bid_Click(object sender, EventArgs e)
        {
            textBox1.Enabled = true;
            textBox1.Text = "";
            textBox1.Focus();
            btn_play.Enabled = true;

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox16.Image = Properties.Resources.gerta;
            lbl_dialog.Text = "- интересно...";

            move++;
            if (move < 12)
            {
                a = rnd.Next(5);
                b = rnd.Next(5);
                c = rnd.Next(5);
                d = rnd.Next(5);
                f = rnd.Next(5);
                q = rnd.Next(5);
                g = rnd.Next(5);
                h = rnd.Next(5);
                i = rnd.Next(5);
                j = rnd.Next(5);
                k = rnd.Next(5);
                l = rnd.Next(5);
                m = rnd.Next(5);
                n = rnd.Next(5);
                o = rnd.Next(5);
                switch (a)
                {
                    case 1:
                        pictureBox1.Image = Properties.Resources.branch_immortal_glory;
                        break;
                    case 2:
                        pictureBox1.Image = Properties.Resources.aches2;
                        break;
                    case 3:
                        pictureBox1.Image = Properties.Resources.rostki_bessmertiya;
                        break;
                }
                switch (b)
                {
                    case 1:
                        pictureBox2.Image = Properties.Resources.branch_immortal_glory;
                        break;
                    case 2:
                        pictureBox2.Image = Properties.Resources.aches2;
                        break;
                    case 3:
                        pictureBox2.Image = Properties.Resources.rostki_bessmertiya;
                        break;
                }
                switch (c)
                {
                    case 1:
                        pictureBox3.Image = Properties.Resources.branch_immortal_glory;
                        break;
                    case 2:
                        pictureBox3.Image = Properties.Resources.aches2;
                        break;
                    case 3:
                        pictureBox3.Image = Properties.Resources.rostki_bessmertiya;
                        break;
                }
                switch (d)
                {
                    case 1:
                        pictureBox4.Image = Properties.Resources.branchpr;
                        break;
                    case 2:
                        pictureBox4.Image = Properties.Resources.achespr;
                        break;
                    case 3:
                        pictureBox4.Image = Properties.Resources.rostkipr;
                        break;
                }
                switch (f)
                {
                    case 1:
                        pictureBox5.Image = Properties.Resources.branchpr;
                        break;
                    case 2:
                        pictureBox5.Image = Properties.Resources.achespr;
                        break;
                    case 3:
                        pictureBox5.Image = Properties.Resources.rostkipr;
                        break;
                }
                switch (q)
                {
                    case 1:
                        pictureBox6.Image = Properties.Resources.branchpr;
                        break;
                    case 2:
                        pictureBox6.Image = Properties.Resources.achespr;
                        break;
                    case 3:
                        pictureBox6.Image = Properties.Resources.rostkipr;
                        break;
                }
                switch (g)
                {
                    case 1:
                        pictureBox7.Image = Properties.Resources.branchpr;
                        break;
                    case 2:
                        pictureBox7.Image = Properties.Resources.achespr;
                        break;
                    case 3:
                        pictureBox7.Image = Properties.Resources.rostkipr;
                        break;
                }
                switch (h)
                {
                    case 1:
                        pictureBox8.Image = Properties.Resources.branchpr;
                        break;
                    case 2:
                        pictureBox8.Image = Properties.Resources.achespr;
                        break;
                    case 3:
                        pictureBox8.Image = Properties.Resources.rostkipr;
                        break;
                }
                switch (i)
                {
                    case 1:
                        pictureBox9.Image = Properties.Resources.branchpr;
                        break;
                    case 2:
                        pictureBox9.Image = Properties.Resources.achespr;
                        break;
                    case 3:
                        pictureBox9.Image = Properties.Resources.rostkipr;
                        break;
                }
                switch (j)
                {
                    case 1:
                        pictureBox10.Image = Properties.Resources.branch_immortal_glory;
                        break;
                    case 2:
                        pictureBox10.Image = Properties.Resources.aches2;
                        break;
                    case 3:
                        pictureBox10.Image = Properties.Resources.rostki_bessmertiya;
                        break;
                }
                switch (k)
                {
                    case 1:
                        pictureBox11.Image = Properties.Resources.branch_immortal_glory;
                        break;
                    case 2:
                        pictureBox11.Image = Properties.Resources.aches2;
                        break;
                    case 3:
                        pictureBox11.Image = Properties.Resources.rostki_bessmertiya;
                        break;
                }
                switch (l)
                {
                    case 1:
                        pictureBox12.Image = Properties.Resources.branchpr;
                        break;
                    case 2:
                        pictureBox12.Image = Properties.Resources.achespr;
                        break;
                    case 3:
                        pictureBox12.Image = Properties.Resources.rostkipr;
                        break;
                }
                switch (m)
                {
                    case 1:
                        pictureBox13.Image = Properties.Resources.branchpr;
                        break;
                    case 2:
                        pictureBox13.Image = Properties.Resources.achespr;
                        break;
                    case 3:
                        pictureBox13.Image = Properties.Resources.rostkipr;
                        break;
                }
                switch (n)
                {
                    case 1:
                        pictureBox14.Image = Properties.Resources.branchpr;
                        break;
                    case 2:
                        pictureBox14.Image = Properties.Resources.achespr;
                        break;
                    case 3:
                        pictureBox14.Image = Properties.Resources.rostkipr;
                        break;
                }
                switch (o)
                {
                    case 1:
                        pictureBox15.Image = Properties.Resources.branchpr;
                        break;
                    case 2:
                        pictureBox15.Image = Properties.Resources.achespr;
                        break;
                    case 3:
                        pictureBox15.Image = Properties.Resources.rostkipr;
                        break;
                }
            }
            else
            {
                timer1.Enabled = false;
                move = 0;
                Game_Result();
            }

        }
    }
}