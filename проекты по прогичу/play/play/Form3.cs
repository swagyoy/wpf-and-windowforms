using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace play
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private DateTime lastClickTime = DateTime.Now;

        //защита от автокликера
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            TimeSpan timeSinceLastClick = DateTime.Now - lastClickTime;

            if (timeSinceLastClick.TotalMilliseconds < 300) // проверяем частоту кликов
            {
                MessageBox.Show("Обнаружена подозрительная активность. Дальнейшие действия заблокированы.");
                return; // прерываем выполнение метода
            }
            else { }

            lastClickTime = DateTime.Now; // обновляем время последнего клика
        }


    }
}
