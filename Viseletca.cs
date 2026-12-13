using System;
using System.Collections.Generic;
using System.Linq;

namespace Разработка_мини_игр_на_C_
{
    internal class Viseletca
    {
        public static void start()
        {
            string[] words =
            {
                "программа", "массив", "алгоритм", "переменная", "компилятор", "интерфейс",
                "библиотека", "отладка", "функция", "консоль", "строка", "цикл"
            };

            string[] riddles =
            {
                "Без рук, без ног, а в компьютере живёт, команды чётко исполняет и к результату нас ведёт",
                "Живут под одной фамилией в одном длинном доме, у каждого свой номер квартиры, но все одной породы",
                "Не рецепт для пирога, но без него не сваришь код: шаг за шагом, строго по порядку, к ответу приведёт",
                "Коробочка с именем в памяти хранится: то число в неё положат, то слово в ней поселится",
                "Строгий переводчик с языка людей на язык машин: найдёт хоть одну опечатку — и откажется работать",
                "Обещает, что класс будет уметь делать нужные вещи, но сам за него работу не выполняет",
                "В ней не пылятся бумажные книжки, а хранится готовый код, который можно подключить к проекту",
                "Охота на невидимых жуков: идём по коду шаг за шагом, чтобы поймать и исправить все ошибки",
                "Мини-завод внутри программы: принимает данные на вход, перерабатывает их и выдаёт готовый результат",
                "Чёрное окно без лишних картинок — общается с тобой только текстом да мигающим курсором",
                "Бусы из букв, цифр и пробелов, в двойные кавычки надёжно одетые",
                "Белка в колесе внутри программы: бежит по кругу, пока условие не скажет «хватит»"
            };

            string[] gallows =
            {
                "  +---+\n  |   |\n      |\n      |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n      |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n  |   |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|   |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n /    |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n / \\  |\n      |\n========="
            };

            Random rnd = new Random();
            int number = rnd.Next(0, words.Length);
            string secretWord = words[number].ToUpper();
            string riddle = riddles[number];
            char[] guessedWord = new char[secretWord.Length];

            for (int i = 0; i < guessedWord.Length; i++)
            {
                guessedWord[i] = '_';
            }

            List<char> usedLetters = new List<char>();
            int errors = 0;
            const int maxErrors = 6;
            string message = ""; 

            while (errors < maxErrors && Array.Exists(guessedWord, c => c == '_'))
            {
                Console.Clear();
                Console.WriteLine("=== ИГРА «ВИСЕЛИЦА» ===");
                Console.WriteLine($"Загадка: {riddle}\n");
                Console.WriteLine(gallows[errors]);
                Console.WriteLine($"\nСлово: {string.Join(" ", guessedWord)}");
                Console.WriteLine($"Использованные буквы: {string.Join(", ", usedLetters)}");
                Console.WriteLine($"Осталось попыток: {maxErrors - errors}");

                if (!string.IsNullOrEmpty(message))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n{message}");
                    Console.ResetColor();
                    message = "";
                }

                Console.Write("\nВведите русскую букву: ");
                string input = Console.ReadLine()?.Trim().ToUpper();

                if (string.IsNullOrEmpty(input) || input.Length != 1)
                {
                    message = "Ошибка! Нужно ввести ровно одну букву.";
                    continue;
                }

                char letter = input[0];

                if (!((letter >= 'А' && letter <= 'Я') || letter == 'Ё'))
                {
                    message = "Ошибка! Введите русскую букву.";
                    continue;
                }

                if (usedLetters.Contains(letter))
                {
                    message = "Эта буква уже была! Попробуйте другую.";
                    continue;
                }

                usedLetters.Add(letter);

                if (secretWord.Contains(letter))
                {
                    for (int i = 0; i < secretWord.Length; i++)
                    {
                        if (secretWord[i] == letter)
                        {
                            guessedWord[i] = letter;
                        }
                    }
                }
                else
                {
                    errors++;
                }
            }

            Console.Clear();
            Console.WriteLine(gallows[errors]);
            Console.WriteLine($"\nСлово: {string.Join(" ", guessedWord)}\n");

            if (errors == maxErrors)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Проигрыш! Загаданное слово: {secretWord}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Победа! Вы отгадали слово: {secretWord}");
            }

            Console.ResetColor();
            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey(true);
        }
    }
}
