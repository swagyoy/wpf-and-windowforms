using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace hlr
{
    public partial class Form2 : Form
    {
        
        private int clickCounter = 0;
        private SoundPlayer mus;
        Form3 slvl = new Form3();

        public Form2()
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
                    MessageBox.Show("игры завершена. ходы закончены. ну или ты нашел все обьекты. поздравляю!");
                    this.Close();
                }
        }

        /*private void CheckForChangesAndClose()
        {
            bool allPictureBoxesChanged =
                pictureBox2.Image != Properties.Resources.find1 && pictureBox3.Image != Properties.Resources.find3 && pictureBox5.Image != Properties.Resources.find2 && pictureBox4.Image != Properties.Resources.find4 && pictureBox7.Image != Properties.Resources.find5 && pictureBox6.Image != Properties.Resources.find6;

            if (allPictureBoxesChanged == false)
            {
                MessageBox.Show("Изменения произошли во всех pictureBox. Программа будет закрыта.");
                Application.Exit(); // закрыть приложение
            }
        }*/

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            pictureBox2.Image = Properties.Resources.find1;
            Hod_game();
            mus.Play();
        }
        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            pictureBox3.Image = Properties.Resources.find3;
            Hod_game();
            mus.Play();
        }
        private void pictureBox10_Click(object sender, EventArgs e)
        {
            pictureBox5.Image = Properties.Resources.find2;
            Hod_game();
            mus.Play();
        }
        private void pictureBox12_Click(object sender, EventArgs e)
        {
            pictureBox4.Image = Properties.Resources.find4;
            Hod_game();
            mus.Play ();
        }
        private void pictureBox11_Click(object sender, EventArgs e)
        {
            pictureBox7.Image = Properties.Resources.find5;
            Hod_game();
            mus.Play();
        }
        private void pictureBox13_Click(object sender, EventArgs e)
        {
            pictureBox6.Image = Properties.Resources.find6;
            Hod_game();
            mus.Play();
        }
        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Hod_game();

        }


        private void label1_Click(object sender, EventArgs e)
        {
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            slvl.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
