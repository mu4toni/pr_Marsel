using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr_Marsel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> grades = new Dictionary<int, string>()
{
    {5, "отлично"},
    {4, "хорошо"},
    {3, "удовлетворительно"},
    {2, "неудовлетворительно"}
};
            Console.Write("Введите оценки через пробел: ");
            string input = Console.ReadLine();
            string[] parts = input.Split(' ');
            List<int> enteredGrades = new List<int>();
            Console.WriteLine("\nРезультаты перевода:");
            foreach (string p in parts)
            {
                if (int.TryParse(p, out int g))
                {
                    enteredGrades.Add(g);

                    if (grades.ContainsKey(g))
                        Console.WriteLine($"{g} -> {grades[g]}");
                    else
                        Console.WriteLine($"{g} -> нет такой оценки");
                }
            }
            Console.Write("\nХотите добавить новую оценку? (да/нет): ");
            string answer = Console.ReadLine().ToLower();
            if (answer == "да")
            {
                Console.Write("Введите числовую оценку: ");
                int newKey = int.Parse(Console.ReadLine());
                Console.Write("Введите текстовое описание: ");
                string newValue = Console.ReadLine();
                grades[newKey] = newValue;
                Console.WriteLine($"Оценка {newKey} -> \"{newValue}\" добавлена в словарь");
            }
            int e = 0, m = 0, s = 0;
            int sum = 0, count = 0;
            foreach (int g in enteredGrades)
            {
                if (grades.ContainsKey(g))
                {
                    sum += g;
                    count++;
                    if (g == 5) e++;
                    if (g == 4) m++;
                    if (g == 3) s++;
                }
            }
            Console.WriteLine("\nСтатистика:");
            Console.WriteLine($"Отличных: {e}");
            Console.WriteLine($"Хороших: {m}");
            Console.WriteLine($"Удовлетворительных: {s}");
            if (count > 0)
                Console.WriteLine($"Средний балл: {(double)sum / count:F2}");
            else
                Console.WriteLine("Средний балл: нет данных");
            Console.Write("\nВведите текстовую оценку: ");
            string textGrade = Console.ReadLine().ToLower();
            bool found = false;
            foreach (var pair in grades)
            {
                if (pair.Value.ToLower() == textGrade)
                {
                    Console.WriteLine($"Числовая оценка: {pair.Key}");
                    found = true;
                    break;
                }
            }
            if (!found)
                Console.WriteLine("Такой текстовой оценки нет");
        }
    }
}
