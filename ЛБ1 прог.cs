using System;

class Program
{
    static void Main()
    {
        //Задание 1
        //int a = int.Parse(Console.ReadLine());
        //int b = int.Parse(Console.ReadLine());
        //int c = int.Parse(Console.ReadLine());

        //int count = 0;
        //if (a % 2 == 0) count = count + 1;
        //if (b % 2 == 0) count = count + 1;
        //if (c % 2 == 0) count = count + 1;

        //if (count == 1)
        //    Console.WriteLine("Чет");
        //else
        //    Console.WriteLine("Нечет");

        //Задание 2
        //int a = int.Parse(Console.ReadLine());
        //int b = int.Parse(Console.ReadLine());
        //int c = int.Parse(Console.ReadLine());

        //int max = a;
        //if (b > max) max = b;
        //if (c > max) max = c;

        //Console.WriteLine(max);


        //Задание 3
        //int a = int.Parse(Console.ReadLine());
        //int b = int.Parse(Console.ReadLine());
        //int c = int.Parse(Console.ReadLine());

        //int min, mid, max;

        //if (a <= b && a <= c)
        //{
        //    min = a;
        //    if (b <= c)
        //    {
        //        mid = b; max = c;
        //    }
        //    else
        //    {
        //        mid = c; max = b;
        //    }
        //}
        //else if (b <= a && b <= c)
        //{
        //    min = b;
        //    if (a <= c)
        //    {
        //        mid = a; max = c;
        //    }
        //    else
        //    {
        //        mid = c; max = a;
        //    }
        //}
        //else
        //{
        //    min = c;
        //    if (a <= b)
        //    {
        //        mid = a; max = b;
        //    }
        //    else
        //    {
        //        mid = b; max = a;
        //    }
        //}

        //Console.WriteLine(min + " " + mid + " " + max);


        //Задание 4
        //int x1 = int.Parse(Console.ReadLine());
        //int y1 = int.Parse(Console.ReadLine());
        //int x2 = int.Parse(Console.ReadLine());
        //int y2 = int.Parse(Console.ReadLine());

        //int dx = x1 - x2;
        //int dy = y1 - y2;
        //if (dx < 0) dx = -dx;
        //if (dy < 0) dy = -dy;

        //if ((dx == 1 && dy == 2) || (dx == 2 && dy == 1))
        //    Console.WriteLine("Бьет");
        //else
        //    Console.WriteLine("Не бьет");


        //Заданеи 5
        //int x1 = int.Parse(Console.ReadLine());
        //int y1 = int.Parse(Console.ReadLine());
        //int x2 = int.Parse(Console.ReadLine());
        //int y2 = int.Parse(Console.ReadLine());

        //int dx = x1 - x2;
        //int dy = y1 - y2;
        //if (dx < 0) dx = -dx;
        //if (dy < 0) dy = -dy;

        //if (x1 == x2 || y1 == y2 || dx == dy)
        //    Console.WriteLine("Бьет");
        //else
        //    Console.WriteLine("Не бьет");


        //Задание 6
        //int day = int.Parse(Console.ReadLine());
        //int month = int.Parse(Console.ReadLine());
        //int year = int.Parse(Console.ReadLine());

        //// Проверка года и месяца
        //if (year < 1 || month < 1 || month > 12 || day < 1)
        //{
        //    Console.WriteLine("нет");
        //    return;
        //}

        //// Сколько дней в месяце?
        //int daysInMonth = 31;

        //if (month == 4 || month == 6 || month == 9 || month == 11)
        //    daysInMonth = 30;

        //else if (month == 2)
        //{
        //    // Проверка Февраль
        //    if (year % 100 == 0)
        //        daysInMonth = 28;
        //    else
        //        daysInMonth = 28;
        //}

        //if (day <= daysInMonth)
        //    Console.WriteLine("Норм");
        //else
        //    Console.WriteLine("Не норм");


        //Задание 7
        //int day = int.Parse(Console.ReadLine());
        //int month = int.Parse(Console.ReadLine());
        //int year = int.Parse(Console.ReadLine());

        //int daysInMonth = 31;

        //if (month == 4 || month == 6 || month == 9 || month == 11)
        //    daysInMonth = 30;
        //else if (month == 2)
        //{
        //    if (year % 100 == 0)
        //        daysInMonth = 28;
        //    else
        //        daysInMonth = 28;
        //}

        //// Переход на следующий день
        //day = day + 1;

        //if (day > daysInMonth)
        //{
        //    day = 1;
        //    month = month + 1;
        //    if (month > 12)
        //    {
        //        month = 1;
        //        year = year + 1;
        //    }
        //}

        //Console.Write(""+day+"."+month+"."+year);


        //Задание 8
        int n = int.Parse(Console.ReadLine());

        int lastCifra = n % 10;           // последняя цифра
        int lastDvaCifra = n % 100;      // две последние цифры

        if (lastDvaCifra >= 11 && lastDvaCifra <= 14)
        {
            Console.WriteLine(n + " рублей");
        }
        else if (lastCifra == 1)
        {
            Console.WriteLine(n + " рубль");
        }
        else if (lastCifra == 2 || lastCifra == 3 || lastCifra == 4)
        {
            Console.WriteLine(n + " рубля");
        }
        else
        {
            Console.WriteLine(n + " рублей");


        }
    }

}