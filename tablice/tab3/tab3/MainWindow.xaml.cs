
using System;
using System.Windows;
using System.Windows.Controls;

namespace _26tabliceStatyczne
{
    public partial class MainWindow : Window
    {
        const int ROZMIAR = 10;

        Random los = new Random();

        int z = 0;

        int[] t1 = new int[ROZMIAR];

        int[] t2 = new int[ROZMIAR];

        int[] losoweElementyTablicy(int rozmiar, int zakres)
        {
            int[] tab = new int[rozmiar];

            for (int i = 0; i < rozmiar; i++)
            {
                tab[i] = los.Next(zakres) + 1;
            }

            return tab;
        }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(textBox3.Text, out z) || z < 1)
            {
                MessageBox.Show("Podaj poprawny zakres losowania.");
                return;
            }

            t1 = losoweElementyTablicy(ROZMIAR, z);

            t2 = losoweElementyTablicy(ROZMIAR, z);

            textBox1.Clear();

            textBox2.Clear();

            textBox4.Clear();

            for (int i = 0; i < ROZMIAR; i++)
            {
                textBox1.AppendText(
                    i.ToString() + ": " +
                    t1[i].ToString() +
                    Environment.NewLine);

                textBox2.AppendText(
                    i.ToString() + ": " +
                    t2[i].ToString() +
                    Environment.NewLine);
            }
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(textBox5.Text, out int id))
            {
                MessageBox.Show("Podaj poprawny indeks.");
                return;
            }

            if (id < 0 || id >= ROZMIAR)
            {
                MessageBox.Show("Indeks musi być z przedziału 0-9.");
                return;
            }

            textBox4.Clear();

            int wynik = 0;

            Button bt = sender as Button;

            switch (bt.Tag.ToString())
            {
                case "+":
                    wynik = t1[id] + t2[id];
                    break;

                case "-":
                    wynik = t1[id] - t2[id];
                    break;
            }

            textBox4.AppendText(
                t1[id].ToString() +
                bt.Tag.ToString() +
                t2[id].ToString() +
                "=" +
                wynik.ToString());
        }

        private void button4_Click(object sender, RoutedEventArgs e)
        {
            textBox4.Clear();

            for (int id = 0; id < ROZMIAR; id++)
            {
                int wynik = t1[id] + t2[id];

                textBox4.AppendText(
                    t1[id].ToString() +
                    "+" +
                    t2[id].ToString() +
                    "=" +
                    wynik.ToString() +
                    Environment.NewLine);
            }
        }
    }
}
