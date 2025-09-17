using System;

class Program
{
    static void Main(string[] args)
    {
        //Login Authentication
        Console.Write("Enter username: ");
        string username = Console.ReadLine();

        Console.Write("Enter password: ");
        string password = Console.ReadLine();

        if (username == "username" && password == "password")
        {
            Console.WriteLine("Login Successful!");
        }
        else
        {
            Console.WriteLine("Invalid credentials!");
        }

        //Grade Calculator
        Console.Write("Enter marks (0-100): ");
        int marks = Convert.ToInt32(Console.ReadLine());

        if (marks < 0 || marks > 100)
        {
            Console.WriteLine("Marks must be between 0 and 100.");
            return;
        }

        if (marks >= 90)
        {
            Console.WriteLine("Grade: A+");
        }
        else if (marks >= 80)
        {
            Console.WriteLine("Grade: A");
        }
        else if (marks >= 70)
        {
            Console.WriteLine("Grade: B");
        }
        else
        {
            Console.WriteLine("Grade: C");
        }

        //Discount Calculation
        Console.Write("Enter amount: ");
        decimal amount = Convert.ToDecimal(Console.ReadLine());

        decimal discountRate;

        if (amount > 1000)
            discountRate = 0.10m;
        else
            discountRate = 0.05m;

        decimal discount = amount * discountRate;
        decimal finalPrice = amount - discount;

        Console.WriteLine($"Discount: {discount}$");
        Console.WriteLine($"Final price: {finalPrice}$");

        //Day of the Week
        Console.Write("Enter day number (1-7): ");
        int day = Convert.ToInt16(Console.ReadLine());

        if (day == 1)
            Console.WriteLine("Monday");
        else if (day == 2)
            Console.WriteLine("Tuesday");
        else if (day == 3)
            Console.WriteLine("Wednesday");
        else if (day == 4)
            Console.WriteLine("Thursday");
        else if (day == 5)
            Console.WriteLine("Friday");
        else if (day == 6)
            Console.WriteLine("Saturday");
        else if (day == 7)
            Console.WriteLine("Sunday");
        else
            Console.WriteLine("Invalid day number");

        //Traffic Light System
        Console.Write("Enter signal (Red, Yellow, Green): ");
        string signal = Console.ReadLine();

        if (signal == "Red")
        {
            Console.WriteLine("Stop!");
        }
        else if (signal == "Yellow")
        {
            Console.WriteLine("Get Ready!");
        }
        else if (signal == "Green")
        {
            Console.WriteLine("Go!");
        }
        else
        {
            Console.WriteLine("Invalid signal");
        }

        //ATM Withdrawal Validation
        Console.Write("Enter balance: ");
        decimal balance = Convert.ToDecimal(Console.ReadLine());

        Console.Write("Enter withdrawal amount: ");
        decimal withdrawal = Convert.ToDecimal(Console.ReadLine());

        if (withdrawal < 0)
        {
            Console.WriteLine("Invalid withdrawal amount");
        }
        else if (withdrawal > balance)
        {
            Console.WriteLine("Insufficient balance");
        }
        else
        {
            balance -= withdrawal;
            Console.WriteLine($"Withdrawal successful! Remaining balance: {balance}");
        }

        //Pass/Fail Result
        Console.Write("Enter score (0-100): ");
        int score = Convert.ToInt16(Console.ReadLine());

        if (score < 0 || score > 100)
        {
            Console.WriteLine("Score must be between 0 and 100.");
        }
        else if (score >= 50)
        {
            Console.WriteLine("Pass");
        }
        else
        {
            Console.WriteLine("Fail");
        }

        //Calculator Program
        Console.Write("Enter first number: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter second number: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter operator (+, -, *, /): ");
        char op = Convert.ToChar(Console.ReadLine());

        double result;

        if (op == '+')
        {
            result = a + b;
        }
        else if (op == '-')
        {
            result = a - b;
        }
        else if (op == '*')
        {
            result = a * b;
        }
        else if (op == '/')
        {
            if (b == 0)
            {
                Console.WriteLine("Division by zero is not allowed!");
                return;
            }
            result = a / b;
        }
        else
        {
            Console.WriteLine("Invalid operator!");
            return;
        }

        Console.WriteLine($"Result: {result}");

        //Voting Eligibility
        Console.Write("Enter age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        if (age < 0)
        {
            Console.WriteLine("Invalid age");
        }
        else if (age >= 18)
        {
            Console.WriteLine("Eligible to vote");
        }
        else
        {
            Console.WriteLine("Not eligible to vote");
        }

        //Employee Bonus Calculation
        Console.Write("Enter role (Manager / Developer / other): ");
        string role = Console.ReadLine();

        Console.Write("Enter salary: ");
        decimal salary = Convert.ToDecimal(Console.ReadLine());

        decimal bonusRate;

        if (role.Equals("Manager", StringComparison.OrdinalIgnoreCase))
        {
            if (salary > 2500)
                bonusRate = 0.15m;
            else
                bonusRate = 0.10m;
        }
        else if (role.Equals("Developer", StringComparison.OrdinalIgnoreCase))
        {
            if (salary > 2000)
                bonusRate = 0.12m;
            else
                bonusRate = 0.08m;
        }
        else
        {
            bonusRate = 0.05m;
        }

        decimal bonus = salary * bonusRate;
        Console.WriteLine($"Bonus: {bonus:C}");


    }
}



