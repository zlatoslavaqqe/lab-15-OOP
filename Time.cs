using System;

namespace TimeApp
{
    public class Time
    {
        private int[] t; // [години, хвилини, секунди]

        // 🔹 Конструктор
        public Time(int h, int m, int s)
        {
            t = new int[3];
            SetTime(h, m, s);
        }

        // 🔹 Конструктор копіювання
        public Time(Time other)
        {
            t = new int[3];
            for (int i = 0; i < 3; i++)
                t[i] = other.t[i];
        }

        // 🔹 Встановити час
        public void SetTime(int h, int m, int s)
        {
            t[0] = h;
            t[1] = m;
            t[2] = s;
        }

        // 🔹 Зміна частин
        public void SetHours(int h) => t[0] = h;
        public void SetMinutes(int m) => t[1] = m;
        public void SetSeconds(int s) => t[2] = s;

        // 🔹 Вивід
        public string GetTime()
        {
            return $"{t[0]:D2}:{t[1]:D2}:{t[2]:D2}";
        }
    }
}