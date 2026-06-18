using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hlr
{
    public partial class Form3 : Form
    {
        private int clickCounter = 0;
        private SoundPlayer mus;
        Form4 tlvl = new Form4();
        public Form3()
        {
            InitializeComponent();
            mus = new SoundPlayer("C:\\Users\\Nout\\Downloads\\Flint_and_steel_click.wav");
        }


        private void Hod_game() //функция для счетчитка ходов на всех элементах
        {
            clickCounter++; // Увеличиваем счетчик кликов
            int clicksLeft = 8 - clickCounter; // Вычисляем оставшееся количество кликов
            label1.Text = $"кол-во ходов: {clicksLeft}";

            if (clickCounter >= 8)
            {
                pictureBox1.Enabled = false;
                MessageBox.Show("ходы закончились. игра завершена. ну или ты нашел все обьекты. поздравляю!");
                this.Close();

            }

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            pictureBox2.Image = Properties.Resources.secfind1;
            Hod_game();
            mus.Play();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            pictureBox3.Image = Properties.Resources.secfind2;
            Hod_game();
            mus.Play();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            pictureBox5.Image = Properties.Resources.secfind3;
            Hod_game();
            mus.Play();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            pictureBox4.Image = Properties.Resources.secfind4;
            Hod_game();
            mus.Play();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            pictureBox7.Image = Properties.Resources.secfind5;
            Hod_game();
            mus.Play();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            pictureBox6.Image = Properties.Resources.secfind6;
            Hod_game();
            mus.Play();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            Hod_game();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            tlvl.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
