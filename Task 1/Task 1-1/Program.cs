using System;

namespace Task_1_1
{
    internal static class Program
    {
        /// <summary> Делитель аргумента тангенса. </summary>
        private const double AngleDivisor = 2;

        /// <summary> Коэффициент при константе c (4/5). </summary>
        private const double CCoefficient = 4.0 / 5.0;

        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args"> Список аргументов командной строки. </param>
        static void Main(string[] args)
        {
            const double a = 2;
            const double b = 3;
            const double c = 1;

            double x = GetNumber("Введите x = ");

            double y = GetResult(a, b, c, x);

            Console.WriteLine($"x = {x}; y = {y}");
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
        /// Вычисляет значение функции y = a * tg(|x| / 2) + b * корень кубический из x^2 + 4/5 * c.
        /// </summary>
        /// <param name="a"> Константа a. </param>
        /// <param name="b"> Константа b. </param>
        /// <param name="c"> Константа c. </param>
        /// <param name="x"> Переменная x. </param>
        /// <returns> Значение функции. </returns>
        static double GetResult(double a, double b, double c, double x)
        {
            return a * Math.Tan(Math.Abs(x) / AngleDivisor) + b * Math.Cbrt(x * x) + CCoefficient * c;
        }
    }
}