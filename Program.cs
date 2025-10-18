using System;

class SimpleCalculator
{
    static void Main()
    {
        while (true)
        {
            double num1, num2, result = 0;
            char operation;

            Console.WriteLine("Simple Calculator");
            Console.Write("Enter first number: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter an operator (+, -, *, /): ");
            operation = Convert.ToChar(Console.ReadLine());

            if (operation == '+' || operation == '-' || operation == '*' || operation == '/')
            {
                Console.Write("Enter second number: ");
                num2 = Convert.ToDouble(Console.ReadLine());

                switch (operation)
                {
                    case '+':
                        result = num1 + num2;
                        break;
                    case '-':
                        result = num1 - num2;
                        break;
                    case '*':
                        result = num1 * num2;
                        break;
                    case '/':
                        if (num2 != 0)
                            result = num1 / num2;
                        else
                        {
                            Console.WriteLine("Error: Division by zero");
                            continue;
                        }
                        break;
                }

                Console.WriteLine("Result: " + result);
            }
            else
            {
                Console.WriteLine("Please enter a correct operation.");
                continue;
            }

            Console.Write("Do you want to perform another calculation? (y/n): ");
            char choice = Convert.ToChar(Console.ReadLine());

            if (choice != 'y' && choice != 'Y')
                break;
        }
    }
}
