using System;
class Date
{
    private int day;
    private int month;
    private int year;

    public int Day
    {
        get { return day; }
        set { day = value; }
    }

    public int Month
    {
        get { return month; }
        set { month = value; }
    }

    public int Year
    {
        get { return year; }
        set { year = value; }
    }

    public string Day_Of_Week
    {
        get
        {
            int d = day;
            int m = month;
            int y = year;

            if (m < 3)
            {
                m += 12;
                y -= 1;
            }

            int K = y % 100;
            int J = y / 100;

            int h = (d + (13 * (m + 1)) / 5 + K + (K / 4) + (J / 4) + (5 * J)) % 7;

            string[] days = { "Saturday", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };
            return days[h];
        }
    }
    public Date()
    {
        day = 1;
        month = 1;
        year = 2000;
    }
    public Date(int d, int m, int y)
    {
        day = d;
        month = m;
        year = y;
    }

    public int diff(Date other)
    {
        return Math.Abs(ToDays() - other.ToDays());
    }

    private int ToDays()
    {
        return (year - 1) * 365 + (month - 1) * 30 + day;
    }

    public void AddDays(int n)
    {
        int all = ToDays() + n;

        year = all / 365 + 1;
        all %= 365;

        month = all / 30 + 1;
        day = all % 30;
        if (day == 0) day = 30;
    }

    public void Print()
    {
        Console.WriteLine($"{Day:D2}.{Month:D2}.{Year} ({Day_Of_Week})");
    }
}

class Program
{
    static void Main()
    {
        Date d1 = new Date();              
        Date d2 = new Date(15, 4, 2026);   

        d1.Print();
        d2.Print();
        Console.WriteLine("Різниця у днях: " + d1.diff(d2));
        d1.AddDays(40);
        Console.WriteLine("Дата після додавання 40 днів:");
        d1.Print();
    }
}
