
using System;
class Program
{
    static void Main()
    {
        /*Console.Write("Введите n: ");
         int n = int.Parse(Console.ReadLine());
         Console.Write("Введите p: ");
         int p = int.Parse(Console.ReadLine());*/


        double[] h = new double[25];


        for (int i = 1; i < 15; i++)
            h[i] = double.Parse(Console.ReadLine());

        double s = 0;
        for (int i = 1; i < 15; i += 2)
            s -= h[i];







        Console.WriteLine($"{s:F2}");
    }
}