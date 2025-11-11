using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GithubPractice
{
    public partial class Form1 : Form
    {
        double F, C;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCelsius_Click(object sender, EventArgs e)
        {
            C = double.Parse(textBox1.Text);
            F = C * 1.8 + 32;
            textBox2.Text = F.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }

        private void btnFarenheit_Click(object sender, EventArgs e)
        {
            F = double.Parse(textBox1.Text);
            C = (F - 32) / 1.8;
            textBox2.Text = C.ToString();





        }
    }
}
