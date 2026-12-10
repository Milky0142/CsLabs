using System;

namespace sem_1_lab_06_realtime_monitor
{
    internal class Program
    {
        // хранение последних 20 измерений
        private const int HistorySize = 20;
        private static readonly double[] CpuHistory = new double[HistorySize];
        private static readonly double[] RamHistory = new double[HistorySize];
        private static readonly double[] TempHistory = new double[HistorySize];

        private static int _currentIndex = 0;
        private static int _measurementsCount = 0;

        private static void Main()
        {
            var monitor = new ServerMonitor();
            monitor.DataReceived += OnDataReceived;

            Console.WriteLine("Мониторинг запущен. Нажмите Enter для выхода.");
            monitor.Start();

            Console.ReadLine();
            monitor.Stop();
        }

        private static void OnDataReceived(double cpu, double ram, double temperature)
        {
            // сохранение данных в массивы

            CpuHistory[_currentIndex] = cpu;
            RamHistory[_currentIndex] = ram;
            TempHistory[_currentIndex] = temperature;

            _currentIndex = (_currentIndex + 1) % HistorySize;
            if (_measurementsCount < HistorySize)
            {
                _measurementsCount++;
            }

            // перерисовка экрана

            Console.Clear();
            Console.WriteLine("=== МОНИТОРИНГ СЕРВЕРА ===");
            Console.WriteLine($"CPU: {cpu:F1}% | RAM: {ram:F1}% | Temp: {temperature:F1} °C\n");

            DrawGraph("CPU", CpuHistory);
            Console.WriteLine();
            DrawGraph("RAM", RamHistory);
            Console.WriteLine();
            DrawGraph("TEMP", TempHistory);
        }

        private static void DrawGraph(string title, double[] history)
        {
            Console.Write($"{title,-5}: ");

            if (_measurementsCount == 0)
            {
                Console.WriteLine(new string('.', HistorySize));
                return;
            }

            // откуда начинать чтение

            int startIndex = _measurementsCount == HistorySize ? _currentIndex : 0;

            for (var i = 0; i < HistorySize; i++)
            {
                if (i < _measurementsCount)
                {
                    int realIndex = (startIndex + i) % HistorySize;
                    double value = history[realIndex];
                    Console.Write('#');
                }
                else
                {
                    Console.Write('.');
                }
            }
            Console.WriteLine();
        }
    }
}
