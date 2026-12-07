using System;
using System.Text;

namespace LabOOP {
    class Program {
        static void Main() {
            Console.OutputEncoding = Encoding.UTF8;

            MyTime t1 = new MyTime(8, 5, 9);
            MyTime t2 = new MyTime(23, 59, 59);

            Console.WriteLine($"t1 = {t1}");
            Console.WriteLine($"t2 = {t2}");
            Console.WriteLine($"Секунд від півночі для t1: {t1.ToSecondsSinceMidnight()}");
            Console.WriteLine($"З 3661 секунди: {MyTime.FromSecondsSinceMidnight(3661)}");
            Console.WriteLine($"З -1 секунди: {MyTime.FromSecondsSinceMidnight(-1)}");

            Console.WriteLine("\n--- Додавання часу ---");
            Console.WriteLine($"t2 + 1 сек = {t2.AddOneSecond()}");
            Console.WriteLine($"t2 + 1 хв  = {t2.AddOneMinute()}");
            Console.WriteLine($"t2 + 1 год = {t2.AddOneHour()}");
            Console.WriteLine($"t1 + 90000 сек = {t1.AddSeconds(90000)}");
            Console.WriteLine($"t1 - 3600 сек  = {t1.AddSeconds(-3600)}");
            Console.WriteLine($"t1 залишився незмінним: {t1}");

            Console.WriteLine("\n--- Різниця ---");
            Console.WriteLine($"t2.Difference(t1) = {t2.Difference(t1)} сек");
            Console.WriteLine($"t1 - t2 = {t1 - t2} сек");

            Console.WriteLine("\n--- Розклад дзвінків ---");
            MyTime[] testTimes =
            {
                new MyTime(7, 30, 0),
                new MyTime(8, 0, 0),
                new MyTime(9, 25, 0),
                new MyTime(12, 39, 59),
                new MyTime(17, 40, 0)
            };

            foreach (var t in testTimes) {
                Console.WriteLine($"{t} -> {t.WhatLesson()}");
            }

            Console.WriteLine("\n--- Перевірка валідації ---");
            try {
                var invalid = new MyTime(25, 0, 0);
            } catch (ArgumentOutOfRangeException ex) {
                Console.WriteLine($"Очікувана помилка: {ex.Message}");
            }
        }
    }
}