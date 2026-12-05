using System;

namespace Task_1_3
{
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args"> Список аргументов командной строки. </param>
        static void Main(string[] args)
        {
            double mass = GetNumber("Введите массу тела m, кг: ");
            double heat = GetNumber("Введите отданное количество теплоты Q, Дж: ");
            double capacity = GetNumber("Введите удельную теплоёмкость c, Дж/(кг·°C): ");

            if (mass == 0 || capacity == 0)
            {
                Console.WriteLine("Масса и удельная теплоёмкость не могут быть равны нулю.");
                return;
            }

            double delta = GetTemperatureChange(heat, mass, capacity);

            Console.WriteLine($"Температура тела изменилась на {delta} °C.");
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
        /// Вычисляет изменение температуры по формуле Δt = Q / (c * m).
        /// </summary>
        /// <param name="heat"> Количество теплоты Q, Дж. </param>
        /// <param name="mass"> Масса тела m, кг (не равна нулю). </param>
        /// <param name="capacity"> Удельная теплоёмкость c, Дж/(кг·°C) (не равна нулю). </param>
        /// <returns> Изменение температуры, °C. </returns>
        static double GetTemperatureChange(double heat, double mass, double capacity)
        {
            return heat / (capacity * mass);
        }
    }
}