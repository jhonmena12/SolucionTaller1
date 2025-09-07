using System;

namespace TimeLibrary
{
    public class Time
    {
        
        private int _hour;
        private int _minute;
        private int _second;
        private int _millisecond;

        
        public int Hour
        {
            get => _hour;
            set
            {
                if (!ValidHour(value)) throw new Exception($"The hour: {value}, is not valid.");
                _hour = value;
            }
        }

        public int Minute
        {
            get => _minute;
            set
            {
                if (!ValidMinute(value)) throw new Exception($"The minute: {value}, is not valid.");
                _minute = value;
            }
        }

        public int Second
        {
            get => _second;
            set
            {
                if (!ValidSecond(value)) throw new Exception($"The second: {value}, is not valid.");
                _second = value;
            }
        }

        public int Millisecond
        {
            get => _millisecond;
            set
            {
                if (!ValidMillisecond(value)) throw new Exception($"The millisecond: {value}, is not valid.");
                _millisecond = value;
            }
        }

        
        public Time() : this(0, 0, 0, 0) { }
        public Time(int h) : this(h, 0, 0, 0) { }
        public Time(int h, int m) : this(h, m, 0, 0) { }
        public Time(int h, int m, int s) : this(h, m, s, 0) { }

        public Time(int h, int m, int s, int ms)
        {
            Hour = h;
            Minute = m;
            Second = s;
            Millisecond = ms;
        }

        
        private bool ValidHour(int h) => h >= 0 && h <= 23;
        private bool ValidMinute(int m) => m >= 0 && m <= 59;
        private bool ValidSecond(int s) => s >= 0 && s <= 59;
        private bool ValidMillisecond(int ms) => ms >= 0 && ms <= 999;

       
        public long ToMilliseconds()
        {
            return (_hour * 3600000L) + (_minute * 60000L) + (_second * 1000L) + _millisecond;
        }

        public long ToSeconds()
        {
            return (_hour * 3600L) + (_minute * 60L) + _second;
        }

        public long ToMinutes()
        {
            return (_hour * 60L) + _minute;
        }

        
        public bool IsOtherDay(Time other)
        {
            long total = this.ToMilliseconds() + other.ToMilliseconds();
            return total >= 24L * 3600L * 1000L;
        }

        public Time Add(Time other)
        {
            long total = this.ToMilliseconds() + other.ToMilliseconds();
            long diaMs = 24L * 3600L * 1000L;
            total %= diaMs;

            int h = (int)(total / 3600000);
            total %= 3600000;

            int m = (int)(total / 60000);
            total %= 60000;

            int s = (int)(total / 1000);
            int ms = (int)(total % 1000);

            return new Time(h, m, s, ms);
        }

       
        public override string ToString()
        {
            DateTime dt = new DateTime(1, 1, 1, _hour, _minute, _second, _millisecond);
            return dt.ToString("hh:mm:ss.fff tt");
        }
    }
}
