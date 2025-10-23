// Основной модуль программы
using System;
using System.Collections.Generic;
using System.IO;

namespace BracketBalance
{

    // Узел стека 
    public class StackNode<T>
    {
        public T Data { get; set; } // Хранимые данные
        public StackNode<T> Next { get; set; } // Ссылка на следующий узел

        public StackNode(T data)
        {
            Data = data;
            Next = null;
        }
    }

    // Реализация стека на основе односвязного списка
    public class Stack<T>
    {
        private StackNode<T> top;
        private int count;

        public int Count => count;
        public bool IsEmpty => top == null;

        public Stack()
        {
            top = null;
            count = 0;
        }


        // Добавление элемента в стек
        public void Push(T item)
        {
            StackNode<T> newNode = new StackNode<T>(item);
            newNode.Next = top;
            top = newNode;
            count++;
        }

        // Извлечение элемента из стека
        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Стек пуст");

            T data = top.Data;
            top = top.Next;
            count--;
            return data;
        }


        // Просмотр верхнего элемента без извлечения
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Стек пуст");

            return top.Data;
        }

        // Очистка стека
        public void Clear()
        {
            top = null;
            count = 0;
        }
    }


    // Модуль для проверки баланса скобок
    public static class BracketBalanceModule
    {
        // Проверка, является ли символ открывающей скобкой
        private static bool IsOpeningBracket(char c)
        {
            return c == '(';
        }


        // Проверка, является ли символ закрывающей скобкой
        private static bool IsClosingBracket(char c)
        {
            return c == ')';
        }


        // Проверка на соответствие открывающей и закрывающей скобок
        private static bool AreMatchingBrackets(char opening, char closing)
        {
            return (opening == '(' && closing == ')');
        }


        // Проверка баланса круглых скобок в тексте
        public static BalanceCheckResult CheckBracketBalance(string text)
        {
            Stack<char> bracketStack = new Stack<char>();
            int lineNumber = 1;
            int position = 0;

            for (int i = 0; i < text.Length; i++)
            {
                char currentChar = text[i];
                position++;

                // Переход на следующую строку
                if (currentChar == '\n')
                {
                    lineNumber++;
                    position = 0;
                }

                if (IsOpeningBracket(currentChar))
                {
                    // Добавление открывающейся скобки в стек
                    bracketStack.Push(currentChar);
                }
                else if (IsClosingBracket(currentChar))
                {
                    if (bracketStack.IsEmpty)
                    {
                        // Найдена закрывающая скобка без ответной открывающейся
                        return new BalanceCheckResult(
                            false,
                            $"Ошибка: лишняя закрывающая скобка в строке {lineNumber}, позиция {position}"
                        );
                    }

                    char lastBracket = bracketStack.Pop();
                    if (!AreMatchingBrackets(lastBracket, currentChar))
                    {
                        // Несоответствие типов скобок
                        return new BalanceCheckResult(
                            false,
                            $"Ошибка: несоответствие скобок в строке {lineNumber}, позиция {position}"
                        );
                    }
                }
            }

            // Проверка, остались ли не закрытые скобки
            if (!bracketStack.IsEmpty)
            {
                return new BalanceCheckResult(
                    false,
                    $"Ошибка: {bracketStack.Count} не закрытых скобок"
                );
            }

            return new BalanceCheckResult(true, "Баланс скобок соблюден");
        }

  
        // Чтение файла и проверка баланса скобок   
        public static BalanceCheckResult CheckFileBracketBalance(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return new BalanceCheckResult(false, $"Файл не найден: {filePath}");
                }

                string fileContent = File.ReadAllText(filePath);
                return CheckBracketBalance(fileContent);
            }
            catch (Exception ex)
            {
                return new BalanceCheckResult(false, $"Ошибка чтения файла: {ex.Message}");
            }
        }
    }


    // Результат проверки баланса скобок
    public class BalanceCheckResult
    {
        public bool IsBalanced { get; }
        public string Message { get; }

        public BalanceCheckResult(bool isBalanced, string message)
        {
            IsBalanced = isBalanced;
            Message = message;
        }
    }
}