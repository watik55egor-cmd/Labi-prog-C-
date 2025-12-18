using System;

class Program
{
    static void Main()
    {


        //Задание 1. Дано целое число. Определить, входит ли заданная цифра в запись этого числа.

        //Console.Write("Введите целое число: ");
        //int celoe = int.Parse(Console.ReadLine());

        //Console.Write("Введите цифру (0-9): ");
        //int cifra = int.Parse(Console.ReadLine());

        //// Если число отрицательное, делаем его положительным
        //if (celoe < 0)
        //    celoe = -celoe;

        //bool nashel = false;
        //int proverka = celoe;

        //// Пока число не станет 0
        //while (proverka > 0)
        //{
        //    // Берём последнюю цифру для проверки
        //    int lastCifra = proverka % 10;

        //    // Если она равна искомой — запоминаем и выходим
        //    if (lastCifra == cifra)
        //    {
        //        nashel = true;
        //        break; // Выход из цикла если выполнили условие
        //    }

        //    // Убираем последнюю цифру если не подошла
        //    proverka = proverka / 10;
        //}

        //if (nashel)
        //    Console.WriteLine("Цифра входит в число.");
        //else
        //    Console.WriteLine("Цифра НЕ входит в число.");


        //Задание 2. Из заданного целого числа сформировать новое, цифры в котором идут в обратном порядке.

        //Console.Write("Введите целое число: ");
        //int celoe = int.Parse(Console.ReadLine());

        //// Если число отрицательное, запоминаем знак и делаем положительным.
        //bool minus = celoe < 0;
        //if (minus)
        //    celoe = -celoe;

        //int perevert = 0;      // Новое число, которое будет ответом
        //int proverka = celoe;  // Копия числа для цикла

        //// Цикл для перевертывания 
        //while (proverka > 0)
        //{
        //    // Берём последнюю цифру
        //    int lastCifra = proverka % 10;

        //    // Добавляем её в начало нового числа
        //    perevert = perevert * 10 + lastCifra;

        //    // Убираем последнюю цифру из временного числа и звыершвем цикл когда он исполнит условие
        //    proverka = proverka / 10;
        //}

        //// Восстанавливаем знак, если был
        //if (minus)
        //    perevert = -perevert;

        //Console.WriteLine("Число в обратном порядке: " + perevert);


        //Задание 3. Определить, является ли заданное целое число числом Фибоначчи.

        Console.Write("Введите целое число: ");
        int celoe = int.Parse(Console.ReadLine());

        // Если число меньше 1, точно не подходит и сразу выводим результат
        if (celoe < 1)
        {
            Console.WriteLine("Не число Фибоначчи.");
            return;
        }

        // Первые два числа которые начинают послежовательность
        int f1 = 1; // Первое
        int f2 = 1; // Второе
        int fibonachi = 1; // текущее число Фибоначчи

        // Если число равно 1, то это уже Фибоначчи и выводим результат
        if (celoe == 1)
        {
            Console.WriteLine("Число Фибоначчи.");
            return;
        }

        // Генерируем числа Фибоначчи, пока не превысим начальное вводимое значение
        while (fibonachi < celoe)
        {
            fibonachi = f1 + f2;
            f1 = f2;
            f2 = fibonachi;
        }

        // Проверяем, совпало ли сгенерированное число с начальным
        if (fibonachi == celoe)
            Console.WriteLine("Число Фибоначчи.");
        else
            Console.WriteLine("Не число Фибоначчи.");

        //Первый раз узнал что есть такое число =)

    }
}
