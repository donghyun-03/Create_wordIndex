using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Create_wordIndex
{
    static class Program
    {
        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            string[] fruits = { "apple", "banana", "cherry", "grape", "kiwi", "lemon", "mango", "orange", "peach", "pear" };
            using (StreamWriter sw = new StreamWriter("test_sorted_10000.txt"))
            {
                for (int i = 0; i < 2500; i++)  // 1000 * 10 = 10,000
                {
                    foreach (var fruit in fruits)
                        sw.WriteLine(fruit);
                }
            }

            //string[] fruits = { "apple", "banana", "orange", "mango", "lemon", "grape", "kiwi", "cherry", "peach", "pear" };
            //string[] animals = { "fox", "dog", "cat", "bird", "rabbit", "tiger", "lion", "sheep", "horse", "bear" };

            //using (StreamWriter sw = new StreamWriter("test_random_10000.txt"))
            //{
            //    Random rnd = new Random();
            //    for (int i = 0; i < 25000; i++)
            //    {
            //        string line = $"The {animals[rnd.Next(animals.Length)]} eats {fruits[rnd.Next(fruits.Length)]} and {fruits[rnd.Next(fruits.Length)]} in the field.";
            //        sw.WriteLine(line);
            //    }
            //}

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
