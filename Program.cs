using System;

class SimpleCalculator
{
    static void Main()
    {
        Console.WriteLine("🎯 Простой калькулятор на C#");
        Console.WriteLine("============================");

        while (true)
        {
            try
            {
                Console.Write("\nВведите первое число: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Введите оператор (+, -, *, /): ");
                char operation = Console.ReadKey().KeyChar;
                Console.WriteLine();

                Console.Write("Введите второе число: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                double result = Calculate(num1, num2, operation);
                Console.WriteLine($"\nРезультат: {num1} {operation} {num2} = {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("❌ Ошибка: Введите корректное число!");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("❌ Ошибка: Деление на ноль невозможно!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Произошла ошибка: {ex.Message}");
            }

            Console.Write("\nПродолжить? (y/n): ");
            if (Console.ReadKey().KeyChar != 'y')
                break;

            Console.Clear();
        }

        Console.WriteLine("\n👋 До свидания!");
    }

    static double Calculate(double a, double b, char operation)
    {
        return operation switch
        {
            '+' => a + b,
            '-' => a - b,
            '*' => a * b,
            '/' when b != 0 => a / b,
            '/' when b == 0 => throw new DivideByZeroException(),
            _ => throw new ArgumentException("Неверный оператор")
        };
    }
}