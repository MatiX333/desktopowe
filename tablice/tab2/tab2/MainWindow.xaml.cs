
using System;
using System.Windows;

namespace wartosci_losowe_w_tablicach
{
    public partial class MainWindow : Window
    {
        int ileLosowan;

        const int rozmiar = 10;

        int[] tab = new int[rozmiar];

        int nrLosowania = 0;

        Random los = new Random();

        public MainWindow()
        {
            InitializeComponent();

            label4.Content = "Losowanie " +
                             nrLosowania +
                             " z " + rozmiar;
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            int p, q;

            if (!int.TryParse(textBox2.Text, out p) ||
                !int.TryParse(textBox3.Text, out q) ||
                !int.TryParse(textBox4.Text, out ileLosowan) ||
                ileLosowan < 1 ||
                q <= p ||
                q < 0 ||
                q == int.MaxValue)
            {
                MessageBox.Show("Podaj poprawne wartości p, q i ilości losowań.");
                return;
            }

            textBox1.Clear();

            textBox1.AppendText(
                "liczby całkowite z przedziału <p,q>, p<=x<=q"
                + Environment.NewLine);

            for (int i = 0; i < ileLosowan; i++)
            {
                int x = los.Next(p, q + 1);
                textBox1.AppendText(x + Environment.NewLine);
            }

            textBox1.AppendText(
                "liczby całkowite z przedziału (p,q>, p<x<=q"
                + Environment.NewLine);

            for (int i = 0; i < ileLosowan; i++)
            {
                int x = los.Next(p + 1, q + 1);
                textBox1.AppendText(x + Environment.NewLine);
            }

            textBox1.AppendText(
                "liczby całkowite z przedziału <0,q>, 0<=x<=q"
                + Environment.NewLine);

            for (int i = 0; i < ileLosowan; i++)
            {
                int x = los.Next(0, q + 1);
                textBox1.AppendText(x + Environment.NewLine);
            }

            textBox1.AppendText(
                "liczby rzeczywiste z przedziału <p,q>, p<=x<=q"
                + Environment.NewLine);

            for (int i = 0; i < ileLosowan; i++)
            {
                double x = p + los.NextDouble() * (q - (double)p);
                textBox1.AppendText(x + Environment.NewLine);
            }

            textBox1.AppendText(
                "liczby rzeczywiste z przedziału <0,1>, 0<=x<=1"
                + Environment.NewLine);

            for (int i = 0; i < ileLosowan; i++)
            {
                double x = los.NextDouble();
                textBox1.AppendText(x + Environment.NewLine);
            }

            textBox1.AppendText(
                "liczby rzeczywiste z przedziału <0,q>, 0<=x<=q"
                + Environment.NewLine);

            for (int i = 0; i < ileLosowan; i++)
            {
                double x = los.NextDouble() * q;
                textBox1.AppendText(x + Environment.NewLine);
            }

            textBox1.ScrollToEnd();
        }

        bool bylaWylosowana(int liczba, int[] t, int granica)
        {
            for (int i = 0; i < granica; i++)
            {
                if (t[i] == liczba)
                    return true;
            }

            return false;
        }

        void LosujDoTablicy()
        {
            textBox1.Clear();

            int p = int.Parse(textBox2.Text);

            int q = p + rozmiar - 1;

            int licznikLosowan = 0;

            while (licznikLosowan < rozmiar)
            {
                int x = los.Next(p, q + 1);

                if (!bylaWylosowana(x, tab, licznikLosowan))
                {
                    tab[licznikLosowan] = x;

                    textBox1.AppendText(
                        tab[licznikLosowan] + Environment.NewLine);

                    licznikLosowan++;
                }
            }

            textBox1.ScrollToEnd();
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            int p;

            if (!int.TryParse(textBox2.Text, out p) ||
                p > int.MaxValue - (rozmiar - 1))
            {
                MessageBox.Show("Podaj poprawną wartość p.");
                return;
            }

            LosujDoTablicy();

            button3.IsEnabled = true;

            nrLosowania = 0;

            label4.Content = "Losowanie " +
                             nrLosowania +
                             " z " + rozmiar;
        }

        void LosujElementTablicyBezPowtorzen(int[] t)
        {
            int id = los.Next(0, rozmiar - nrLosowania);

            textBox1.AppendText(
                "wylosowano :" + t[id] + Environment.NewLine);

            int bufor = t[id];

            t[id] = t[rozmiar - 1 - nrLosowania];

            t[rozmiar - 1 - nrLosowania] = bufor;

            nrLosowania++;

            label4.Content = "Losowanie " +
                             nrLosowania +
                             " z " + rozmiar;
        }

        private void button3_Click(object sender, RoutedEventArgs e)
        {
            if (nrLosowania == rozmiar)
                return;

            textBox1.AppendText(
                "Tablica przed losowaniem :" +
                Environment.NewLine);

            for (int i = 0; i < tab.Length; i++)
            {
                textBox1.AppendText(tab[i] + "; ");
            }

            textBox1.AppendText(Environment.NewLine);

            LosujElementTablicyBezPowtorzen(tab);

            textBox1.AppendText(
                "Tablica po losowaniu :" +
                Environment.NewLine);

            for (int i = 0; i < tab.Length; i++)
            {
                textBox1.AppendText(tab[i] + "; ");
            }

            textBox1.AppendText(Environment.NewLine);

            if (nrLosowania == rozmiar)
            {
                button3.IsEnabled = false;
            }

            textBox1.ScrollToEnd();
        }
    }
}
