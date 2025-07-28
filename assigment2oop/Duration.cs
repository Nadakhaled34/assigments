using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment2oop
{
    internal class Duration
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }



        public Duration() { }

        public Duration(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;


            if (Seconds >= 60)
            {
                Minutes += Seconds / 60;
                Seconds %= 60;

            }
            if (Minutes >= 60)
            {
                Hours += Minutes / 60;
                Minutes %= 60;

            }

        }

        public Duration(int seconds)
        {
            Hours = seconds / 3600;
            int remainder = seconds % 3600;
            Minutes = remainder / 60;
            Seconds = remainder % 60;
        }


        public override string ToString()
        {
            return $"Hours: {Hours} , Minutes: {Minutes}, Seconds: {Seconds} ";
        }


        public static Duration operator +(Duration D1, Duration D2)
        {
            int h = D1.Hours + D2.Hours;
            int m = D1.Minutes + D2.Minutes;
            int s = D1.Seconds + D2.Seconds;

            return new Duration(h, m, s);



        }
        
        public static Duration operator +(Duration D1, int seconds)
        {

            return new Duration(D1.Hours, D1.Minutes, D1.Seconds + seconds);

        }

       
        public static Duration operator +(int seconds, Duration D1)
        {

            return new Duration(D1.Hours, D1.Minutes, D1.Seconds + seconds);
        }

       
        public static Duration operator ++(Duration D1)
        {
            return new Duration(D1.Hours, D1.Minutes + 1, D1.Seconds);
        }


        

        public static Duration operator --(Duration D1)
        {

            return new Duration(D1.Hours, D1.Minutes - 1, D1.Seconds);
        }


        public static Duration operator -(Duration D1, Duration D2)
        {
            int h = Math.Abs(D1.Hours - D2.Hours);
            int m = Math.Abs(D1.Minutes - D2.Minutes);
            int s = Math.Abs(D1.Seconds - D2.Seconds);
            return new Duration(h, m, s);
        }

       

        public int sum()
        {
            return Hours * 3600 + Minutes * 60 + Seconds;
        }
        public static bool operator >(Duration D1, Duration D2)
        {
            return D1.sum() > D2.sum();

        }
        public static bool operator <(Duration D1, Duration D2)
        {
            return D1.sum() < D2.sum();

        }
      
        public static bool operator <=(Duration D1, Duration D2)
        {
            return D1.sum() <= D2.sum();

        }
        public static bool operator >=(Duration D1, Duration D2)
        {
            return D1.sum() >= D2.sum();

        }

        public static bool operator true(Duration D1)
        {
            return D1.Hours != 0 || D1.Minutes != 0 || D1.Seconds != 0;

        }

        public static bool operator false(Duration D1)
        {
            return D1.Hours == 0 && D1.Minutes == 0 && D1.Seconds == 0;

        }

        public static explicit operator DateTime(Duration D1)
        {
            return new DateTime(2025, 7, 26, D1.Hours, D1.Minutes, D1.Seconds);
        }


    }
}
