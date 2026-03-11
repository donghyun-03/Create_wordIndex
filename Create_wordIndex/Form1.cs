using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Create_wordIndex
{
    public partial class Form1: Form
    {
        Btnode root;
        WordProcessor wp;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            wp = new WordProcessor();
            Stopwatch sw = new Stopwatch(); 
            sw.Start();

            root = wp.OpenFile("./test_sorted_10000.txt",richTextBox1);

            sw.Stop();

            MessageBox.Show("트리생성시간:" + sw.ElapsedMilliseconds + "ms");

            sw.Restart();
            for (int i = 0; i < 10000000; i++)
            {
                root.FindWord(root, "apple");
            }
            sw.Stop();

            MessageBox.Show("트리탐색시간:" + sw.ElapsedMilliseconds + "ms");

            Form2 newform = new Form2();
            newform.Show();

            //wp.PrintWordIndex(root,newform.textBox1);


        }

        private void button2_Click(object sender, EventArgs e)
        {
            string searchword = textBox2.Text;
            int searchline = 0;
            if (int.TryParse(textBox3.Text, out searchline))
                searchline = Convert.ToInt32(textBox3.Text);
            wp.SearchWords(richTextBox1, searchword, searchline);
        }
    }
}
