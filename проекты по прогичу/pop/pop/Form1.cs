using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Management;

namespace pop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            pictureBox1.Image = Image.FromFile("C:\\Users\\Nout\\OneDrive\\Рабочий стол\\pop\\pop\\pl.jpg");
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private static List<string> GetHardwareInfo(string WIN32_Class, string ClassItemField)
        {
            List<string> result = new List<string>();

            ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM " + WIN32_Class);

            try
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    result.Add(obj[ClassItemField].ToString().Trim());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }

        public void OutputResult(string info, List<string> result)
        {
            if (info.Length > 0)
                label1.Text += info;

            if (result.Count > 0)
            {
                for (int i = 0; i < result.Count; ++i)
                {
                    label1.Text += result[i].ToString() + "\n";
                }

            }

        }

        public void OutputResult1(string info, List<string> result)
        {
            string CPU = "";
            string proc = "Intel";
            if (result.Count > 0)
            {
                for (int i = 0; i < result.Count; ++i)
                    CPU += result[i];

            }

            if (CPU.Contains(proc))
            {
                pictureBox2.Image = Image.FromFile("C:\\Users\\Nout\\OneDrive\\Рабочий стол\\pop\\pop\\intp.png");
            }

            else
            {
                pictureBox2.Image = Image.FromFile("C:\\Users\\Nout\\OneDrive\\Рабочий стол\\pop\\pop\\amdp.png");
            }

        }



        public void OutputResult2(string info, List<string> result)
        {
            string GPU = "";
            string proc = "NVIDIA";
            if (result.Count > 0)
            {
                for (int i = 0; i < result.Count; ++i)
                    GPU += result[i];

            }

            if (GPU.Contains(proc))
            {
                pictureBox3.Image = Image.FromFile("C:\\Users\\Nout\\OneDrive\\Рабочий стол\\pop\\pop\\nvidia.png");
            }

            else
            {
                pictureBox3.Image = Image.FromFile("C:\\Users\\Nout\\OneDrive\\Рабочий стол\\pop\\pop\\amdrad.png");
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            OutputResult("процессор: ", GetHardwareInfo("Win32_Processor ", "Name"));
            OutputResult1("процессор: ", GetHardwareInfo("Win32_Processor ", "Name"));
            OutputResult("описание: ", GetHardwareInfo("Win32_Processor ", "Description"));
            OutputResult2("видеокарта: ", GetHardwareInfo("Win32_VideoController ", "Name"));
            OutputResult("видеопроцессор: ", GetHardwareInfo("Win32_VideoController ", "VideoProcessor"));
            OutputResult("объем памяти (в байтах): ", GetHardwareInfo("Win32_VideoController ", "AdapterRAM"));
            OutputResult("объем (в байтах): ", GetHardwareInfo("Win32_DiskDrive ", "Size"));
        }
    }
}
