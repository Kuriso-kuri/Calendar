using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

class Calendar
{
    static bool Week(int Day, int FirstDay)
    {
        int DayOfWeek = (FirstDay + Day - 2) % 7 + 1;
        if (DayOfWeek == 6 || DayOfWeek == 7)
            return true;
        if((Day >= 1 && Day <= 5) || (Day >= 8 && Day <= 10))
            return true;
        
        return false;
    }

    static void Main()
    {
        int FirstDay;
        while (true)
        {
            Console.Write("Введите номер дня недели, с которого начинается месяц (1-пн, ...7-вс): ");
            if (int.TryParse(Console.ReadLine(), out FirstDay) && FirstDay >= 1 && FirstDay <= 7)
                break;
            Console.WriteLine("Ошибка! Введите число от 1 до 7.");
        }
        int Day;
        while (true)
        {
            Console.Write("Введите день месяца: ");
            if (int.TryParse(Console.ReadLine(), out Day) && Day >= 1 && Day <= 31)
                break;
            Console.WriteLine("Ошибка! Введите число от 1 до 31.");
        }
        Console.WriteLine("----Проверяем выходной ли день ----");
        if (Week(Day, FirstDay))
            Console.WriteLine("Выходной день");
        else
            Console.WriteLine("Рабочий день");
    }
}