using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Lab._7
{
    internal class Program
    {
        //Exemple de subprograme / metode
        //a.Subprogram de tip functie
        //Elaborati un program care calculeaza suma a doua numere intregi x si y trasmise ca si parametri.



        //Subragramul care calculeaza 
        //a
        
        public static void Suma_P(int x, int y)
        {
            int s;
            s = x - y;
            Console.WriteLine($"{x} - {y} = {s}");

        }

        static void Main(string[] args)
        {
            int a, b;
            Console.WriteLine("Dati un numar intreg a:");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("Dati un numar intreg b:");
            b = int.Parse(Console.ReadLine());
            int rezultat = Suma(a, b);//Apel de functie
            Console.WriteLine($"{a} + {b} = {rezultat}");
            rezultat = Diferenta(a, b);
            Console.WriteLine($"{a} - {b} = {rezultat}");
            rezultat = Produs(a, b);
            Console.WriteLine($"{a}* {b} = {rezultat}");









































        }
    }
}
