using System;

namespace Task_2_3
{
    /// <summary>
    /// Положение точки относительно треугольника.
    /// </summary>
    internal enum PointPosition
    {
        /// <summary> Строго внутри. </summary>
        Inside,

        /// <summary> На границе (на стороне или в вершине). </summary>
        OnBorder,

        /// <summary> Снаружи. </summary>
        Outside,
    }

    internal static class Program
    {
        /// <summary> Допустимая погрешность при сравнении с нулём. </summary>
        private const double Epsilon = 1e-9;

        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args"> Список аргументов командной строки. </param>
        static void Main(string[] args)
        {
            double xa = GetNumber("Введите xA: ");
            double ya = GetNumber("Введите yA: ");
            double xb = GetNumber("Введите xB: ");
            double yb = GetNumber("Введите yB: ");
            double xc = GetNumber("Введите xC: ");
            double yc = GetNumber("Введите yC: ");
            double xm = GetNumber("Введите xM: ");
            double ym = GetNumber("Введите yM: ");

            if (Math.Abs(GetCross(xa, ya, xb, yb, xc, yc)) < Epsilon)
            {
                Console.WriteLine("Точки A, B и C лежат на одной прямой: треугольник вырожден.");
                return;
            }

            PointPosition position = GetPosition(xa, ya, xb, yb, xc, yc, xm, ym);

            switch (position)
            {
                case PointPosition.Inside:
                    Console.WriteLine("Точка M лежит внутри треугольника.");
                    break;
                case PointPosition.OnBorder:
                    Console.WriteLine("Точка M лежит на границе треугольника.");
                    break;
                default:
                    Console.WriteLine("Точка M лежит вне треугольника.");
                    break;
            }
        }

        /// <summary>
        /// Запрашивает у пользователя вещественное число до тех пор, пока ввод не будет корректным.
        /// </summary>
        /// <param name="message"> Приглашение к вводу. </param>
        /// <returns> Введённое число. </returns>
        static double GetNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? string.Empty;

                if (double.TryParse(input, out double result) && double.IsFinite(result))
                {
                    return result;
                }

                Console.WriteLine("Ошибка: введите число.");
            }
        }

        /// <summary>
        /// Вычисляет псевдоскалярное произведение векторов P1P2 и P1P3.
        /// Знак показывает, по какую сторону от прямой P1P2 лежит точка P3.
        /// </summary>
        /// <param name="x1"> Абсцисса точки P1. </param>
        /// <param name="y1"> Ордината точки P1. </param>
        /// <param name="x2"> Абсцисса точки P2. </param>
        /// <param name="y2"> Ордината точки P2. </param>
        /// <param name="x3"> Абсцисса точки P3. </param>
        /// <param name="y3"> Ордината точки P3. </param>
        /// <returns> Значение (x2 - x1)(y3 - y1) - (y2 - y1)(x3 - x1). </returns>
        static double GetCross(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            return (x2 - x1) * (y3 - y1) - (y2 - y1) * (x3 - x1);
        }

        /// <summary>
        /// Определяет положение точки M относительно невырожденного треугольника ABC.
        /// </summary>
        /// <param name="xa"> Абсцисса точки A. </param>
        /// <param name="ya"> Ордината точки A. </param>
        /// <param name="xb"> Абсцисса точки B. </param>
        /// <param name="yb"> Ордината точки B. </param>
        /// <param name="xc"> Абсцисса точки C. </param>
        /// <param name="yc"> Ордината точки C. </param>
        /// <param name="xm"> Абсцисса точки M. </param>
        /// <param name="ym"> Ордината точки M. </param>
        /// <returns> Положение точки M. </returns>
        static PointPosition GetPosition(
            double xa, double ya, double xb, double yb, double xc, double yc, double xm, double ym)
        {
            double d1 = GetCross(xa, ya, xb, yb, xm, ym);
            double d2 = GetCross(xb, yb, xc, yc, xm, ym);
            double d3 = GetCross(xc, yc, xa, ya, xm, ym);

            bool hasNegative = d1 < -Epsilon || d2 < -Epsilon || d3 < -Epsilon;
            bool hasPositive = d1 > Epsilon || d2 > Epsilon || d3 > Epsilon;

            if (hasNegative && hasPositive)
            {
                return PointPosition.Outside;
            }

            bool onBorder = Math.Abs(d1) <= Epsilon || Math.Abs(d2) <= Epsilon || Math.Abs(d3) <= Epsilon;

            return onBorder ? PointPosition.OnBorder : PointPosition.Inside;
        }
    }
}