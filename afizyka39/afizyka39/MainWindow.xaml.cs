
using System;
using System.Windows;
using System.Windows.Controls;

namespace _27tabliceWielowymiarowe
{
    public partial class MainWindow : Window
    {
        int[,] t;
        int rozmiar = 0, zakres = 100;
        Random los = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        void dodawanie(int[,] t, TextBox tb)
        {
            tb.Clear();

            for (int i = 0; i < t.GetLength(0); i++)
            {
                tb.AppendText((i + 1).ToString() + ") " +
                    t[i, 0].ToString() + "+" +
                    t[i, 1].ToString() + "=" +
                    (t[i, 0] + t[i, 1]).ToString() +
                    Environment.NewLine);
            }
        }

        void odejmowanie(int[,] t, TextBox tb)
        {
            tb.Clear();

            for (int i = 0; i < t.GetLength(0); i++)
            {
                tb.AppendText((i + 1).ToString() + ") " +
                    t[i, 0].ToString() + "-" +
                    t[i, 1].ToString() + "=" +
                    (t[i, 0] - t[i, 1]).ToString() +
                    Environment.NewLine);
            }
        }

        void mnozenie(int[,] t, TextBox tb)
        {
            tb.Clear();

            for (int i = 0; i < t.GetLength(0); i++)
            {
                tb.AppendText((i + 1).ToString() + ") " +
                    t[i, 0].ToString() + "*" +
                    t[i, 1].ToString() + "=" +
                    (t[i, 0] * t[i, 1]).ToString() +
                    Environment.NewLine);
            }
        }

        void dzielenie(int[,] t, TextBox tb)
        {
            tb.Clear();

            for (int i = 0; i < t.GetLength(0); i++)
            {
                if (t[i, 1] != 0)
                {
                    tb.AppendText((i + 1).ToString() + ") " +
                        t[i, 0].ToString() + "/" +
                        t[i, 1].ToString() + "=" +
                        ((float)t[i, 0] / (float)t[i, 1]).ToString() +
                        Environment.NewLine);
                }
                else
                {
                    tb.AppendText("dzielnie przez zero" +
                        Environment.NewLine);
                }
            }
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            Button bt = sender as Button;

            if (t == null)
                return;

            switch (bt.Tag.ToString())
            {
                case "+":
                    dodawanie(t, textBox3);
                    break;

                case "-":
                    odejmowanie(t, textBox3);
                    break;

                case "*":
                    mnozenie(t, textBox3);
                    break;

                case "/":
                    dzielenie(t, textBox3);
                    break;
            }
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            rozmiar = Convert.ToInt16(textBox1.Text);
            zakres = Convert.ToInt16(textBox2.Text);

            textBox3.Clear();

            t = new int[rozmiar, 2];

            for (int i = 0; i < rozmiar; i++)
            {
                t[i, 0] = los.Next(zakres);
                t[i, 1] = los.Next(zakres);

                textBox3.AppendText((i + 1).ToString() + ") " +
                    t[i, 0].ToString() + ";" +
                    t[i, 1].ToString() +
                    Environment.NewLine);
            }
        }
    }
}
