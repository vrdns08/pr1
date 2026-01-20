using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите число элементов в массиве: ");
        int n = int.Parse(Console.ReadLine());
        int[] a = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введите {i + 1}-й элемент массива: ");
            a[i] = int.Parse(Console.ReadLine());
        }
        bool f = true;
        foreach (int x in a)
            if (x % 2 == 0)
                f = true;    
            else
                f = false;
        Console.WriteLine(f ? "Все элементы четные" : "Не все элементы четные");
        Console.ReadKey();
    }
}
