using System;

namespace LabOOP {
    public class MyTime {
        private const int SecondsPerMinute = 60;
        private const int SecondsPerHour = 3600;
        private const int SecondsPerDay = 86400; 

        public int Hour { get; }
        public int Minute { get; }
        public int Second { get; }

        public MyTime(int h, int m, int s) {
            if (h < 0 || h > 23)
                throw new ArgumentOutOfRangeException(nameof(h), "Години мають бути в межах 0..23.");
            if (m < 0 || m > 59)
                throw new ArgumentOutOfRangeException(nameof(m), "Хвилини мають бути в межах 0..59.");
            if (s < 0 || s > 59)
                throw new ArgumentOutOfRangeException(nameof(s), "Секунди мають бути в межах 0..59.");

            Hour = h;
            Minute = m;
            Second = s;
        }

        public static MyTime FromSecondsSinceMidnight(int totalSeconds) {
            totalSeconds %= SecondsPerDay;
            if (totalSeconds < 0)
                totalSeconds += SecondsPerDay;

            int h = totalSeconds / SecondsPerHour;
            int m = (totalSeconds / SecondsPerMinute) % 60;
            int s = totalSeconds % 60;

            return new MyTime(h, m, s);
        }

        public int ToSecondsSinceMidnight() {
            return Hour * SecondsPerHour + Minute * SecondsPerMinute + Second;
        }

        public MyTime AddSeconds(int seconds) {
            return FromSecondsSinceMidnight(ToSecondsSinceMidnight() + seconds);
        }

        public MyTime AddOneSecond() => AddSeconds(1);

        public MyTime AddOneMinute() => AddSeconds(SecondsPerMinute);

        public MyTime AddOneHour() => AddSeconds(SecondsPerHour);

        public int Difference(MyTime other) {
            if (other is null)
                throw new ArgumentNullException(nameof(other));

            return ToSecondsSinceMidnight() - other.ToSecondsSinceMidnight();
        }

        public static int operator -(MyTime t1, MyTime t2) => t1.Difference(t2);

        public string WhatLesson() {
            (MyTime Start, MyTime End, string Name)[] lessons =
            {
                (new MyTime(8, 0, 0),  new MyTime(9, 20, 0),  "1-а пара"),
                (new MyTime(9, 40, 0), new MyTime(11, 0, 0),  "2-а пара"),
                (new MyTime(11, 20, 0), new MyTime(12, 40, 0), "3-я пара"),
                (new MyTime(13, 0, 0), new MyTime(14, 20, 0), "4-а пара"),
                (new MyTime(14, 40, 0), new MyTime(16, 0, 0), "5-а пара"),
                (new MyTime(16, 20, 0), new MyTime(17, 40, 0), "6-а пара")
            };

            int currentSec = ToSecondsSinceMidnight();

            if (currentSec < lessons[0].Start.ToSecondsSinceMidnight())
                return "пари ще не почалися";

            if (currentSec >= lessons[^1].End.ToSecondsSinceMidnight())
                return "пари вже скінчилися";

            for (int i = 0; i < lessons.Length; i++) {
                int startSec = lessons[i].Start.ToSecondsSinceMidnight();
                int endSec = lessons[i].End.ToSecondsSinceMidnight();

                if (currentSec >= startSec && currentSec < endSec)
                    return lessons[i].Name;

                if (i < lessons.Length - 1) {
                    int nextStartSec = lessons[i + 1].Start.ToSecondsSinceMidnight();
                    if (currentSec >= endSec && currentSec < nextStartSec)
                        return $"перерва між {i + 1}-ю та {i + 2}-ю парами";
                }
            }

            return "пари вже скінчилися";
        }

        public override string ToString() {
            return $"{Hour}:{Minute:D2}:{Second:D2}";
        }

        public override bool Equals(object? obj) {
            return obj is MyTime other &&
                   Hour == other.Hour &&
                   Minute == other.Minute &&
                   Second == other.Second;
        }

        public override int GetHashCode() => HashCode.Combine(Hour, Minute, Second);
    }
}