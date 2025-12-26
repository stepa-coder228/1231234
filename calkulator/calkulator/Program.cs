using System;

class Calculator
{
    static void Main()
    {
        Console.WriteLine("Введите первое число:");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Введите второе число:");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"Сумма: {num1 + num2}");
        Console.WriteLine($"Разность: {num1 - num2}");
        Console.WriteLine($"Произведение: {num1 * num2}");

        if (num2 != 0)
            Console.WriteLine($"Частное: {num1 / num2}");
        else
            Console.WriteLine("Деление на ноль невозможно!");
    }
}