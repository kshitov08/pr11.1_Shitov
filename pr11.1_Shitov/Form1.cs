using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr11._1_Shitov
{
    public partial class Student_work : Form
    {
        public Student_work()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Student stud = new Student();
                stud.name = textBox1.Text;
                stud.rost = (double)numericUpDown1.Value;
                stud.ves = (double)numericUpDown2.Value;
                stud.edd = (double)numericUpDown3.Value;
                string result = string.Format("Студент: {0} \nрост: {1} \nвес: {2}", stud.name, stud.rost, stud.ves);
                stud.SetEat(stud.edd);
                result += string.Format("\nвес после еды {0:F2} \nрост: {1:F2}", stud.GetVes(), stud.rost);
                MessageBox.Show(result);
            }
            catch 
            {
                Console.WriteLine("Неверный формат данных");
            }
        }
    }
}
