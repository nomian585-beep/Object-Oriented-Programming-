using System;

namespace ConsoleApp1
{
    public class Date
    {
        private int day;
        private int month;
        private int year;

        // Constructors
        public Date(int day, int month, int year)
        {
            if (month < 1 || month > 12)
                month = 1; // Default to January if invalid month
            else
                this.month = month;
            if (day < 1 || day > 31)
                this.day = 1; // Default to 1 if invalid day    
            else
                this.day = day;
            
            this.year = year;
        }
        public Date(Date date )
        {
            this.day = date.day;
            this.month = date.month;
            this.year = date.year;
        }
        // Getters
        public int GetYear()
        {
            return year;
        }

        public int GetMonth()
        {
            return month;
        }

        public int GetDay()
        {
            return day;
        }

        // Setters
        public void SetYear(int yearToSet)
        {
            this.year = yearToSet;
        }

        public void SetMonth(int monthToSet)
        {

            this.month = monthToSet;
        }

        public void SetDay(int dayToSet)
        {

            this.day = dayToSet;
        }

        // CompareTo method
        public int CompareTo(Date other)
        {
            if (this.year != other.year)
                return this.year - other.year;
            if (this.month != other.month)
                return this.month - other.month;
            return this.day - other.day;
        }

        // ToString method
        public override string ToString()
        {
            return this.day+"."+this.month+"."+this.year    ;
        }

        // IsLeapYear method
        public bool IsLeapYear()
        {
            if (year % 400 == 0)
                return true;
            if (year % 100 == 0)
                return false;
            if (year % 4 == 0)
                return true;
            return false;
        }
        // Static method to sort an array of dates using Bubble Sort
        public static void SortDates(Date[] dates)
        {
            int n = dates.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (dates[j].CompareTo(dates[j + 1]) > 0)
                    {
                        // Swap
                        Date temp = dates[j];
                        dates[j] = dates[j + 1];
                        dates[j + 1] = temp;
                    }
                }
            }
        }
    }
}