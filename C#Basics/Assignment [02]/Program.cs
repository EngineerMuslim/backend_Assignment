//Q1. Print all numbers from 1 to the entered integer
Console.Write("Enter a Number :");
int number=Convert.ToInt32(Console.ReadLine());
for(int i = 1; i <= number; i++)
{
    Console.WriteLine(i);
}
//                                **************************************************************
//Q2. Print the multiplication table up to 12
Console.Write("Enter an integer: ");
int number2 = Convert.ToInt32(Console.ReadLine());
for (int i = 1;i <= 12; i++)
{   
    Console.WriteLine(number2*i);
}
//                                **************************************************************
//Q3. Print all even numbers between 1 and the entered number
Console.Write("Enter an integer: ");
int number3 = Convert.ToInt32(Console.ReadLine());
for(int i = 1; i <= number3; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
    //**another solution **
    //for (int i = 2; i <= number; i += 2)
    //{
    //   Console.WriteLine(i);
    //}
}
//                                **************************************************************
//Q4. Calculate the power of two integers
Console.Write("Enter the base: ");
int number4 = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter the exponent: ");
int power = Convert.ToInt32(Console.ReadLine());
int result = 1;
if (power >= 0)
{
    for (int i = 1; i <= power; i++)
    {
        result *= number4;
    }
    Console.WriteLine("Result = " + result);
}
else
{
    Console.WriteLine("Please enter a non-negative exponent.");
}
//                                **************************************************************
//Q5. Calculate the total, average, and percentage of five subjects
double total = 0;
for (int i = 1; i <= 5; i++)
{
    Console.Write("Enter an number : ");
    double number5=Convert.ToDouble(Console.ReadLine());
    total+= number5;
}
double average = total / 5;
double percentage = (total / 500) * 100;
Console.WriteLine("Total marks = " + total);
Console.WriteLine("Average Marks = " + average);
Console.WriteLine("Percentage = " + percentage + "%");
//                                **************************************************************
//Q6. Reverse a string
Console.Write("Enter a string: ");
string text=Console.ReadLine()?? " ";
string reverse ="";
for(int i=text.Length-1;i>=0;i-- ){
    reverse+= text[i];
}
Console.WriteLine("Reversed string: " + reverse);
//                                **************************************************************
//Q7. Reverse an integer
Console.Write("Enter an integer: ");
int number7 = Convert.ToInt32(Console.ReadLine());
int reversed = 0;
while(number7 != 0)
{
    int digit = number7 % 10;
    reversed = reversed * 10 + digit;
    number7/=10;
}
Console.WriteLine("Reversed number: " + reversed);
//                                **************************************************************
//Q8. Find prime numbers within a range
Console.Write("Input starting number of ranges: ");
int start = Convert.ToInt32(Console.ReadLine()) ;
Console.Write("Input ending number of range : ");
int end = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"prime number between {start} and {end}");
for (int i = Math.Max(2, start); i <= end; i++)
{
    bool isPrime = true;
    for (int j = 2; j <= i / j; j++)
    {
        if (i % j == 0)
        {
            isPrime = false;
            break;
        }
    }
    if (isPrime)
    {
        Console.WriteLine(i + " ");
    }
}
//                                **************************************************************
//Q9. Convert a decimal number to binary without using an array
Console.Write("Enter a number to convert: ");
int number9 = Convert.ToInt32(Console.ReadLine());
if (number9 < 0)
{
    Console.WriteLine("Please enter a non-negative number.");
}
else if (number9 == 0)
{
    Console.WriteLine("The Binary of 0 is 0.");
}
else
{
    int original = number9;
    string binary = "";
    while (number9 > 0)
    {
        int remainder = number9 % 2;
        binary = remainder + binary;
        number9 /= 2;
    }

    Console.WriteLine($"The Binary of {original} is {binary}.");
}
//                                **************************************************************
//Q10. Check whether three points lie on a single straight line
Console.Write("Enter x1: ");
double x1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter y1: ");
double y1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter x2: ");
double x2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter y2: ");
double y2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter x3: ");
double x3 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter y3: ");
double y3 = Convert.ToDouble(Console.ReadLine());
double area =(x1*(y2 - y3))+(x2 *(y3-y1))+(x3*(y1-y2));
if (Math.Abs(area) < 0.000001)
{
    Console.WriteLine("The points lie on a single straight line.");
}
else
{
    Console.WriteLine("The points do not lie on a single straight line.");
}
//                                **************************************************************
//Q11. Print an identity matrix using nested for loops
Console.Write("Enter the size of the matrix: ");
int n = Convert.ToInt32(Console.ReadLine());
if (n >= 0)
{
    for(int  i = 0; i < n; i++)
    {
        for(int j = 0; j < n; j++)
        {
            if(i== j)
            {
                Console.Write("1");
            }
            else
            {
                Console.Write("0");
            }
        }
        Console.WriteLine();
    }

}
else
{
    Console.WriteLine("Enter Positive number");
}



//                                **************************************************************



