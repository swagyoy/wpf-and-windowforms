using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace play
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            button1.Enabled = false;
            LoadRandomImage();
        }

        private DateTime lastClickTime = DateTime.Now; 
        private Random random = new Random();

        //защита от автокликера
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            TimeSpan timeSinceLastClick = DateTime.Now - lastClickTime;

            if (timeSinceLastClick.TotalMilliseconds < 300) // проверяем частоту кликов
            {
                MessageBox.Show("Автокликер не поможет.");
                return; // прерываем выполнение метода
            }
            else { }

            lastClickTime = DateTime.Now; // обновляем время последнего клика
        }


        //функции для генерации предметов на каждом уровне
        private Image[] images = { Properties.Resources._1obj, Properties.Resources._2obj, Properties.Resources._3obj,
                                   Properties.Resources._4obj, Properties.Resources._5obj, Properties.Resources._6obj};
        private void LoadRandomImage()
        {
            int index = random.Next(images.Length); // генерируем случайное число для выбора изображения
            pictureBox2.Image = images[index]; // устанавливаем выбранное изображение в picturebox
        }


        //первый этап уровня 
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image == images[5])
            {
                pictureBox3.Image = Properties.Resources.complete;
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image == images[4])
            {
                pictureBox4.Image = Properties.Resources.complete;
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image == images[0])
            {
                pictureBox5.Image = Properties.Resources.complete;
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image == images[2])
            {
                pictureBox6.Image = Properties.Resources.complete;
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }


        private void pictureBox7_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image == images[3])
            {
                pictureBox7.Image = Properties.Resources.complete;
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image == images[1])
            {
                pictureBox8.Image = Properties.Resources.complete;
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }


        //второй этап
        private Image[] img = { Properties.Resources.obj2_1, Properties.Resources.obj2_2, Properties.Resources.obj2_3,
                                Properties.Resources.obj2_4, Properties.Resources.obj2_5, Properties.Resources.obj2_6};
        private void LoadRandomPred()
        {
            int ind = random.Next(img.Length); // генерируем случайное число для выбора изображения
            pictureBox9.Image = img[ind]; // устанавливаем выбранное изображение в picturebox
            pictureBox9.BringToFront(); // вывод картинки на передний план
            button1.Enabled = false;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            LoadRandomPred();
            this.BackgroundImage = Properties.Resources.et2;
            if(button1.Text == "Закрыть")
            {
                this.Close();
            }

            pictureBox3.Image = null;
            pictureBox4.Image = null;
            pictureBox5.Image = null;
            pictureBox6.Image = null;
            pictureBox7.Image = null;
            pictureBox8.Image = null;
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (pictureBox9.Image == img[4])
            {
                pictureBox10.Image = Properties.Resources.complete;
                button1.Text = "Закрыть";
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }

       private void pictureBox11_Click(object sender, EventArgs e)
        {
            if (pictureBox9.Image == img[0])
            {
                pictureBox11.Image = Properties.Resources.frf;
                button1.Text = "Закрыть";
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            if (pictureBox9.Image == img[1])
            {
                pictureBox12.Image = Properties.Resources.complete;
                button1.Text = "Закрыть";
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            if (pictureBox9.Image == img[2])
            {
                pictureBox13.Image = Properties.Resources.complete;
                button1.Text = "Закрыть";
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            if (pictureBox9.Image == img[3])
            {
                pictureBox14.Image = Properties.Resources.complete;
                button1.Text = "Закрыть";
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            if (pictureBox9.Image == img[5])
            {
                pictureBox15.Image = Properties.Resources.complete;
                button1.Text = "Закрыть";
                button1.Enabled = true;
                MessageBox.Show("Вы нашли предмет. Поздравляю.");
            }
        }



        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
