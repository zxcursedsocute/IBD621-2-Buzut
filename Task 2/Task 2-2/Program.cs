using System;

namespace Task_2_2
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args"> Список аргументов командной строки. </param>
        static void Main(string[] args)
        {
            double a = GetPositiveNumber("Введите длину первой стороны: ");
            double b = GetPositiveNumber("Введите длину второй стороны: ");
            double c = GetPositiveNumber("Введите длину третьей стороны: ");

            if (IsTriangle(a, b, c))
            {
                Console.WriteLine("Эти числа могут быть сторонами треугольника.");
            }
            else
            {
                Console.WriteLine("Эти числа не могут быть сторонами треугольника.");
            }
        }

        /// <summary>
        /// Запрашивает у пользователя положительное вещественное число.
        /// </summary>
        /// <param name="message"> Приглашение к вводу. </param>
        /// <returns> Положительное число. </returns>
        static double GetPositiveNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? string.Empty;

                if (!double.TryParse(input, out double result))
                {
                    Console.WriteLine("Ошибка: введите число.");
                }
                else if (double.IsNaN(result) || double.IsInfinity(result) || result <= 0)
                {
                    Console.WriteLine("Ошибка: длина стороны должна быть положительным числом.");
                }
                else
                {
                    return result;
                }
            }
        }

        /// <summary>
        /// Проверяет, существует ли треугольник с заданными сторонами
        /// (сумма любых двух сторон строго больше третьей).
        /// </summary>
        /// <param name="a"> Первая сторона. </param>
        /// <param name="b"> Вторая сторона. </param>
        /// <param name="c"> Третья сторона. </param>
        /// <returns> true, если треугольник существует; иначе false. </returns>
        static bool IsTriangle(double a, double b, double c)
        {
            return a + b > c && a + c > b && b + c > a;
        }
    }
}