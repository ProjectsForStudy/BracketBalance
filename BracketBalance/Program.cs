/* Главная программа.
Создание текстового файла с алгоритмическим кодом */

using System;
using System.IO;

namespace BracketBalance
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Проверка баланса круглых скобок в файле");
            Console.WriteLine("");

            string filePath = GetFilePath();

            if (string.IsNullOrEmpty(filePath))
            {
                Console.WriteLine("Файл не указан. Завершение работы.");
                return;
            }

            // Проверка баланса скобок
            BalanceCheckResult result = BracketBalanceModule.CheckFileBracketBalance(filePath);

            // Вывод результата
            Console.WriteLine();
            Console.WriteLine("Результат проверки:");
            Console.WriteLine(result.Message);

            if (result.IsBalanced)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Баланс скобок соблюден!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибки в балансе скобок!");
            }

            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }


        // Получение пути к файлу от пользователя
        private static string GetFilePath()
        {
            Console.WriteLine();
            Console.WriteLine("Выберите способ ввода пути к файлу:");
            Console.WriteLine("1 - Ввести путь вручную");
            Console.WriteLine("2 - Использовать тестовый файл");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите путь к файлу: ");
                    return Console.ReadLine();

                case "2":
                    return CreateTestFile();

                default:
                    Console.WriteLine("Неверный выбор.");
                    return null;
            }
        }


        // Создание тестового файла с примером программы
        private static string CreateTestFile()
        {
            string testContent = @"// Пример программы на алгоритмическом языке. Вывод всех простых чисел до 100
алг ПростыеЧислаДо100
нач
  цел число, делитель
  лог флаг
  
  вывод ""Простые числа от 2 до 100:"", нс
  
  для число от 2 до 100 нц
    флаг := истина
    
    // Проверяем только нечетные делители для чисел > 2
    если число > 2 и mod(число, 2) = 0 то
      флаг := ложь
    иначе
      для делитель от 3 до цел(sqrt(число)) шаг 2 нц
        если mod(число, делитель)) = 0 то
          флаг := ложь
          выход
        все
      кц
    все
    
    если флаг то
      вывод число, "" ""
    все
  кц
  
  вывод нс
кон";

            string filePath = "test_program.txt";
            File.WriteAllText(filePath, testContent);
            Console.WriteLine($"Создан тестовый файл: {Path.GetFullPath(filePath)}");
            return filePath;
        }
    }
}