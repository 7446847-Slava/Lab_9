using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lab2_3
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("==========================================================");
            Console.WriteLine("   РІВЕНЬ 1: РОЗМІЩЕННЯ БЕЗ ПОВТОРЕНЬ (Варіант 4)");
            Console.WriteLine("==========================================================\n");

            Console.Write("Введіть загальну кількість дисциплін (n): ");
            int n = int.Parse(Console.ReadLine());
            
            Console.Write("Введіть кількість дисциплін на день (k): ");
            int k = int.Parse(Console.ReadLine());

            long result1 = CalculateArrangements(n, k);
            Console.WriteLine($"\nТип вибірки: Розміщення без повторень");
            Console.WriteLine($"Кількість варіантів розкладу: {result1}\n");

            Console.WriteLine("==========================================================");
            Console.WriteLine("   РІВЕНЬ 2: ПЕРЕСТАНОВКИ З ПОВТОРЕННЯМИ (Варіант 4)");
            Console.WriteLine("==========================================================\n");

            Console.Write("Введіть кількість цифр '1': ");
            int n1 = int.Parse(Console.ReadLine());
            
            Console.Write("Введіть кількість цифр '2': ");
            int n2 = int.Parse(Console.ReadLine());
            
            Console.Write("Введіть кількість цифр '3': ");
            int n3 = int.Parse(Console.ReadLine());

            long result2 = CalculatePermutationsWithRepetition(n1, n2, n3);
            Console.WriteLine($"\nТип вибірки: Перестановки з повтореннями");
            Console.WriteLine($"Кількість дев'ятизначних чисел: {result2}\n");

            Console.WriteLine("==========================================================");
            Console.WriteLine("   РІВЕНЬ 3: ГЕНЕРАЦІЯ ТА ЗАПИС У ФАЙЛ");
            Console.WriteLine("==========================================================\n");

            string filename = "level3_output.txt";
            List<string> results = new List<string>();
            int[] disciplines = Enumerable.Range(1, n).ToArray();
            bool[] used = new bool[n];
            int[] current = new int[k];

            Console.WriteLine("Генерація варіантів розкладу...");
            GenerateArrangements(disciplines, k, 0, used, current, results);
            
            File.WriteAllLines(filename, results);
            Console.WriteLine($"Усі {results.Count} варіантів успішно записано у файл {filename}");
            Console.WriteLine("Файл знаходиться у папці з програмою.");
        }

        static long Factorial(int num)
        {
            long res = 1;
            for (int i = 2; i <= num; i++)
            {
                res *= i;
            }
            return res;
        }

        static long CalculateArrangements(int n, int k)
        {
            return Factorial(n) / Factorial(n - k);
        }

        static long CalculatePermutationsWithRepetition(int n1, int n2, int n3)
        {
            int total = n1 + n2 + n3;
            return Factorial(total) / (Factorial(n1) * Factorial(n2) * Factorial(n3));
        }

        static void GenerateArrangements(int[] elements, int k, int depth, bool[] used, int[] current, List<string> results)
        {
            if (depth == k)
            {
                results.Add(string.Join(" - ", current.Select(d => $"Дисципліна {d}")));
                return;
            }

            for (int i = 0; i < elements.Length; i++)
            {
                if (!used[i])
                {
                    used[i] = true;
                    current[depth] = elements[i];
                    
                    GenerateArrangements(elements, k, depth + 1, used, current, results);
                    
                    used[i] = false;
                }
            }
        }
    }
}