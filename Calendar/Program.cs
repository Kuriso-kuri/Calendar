using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

class Calendar
{
    static bool Week(int day, int firstDay, int month)
    {
        int dayOfWeek = (firstDay + day - 2) % 7 + 1;
        if (dayOfWeek == 6 || dayOfWeek == 7)
            return true;
        switch (month)
        {
            case 1: 
                if (day >= 1 && day <= 11) 
                    return true;
                break;
            case 2: 
                if (day == 23) 
                    return true;
                break;
            case 3: 
                if (day == 8) 
                    return true;
                break;
            case 6: 
                if (day == 12) 
                    return true;
                break;
            case 11: 
                if (day == 4) 
                    return true;
                break;
            case 12: 
                if (day == 31) 
                    return true;
                break;
        }
        return false;
    }
    static int DaysOnMonth(int month)
    {
        switch (month)
        {
            case 1: case 3: case 5: case 7: case 8: case 10: case 12:
                return 31;
            case 4: case 6: case 9: case 11:
                return 30;
            case 2:
                return 28;
            default:
                return 0;
        }
    }
    static string MonthName(int month)
    {
        string[] months = {
            "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
            "Июль", "Август","Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
        };
        return months[month - 1];
    }
    static void Main()
    {
        int month;
        while (true)
        {
            Console.Write("Введите номер месяца (1-январь, ..., 12-декабрь): ");
            if (int.TryParse(Console.ReadLine(), out month) && month >= 1 && month <= 12)
                break;
            Console.WriteLine("Ошибка! Введите число от 1 до 12.");
        }
        int firstDay;
        while (true)
        {
            Console.Write("Введите номер дня недели, с которого начинается месяц (1-пн, ...7-вс): ");
            if (int.TryParse(Console.ReadLine(), out firstDay) && firstDay >= 1 && firstDay <= 7)
                break;
            Console.WriteLine("Ошибка! Введите число от 1 до 7.");
        }
        int daysOnMonth = DaysOnMonth(month);
        int day;
        while (true)
        {
            Console.Write("Введите день месяца:");
            if (int.TryParse(Console.ReadLine(), out day) && day >= 1 && day <= daysOnMonth)
                break;
            Console.WriteLine($"Ошибка! Введите число от 1 до {daysOnMonth}.");
        }
        Console.WriteLine("---- Проверяем выходной ли день ----");
        if (Week(day, firstDay, month))
            Console.WriteLine("Выходной день");
        else
            Console.WriteLine("Рабочий день");
    }
}