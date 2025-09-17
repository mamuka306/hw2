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


//Reverse Numbers
for(int i=10; i > 0; i--)
{
    Console.WriteLine(i);
}

//Factorial
//int n = 5;

//for(int i=0; i < n; i++)
//{

//}

//Console.WriteLine($"Factorial: {n}");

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
//Console.Write("Enter a number: ");
//string input1 = Console.ReadLine();

//string reversed = reversed(input1);

//if (input == reversed)
//{
//    Console.WriteLine("Palindrome");
//}
//else
//{
//    Console.WriteLine("Not Palindrome");
//}
