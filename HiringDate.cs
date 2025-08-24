using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_OOP02
{
    public class HiringDate : IComparable<HiringDate>
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public HiringDate(int day, int month, int year)
        {
            if (day < 1 || day > 31) throw new ArgumentException("Invalid Day");
            if (month < 1 || month > 12) throw new ArgumentException("Invalid Month");
            if (year < 1900 || year > DateTime.Now.Year) throw new ArgumentException("Invalid Year");

            Day = day;
            Month = month;
            Year = year;
        }

        public int CompareTo(HiringDate other)
        {
            if (this.Year != other.Year) return this.Year.CompareTo(other.Year);
            if (this.Month != other.Month) return this.Month.CompareTo(other.Month);
            return this.Day.CompareTo(other.Day);
        }

        public override string ToString()
        {
            return $"{Day:D2}/{Month:D2}/{Year}";
        }
    }
}
 