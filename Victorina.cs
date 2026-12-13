using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Разработка_мини_игр_на_C_
{
    internal class Victorina
    {
        public static void start()
        {
            Console.Clear();
            string[] questions = 
            {
                "Какой язык программирования мы изучаем?",
                "Сколько бит в одном байте?",
                "Столица Франции?",
                "Как называется главный метод в C#-программе?",
                "Что выведет Console.WriteLine(2 + 2)?",
                "Какой тип данных используется для целых чисел в C#?",
                "Какое ключевое слово создаёт новый объект класса?",
                "Какой символ ставится в конце каждой инструкции в C#?",
                "Как называется цикл с известным числом повторений?",
                "Какой метод считывает строку текста из консоли?"
            };

            string[,] options = 
            {
                { "1) Python", "2) C#", "3) Java", "4) C++" },
                { "1) 4", "2) 8", "3) 16", "4) 32" },
                { "1) Берлин", "2) Рим", "3) Париж", "4) Мадрид" },
                { "1) Start", "2) Begin", "3) Main", "4) Run" },
                { "1) 4", "2) 22", "3) Ошибку", "4) 44" },
                { "1) string", "2) double", "3) bool", "4) int" },
                { "1) create", "2) new", "3) class", "4) make" },
                { "1) :", "2) .", "3) ;", "4) ," },
                { "1) while", "2) if", "3) for", "4) switch" },
                { "1) ReadKey()", "2) WriteLine()", "3) ReadLine()", "4) Clear()" }
            };

            int[] correct = { 2, 2, 3, 3, 1, 4, 2, 3, 3, 3 };
            int answer = 0;
            for (int i = 0; i < questions.Length; i++)
            {
                bool game = true;
                while (game)
                {
                Console.Clear();
                Console.WriteLine($" {i} Вопрос:{questions[i]}");
                for (int j = 0; j < 4; j++)
                {
                    Console.WriteLine("  " + options[i, j]);
                }
                var key0 = Console.ReadLine();
                if (int.TryParse(key0, out int key) && key < 5 && key > 0)
                {
                        if (key == correct[i])
                        {
                            answer++;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write("\nВерно!");
                            Thread.Sleep(1000);
                            Console.ResetColor();
                            game = false;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("\nНеверно!");
                            Thread.Sleep(1000);
                            Console.ResetColor();
                            game = false;
                        }
                    }
                }
            }
            Console.Clear ();
            double percent = (double)answer / questions.Length * 100;

            string title;
            if (percent < 40)       title = "Новичок";
            else if (percent < 70)  title = "Знаток";
            else if (percent < 90)  title = "Мастер";
            else                    title = "Гений";

            Console.WriteLine("\t=== ИТОГИ ВИКТОРИНЫ ===");
            Console.WriteLine($"Верных ответов: {answer} из {questions.Length} ({percent:F0}%)");
            Console.WriteLine($"Ваш титул: {title}");
            Console.WriteLine("\nНажмите любую кнопку для возврата в меню...");
            Console.ReadKey(true);
        }
    }
}
