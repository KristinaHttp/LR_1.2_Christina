using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== РЕШЕНИЕ ТРЕХ ЗАДАЧ ===");

        // Задача 1: Проверка вхождения цифры в число
        Console.WriteLine("\n--- Задача 1: Проверка вхождения цифры ---");
        Console.Write("Введите целое число: ");
        int number1 = int.Parse(Console.ReadLine());
        Console.Write("Введите цифру для поиска (0-9): ");
        int digit = int.Parse(Console.ReadLine());

        if (digit < 0 || digit > 9)
        {
            Console.WriteLine("Цифра должна быть от 0 до 9!");
        }
        else
        {
            bool containsDigit = ContainsDigit(number1, digit);
            Console.WriteLine($"Цифра {digit} {(containsDigit ? "входит" : "не входит")} в запись числа {number1}");
        }

        // Задача 2: Переворот числа
        Console.WriteLine("\n--- Задача 2: Переворот числа ---");
        Console.Write("Введите целое число: ");
        int number2 = int.Parse(Console.ReadLine());
        int reversedNumber = ReverseNumber(number2);
        Console.WriteLine($"Исходное число: {number2}");
        Console.WriteLine($"Число в обратном порядке: {reversedNumber}");

        // Задача 3: Проверка на число Фибоначчи
        Console.WriteLine("\n--- Задача 3: Проверка числа Фибоначчи ---");
        Console.Write("Введите целое число: ");
        int number3 = int.Parse(Console.ReadLine());
        bool isFibonacci = IsFibonacci(number3);
        Console.WriteLine($"Число {number3} {(isFibonacci ? "является" : "не является")} числом Фибоначчи");
    }

    // Метод для проверки вхождения цифры в число
    static bool ContainsDigit(int number, int digit)
    {
        // Обрабатываем отрицательные числа
        number = Math.Abs(number);

        // Проверяем ноль отдельно
        if (number == 0 && digit == 0)
            return true;

        // Перебираем все цифры числа
        while (number > 0)
        {
            int currentDigit = number % 10;
            if (currentDigit == digit)
                return true;
            number /= 10;
        }

        return false;
    }

    // Метод для переворота числа
    static int ReverseNumber(int number)
    {
        bool isNegative = number < 0;
        int num = Math.Abs(number);
        int reversed = 0;

        while (num > 0)
        {
            int digit = num % 10;
            reversed = reversed * 10 + digit;
            num /= 10;
        }

        return isNegative ? -reversed : reversed;
    }

    // Метод для проверки, является ли число числом Фибоначчи
    static bool IsFibonacci(int number)
    {
        if (number < 0) return false;

        // Специальные случаи для 0 и 1
        if (number == 0 || number == 1) return true;

        // Вычисляем числа Фибоначчи, пока не превысим заданное число
        int a = 0;
        int b = 1;

        while (b < number)
        {
            int temp = a + b;
            a = b;
            b = temp;

            if (b == number)
                return true;
        }

        return b == number;
    }
}