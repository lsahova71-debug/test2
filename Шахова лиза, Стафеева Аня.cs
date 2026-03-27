using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _12._11._25
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void add_Click(object sender, EventArgs e)
        {
            checkedListBox1.Items.Add(textBox1.Text +" "+ textBox3.Text +" "+ textBox2.Text + " " + dateTimePicker1.Text + " ");//добавили значение в clb
            textBox1.Clear();//очищает Text.Box1
            textBox2.Clear();//очищает Text.Box2
            textBox3.Clear()//очищает Text.Box3
        }
    }
}
