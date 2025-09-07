using System;
using System.Collections.Generic;
using TimeLibrary;



namespace Time
{
    class Program
    {
        static void Main()
        {
            try
            {
                var t1 = new TimeLibrary.Time();
                var t2 = new TimeLibrary.Time(14);
                var t3 = new TimeLibrary.Time(9, 34);
                var t4 = new TimeLibrary.Time(19, 45, 56);
                var t5 = new TimeLibrary.Time(23, 3, 45, 678);

                var times = new List<TimeLibrary.Time> { t1, t2, t3, t4, t5 };

                foreach (TimeLibrary.Time time in times)
                {
                    Console.WriteLine($"Time: {time}");
                    Console.WriteLine($"\tMilliseconds : {time.ToMilliseconds(),15:N0}");
                    Console.WriteLine($"\tSeconds      : {time.ToSeconds(),15:N0}");
                    Console.WriteLine($"\tMinutes      : {time.ToMinutes(),15:N0}");
                    Console.WriteLine($"\tAdd          : {time.Add(t3)}");
                    Console.WriteLine($"\tIs Other day : {time.IsOtherDay(t4)}");
                    Console.WriteLine();
                }

                
                var t6 = new TimeLibrary.Time(45, -7, 90, -87);
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.Message);
            }
        }
    }
}