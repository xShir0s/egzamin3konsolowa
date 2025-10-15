using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace egzamin3konsolowa
{

    public class Sortowanie
    {
        Random rand = new Random();

        int[] tablica = new int[50];


        public void WypelnijTablice()
        {
            for (int i = 0; i < tablica.Length; i++)
            {
                tablica[i] = rand.Next(0, 101);
            }
        }

        public void WyswietlTablice()
        {
            foreach (int num in tablica)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }
        public void Maximum()
        {
            int max = tablica[0];
            for (int i = 1; i < tablica.Length; i++)
            {
                if (tablica[i] > max)
                {
                    max = tablica[i];
                }
            }
            Console.WriteLine("Maximum: " + max);
        }
        public void BubbleSort()
        {
            for (int i = 0; i < tablica.Length - 1; i++)
            {
                for (int j = 0; j < tablica.Length - i - 1; j++)
                {
                    if (tablica[j] > tablica[j + 1])
                    {
                        int temp = tablica[j];
                        tablica[j] = tablica[j + 1];
                        tablica[j + 1] = temp;
                    }
                }
            }
        }
    }
    
    internal class Program
    {
        

        static void Main(string[] args)
        {
            Sortowanie sortowanie = new Sortowanie();
            sortowanie.WypelnijTablice();
            Console.WriteLine("---------------");
            sortowanie.WyswietlTablice();
            Console.WriteLine("---------------");
            sortowanie.Maximum();
            Console.WriteLine("---------------");
            sortowanie.BubbleSort();
            Console.WriteLine("---------------");
            sortowanie.WyswietlTablice();
            Console.WriteLine("---------------");

        }
    }
}
