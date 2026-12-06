
using System;
using System.Windows;
using System.Windows.Controls;

namespace Tablice
{
    public partial class MainWindow : Window
    {
        // Początkowy rozmiar tablic
        static int rozmiar = 1;

        // Tablice jednowymiarowe
        float[] t1 = new float[rozmiar];
        float[] t2 = new float[rozmiar];

        // Tablica wielowymiarowa
        float[,] tabWynikow;

        // Generator liczb losowych
        Random los = new Random();

        public MainWindow()
        {
            InitializeComponent();

            for (int i = 0; i < t1.GetLength(0); i++)
            {
                t1[i] = los.Next(0, 100);
                t2[i] = los.Next(0, 100);
            }

            wypiszTablice(t1, lista1);
            wypiszTablice(t2, lista2);
        }

        // Wypisywanie tablicy
        void wypiszTablice(Array t, ListBox lb)
        {
            lb.Items.Clear();

            for (int i = 0; i < t.GetLength(0); i++)
            {
                lb.Items.Add(
                    (i + 1).ToString() + ") " +
                    t.GetValue(i).ToString()
                );
            }
        }

        // Sortowanie A-Z
        void Sortuj_AdoZ_i_Wypisz(ref float[] t, ListBox lb)
        {
            Array.Sort(t);
            wypiszTablice(t, lb);
        }

        // Sortowanie Z-A
        void Sortuj_ZdoA_i_Wypisz(ref float[] t, ListBox lb)
        {
            Array.Sort(t);
            Array.Reverse(t);
            wypiszTablice(t, lb);
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            Sortuj_AdoZ_i_Wypisz(ref t1, lista1);
        }

        private void button7_Click(object sender, RoutedEventArgs e)
        {
            Sortuj_ZdoA_i_Wypisz(ref t2, lista2);
        }

        // Wspólna metoda wykonywania działań
        void Dzialanie(
            float[] tA,
            float[] tB,
            ref float[,] tWynik,
            ListBox lb,
            string znak)
        {
            lb.Items.Clear();

            int rozmiar = tA.GetLength(0);

            tWynik = new float[rozmiar, 3];

            for (int i = 0; i < rozmiar; i++)
            {
                tWynik[i, 0] = tA[i];
                tWynik[i, 1] = tB[i];

                switch (znak)
                {
                    case "+":
                        tWynik[i, 2] = tWynik[i, 0] + tWynik[i, 1];
                        break;

                    case "-":
                        tWynik[i, 2] = tWynik[i, 0] - tWynik[i, 1];
                        break;

                    case "*":
                        tWynik[i, 2] = tWynik[i, 0] * tWynik[i, 1];
                        break;

                    case "/":
                        if (tWynik[i, 1] == 0)
                        {
                            lb.Items.Add("Dzielenie przez zero!");
                            continue;
                        }

                        tWynik[i, 2] = tWynik[i, 0] / tWynik[i, 1];
                        break;
                }

                lb.Items.Add(
                    (i + 1).ToString() + ")" +
                    tWynik[i, 0] + znak +
                    tWynik[i, 1] + "=" +
                    tWynik[i, 2]
                );
            }
        }

        // Obsługa przycisków + - * /
        private void button3_Click(object sender, RoutedEventArgs e)
        {
            Button bt = sender as Button;

            string znak = bt.Tag.ToString();

            switch (znak)
            {
                case "+":
                    Dzialanie(t1, t2, ref tabWynikow, lista3, "+");
                    break;

                case "-":
                    Dzialanie(t1, t2, ref tabWynikow, lista3, "-");
                    break;

                case "*":
                    Dzialanie(t1, t2, ref tabWynikow, lista3, "*");
                    break;

                case "/":
                    Dzialanie(t1, t2, ref tabWynikow, lista3, "/");
                    break;
            }
        }

        // Zwiększanie rozmiaru tablicy
        void zwiekszRozmiarTablicy(ref float[] t, int rozmiar)
        {
            int staryRozmiar = t.GetLength(0);

            Array.Resize(ref t, rozmiar);

            for (int i = staryRozmiar; i < rozmiar; i++)
            {
                t[i] = los.Next(0, 100);
            }
        }

        // Przycisk zwiększania rozmiaru
        private void button1_Click(object sender, RoutedEventArgs e)
        {
            int nowyRozmiar;

            if (!int.TryParse(txtRozmiar.Text, out nowyRozmiar)
                || nowyRozmiar <= 0)
            {
                MessageBox.Show("Podaj poprawny rozmiar!");
                return;
            }

            zwiekszRozmiarTablicy(
                ref t1,
                t1.GetLength(0) + nowyRozmiar
            );

            wypiszTablice(t1, lista1);

            zwiekszRozmiarTablicy(
                ref t2,
                t2.GetLength(0) + nowyRozmiar
            );

            wypiszTablice(t2, lista2);

            lista3.Items.Clear();
        }
    }
}
