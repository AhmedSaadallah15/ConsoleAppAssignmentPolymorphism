using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssignmentPolymorphism.Classes
{
    internal class Duration
    {

        public int Hours { get; set; }

        public int Minutes { get; set; }

        public int Seconds { get; set; }

        public Duration(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }


        public Duration(int sec)
        {

            Hours = sec / 3600;
            Seconds = sec % 3600;
             Minutes = sec / 60;
            Seconds = sec % 60;
            
        }



        public override string ToString()
        {
            return $"the Duration is {Hours} : {Minutes} : {Seconds} ";
        }


        public override bool Equals(object? obj)
        {

            if (obj is Duration x)
            {
                return Hours == x.Hours &&
                Minutes == x.Minutes &&
                Seconds == x.Seconds;
            }

            return false;

        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Hours, Minutes, Seconds);
        }

        public int ToTotalSeconds()
        {
            return Hours * 3600 + Minutes * 60 + Seconds;
        }


        public static Duration operator +(Duration x , Duration y)
        {

            return new Duration(x.Hours + y.Hours, x.Minutes + y.Minutes, x.Seconds + y.Seconds);


        }


        public static Duration operator +(Duration x, int sec)
        {

            return new Duration(x.ToTotalSeconds() + sec);


        }

        public static Duration operator +(int sec ,Duration x)
        {

            return new Duration(x.ToTotalSeconds() + sec);


        }


        public static Duration operator ++( Duration x)
        {

            return new Duration(x.Hours  , x.Minutes +1 , x.Seconds );


        }
        public static Duration operator --(Duration x)
        {

            return new Duration(x.Hours, x.Minutes - 1, x.Seconds);


        }

        public static Duration operator -(Duration x, Duration y)
        {

            return new Duration(x.Hours - y.Hours, x.Minutes - y.Minutes, x.Seconds - y.Seconds);


        }

        public static bool operator >(Duration x, Duration y)
        {

            return x.ToTotalSeconds() > y.ToTotalSeconds();


        }
        public static bool operator <(Duration x, Duration y)
        {

            return x.ToTotalSeconds() < y.ToTotalSeconds();


        }
        public static bool operator <=(Duration x, Duration y)
        {

            return x.ToTotalSeconds() <= y.ToTotalSeconds();


        }
        public static bool operator >=(Duration x, Duration y)
        {

            return x.ToTotalSeconds() >= y.ToTotalSeconds();


        }


        public static explicit operator DateTime(Duration x)
        {
            DateTime baseTime = DateTime.Today;
            return baseTime.AddHours(x.Hours).AddMinutes(x.Minutes).AddSeconds(x.Seconds);
        }


    }
}
