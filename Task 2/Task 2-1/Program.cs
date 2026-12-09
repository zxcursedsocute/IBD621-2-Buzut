using System;

namespace Task_2_1
{
    /// <summary>
    /// Вид вычисления.
    /// </summary>
    internal enum ActionType
    {
        /// <summary> Действие не выбрано. </summary>
        None = 0,

        /// <summary> Площадь прямоугольника по двум сторонам. </summary>
        RectangleArea = 1,

        /// <summary> Площадь треугольника по стороне и высоте. </summary>
        TriangleArea = 2,
    }

    internal static class Program
    {
        /// <summary> Коэффициент в формуле площади треугольника (1/2). </summary>
        private const double TriangleAreaFactor = 0.5;

        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args"> Список аргументов командной строки. </param>
        static void Main(string[] args)
        {
            ActionType action = GetActionType();

            switch (action)
            {
                case ActionType.RectangleArea:
                    double width = GetPositiveNumber("Введите первую сторону прямоугольника: ");
                    double height = GetPositiveNumber("Введите вторую сторону прямоугольника: ");
                    Console.WriteLine($"Площадь прямоугольника = {GetRectangleArea(width, height)}");
                    break;

                case ActionType.TriangleArea:
                    double side = GetPositiveNumber("Введите сторону треугольника: ");
                    double h = GetPositiveNumber("Введите высоту, проведённую к этой стороне: ");
                    Console.WriteLine($"Площадь треугольника = {GetTriangleArea(side, h)}");
                    break;

                default:
                    Console.WriteLine("Неизвестное действие.");
                    break;
            }
        }

        /// <summary>
        /// Запрашивает у пользователя вид вычисления до тех пор, пока не будет введено корректное значение.
        /// </summary>
        /// <returns> Выбранный вид вычисления. </returns>
        static ActionType GetActionType()
        {
            while (true)
            {
                Console.WriteLine("Выберите действие:");
                Console.WriteLine($"  {(int)ActionType.RectangleArea} - площадь прямоугольника по сторонам");
                Console.WriteLine($"  {(int)ActionType.TriangleArea} - площадь треугольника по стороне и высоте");
                Console.Write("Ваш выбор: ");

                string input = Console.ReadLine() ?? string.Empty;

                if (Enum.TryParse(input, out ActionType result) && result != ActionType.None && Enum.IsDefined(result))
                {
                    return result;
                }

                Console.WriteLine($"Ошибка: введите {(int)ActionType.RectangleArea} или {(int)ActionType.TriangleArea}.");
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
                    Console.WriteLine("Ошибка: значение должно быть положительным числом.");
                }
                else
                {
                    return result;
                }
            }
        }

        /// <summary>
        /// Вычисляет площадь прямоугольника.
        /// </summary>
        /// <param name="width"> Первая сторона. </param>
        /// <param name="height"> Вторая сторона. </param>
        /// <returns> Площадь прямоугольника. </returns>
        static double GetRectangleArea(double width, double height)
        {
            return width * height;
        }

        /// <summary>
        /// Вычисляет площадь треугольника по стороне и высоте, проведённой к ней.
        /// </summary>
        /// <param name="side"> Сторона треугольника. </param>
        /// <param name="height"> Высота, проведённая к стороне. </param>
        /// <returns> Площадь треугольника. </returns>
        static double GetTriangleArea(double side, double height)
        {
            return TriangleAreaFactor * side * height;
        }
    }
}