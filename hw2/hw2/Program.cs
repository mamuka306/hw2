//Print Numbers 1–10
for(int i=1; i<=10;  i++)
{
    Console.WriteLine(i);
}

//Sum of Numbers 1–100
int sum = default;

for(int i=0; i<=100; i++)
{
    sum += i;
}

Console.WriteLine($"sum = {sum}");

//Odd Numbers
for(int i=0; i <= 20; i++)
{
    if (i % 2 == 1)
    {
        Console.WriteLine(i);
    }
}

//Multiplication Table
Console.Write("Enter n: ");
int n = int.Parse(Console.ReadLine()!);

for (int i = 1; i <= 9; i++)
{
    Console.WriteLine($"{n} x {i} = {n * i}");
}


//Reverse Numbers
for (int i=10; i > 0; i--)
{
    Console.WriteLine(i);
}

//Factorial
Console.Write("Enter n: ");
int n = int.Parse(Console.ReadLine()!);

long factorial = 1;

for (int i = 1; i <= n; i++)
{
    factorial *= i;
}

Console.WriteLine("Factorial = " + factorial);

//Repeat Character
for (int i=0;i < 10; i++)
{
    Console.Write("*");
}

//8
int sum1 = default;
int b = default;
while (sum1 <= 50)
{
    sum1 += b;
    b++;
}

Console.WriteLine($"sum = {sum1}");

//9
string correctPassword = "1234";
string input;

do
{
    Console.Write("Enter password: ");
    input = Console.ReadLine();
}
while (input != correctPassword);

Console.WriteLine("Correct!");

//Palindrome Number Check
Console.Write("Enter a number: ");
string input1 = Console.ReadLine();

string reversed = "";
for (int i = input1.Length - 1; i >= 0; i--)
{
    reversed += input1[i];
}

if (input == reversed)
{
    Console.WriteLine("Palindrome");
}
else
{
    Console.WriteLine("Not Palindrome");
}

//Fibonacci Sequence
Console.Write("Enter n: ");
int k = int.Parse(Console.ReadLine()!);

int c = 0;
int d = 1;

for (int i = 0; i < k; i++)
{
    Console.Write(c + " ");
    int temp = c + d;
    c = d;
    d = temp;
}

Console.WriteLine();