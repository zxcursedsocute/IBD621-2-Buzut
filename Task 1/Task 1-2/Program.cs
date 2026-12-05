using System;

namespace Task_1_2
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args"> Список аргументов командной строки. </param>
        static void Main(string[] args)
        {
            double first = GetNumber("Введите первое число: ");
            double second = GetNumber("Введите второе число: ");

            Console.WriteLine($"Сумма: {GetSum(first, second)}");
            Console.WriteLine($"Разность: {GetDifference(first, second)}");
            Console.WriteLine($"Произведение: {GetProduct(first, second)}");

            if (second == 0)
            {
                Console.WriteLine("Частное: деление на ноль невозможно.");
            }
            else
            {
                Console.WriteLine($"Частное: {GetQuotient(first, second)}");
            }
        }

        /// <summary>
        /// Получает число, введённое с клавиатуры.
        /// </summary>
        /// <param name="message"> Приглашение к вводу. </param>
        /// <returns> Введённое число. </returns>
        static double GetNumber(string message = "")
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? string.Empty;

            return double.Parse(input);
        }

        /// <summary>
        /// Вычисляет сумму двух чисел.
        /// </summary>
        /// <param name="first"> Первое число. </param>
        /// <param name="second"> Второе число. </param>
        /// <returns> Сумма. </returns>
        static double GetSum(double first, double second)
        {
            return first + second;
        }

        /// <summary>
        /// Вычисляет разность двух чисел.
        /// </summary>
        /// <param name="first"> Уменьшаемое. </param>
        /// <param name="second"> Вычитаемое. </param>
        /// <returns> Разность. </returns>
        static double GetDifference(double first, double second)
        {
            return first - second;
        }

        /// <summary>
        /// Вычисляет произведение двух чисел.
        /// </summary>
        /// <param name="first"> Первый множитель. </param>
        /// <param name="second"> Второй множитель. </param>
        /// <returns> Произведение. </returns>
        static double GetProduct(double first, double second)
        {
            return first * second;
        }

        /// <summary>
        /// Вычисляет частное двух чисел.
        /// </summary>
        /// <param name="first"> Делимое. </param>
        /// <param name="second"> Делитель (не равен нулю). </param>
        /// <returns> Частное. </returns>
        static double GetQuotient(double first, double second)
        {
            return first / second;
        }
    }
}