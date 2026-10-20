
using System;

class Program
{
    static void Main()
    {
        Calculator calculator = new Calculator();
        Console.WriteLine(calculator.Add(4, 5));
        Console.WriteLine(calculator.Add(4, 5, 1));
        Console.WriteLine(calculator.Add(4.5, 5.5));

        Rectangle rectangle1 = new Rectangle();
        Rectangle rectangle2 = new Rectangle(10, 5);
        Rectangle rectangle3 = new Rectangle(5);


        ComplexNumber c1 = new ComplexNumber(3, 5);
        ComplexNumber c2 = new ComplexNumber(4, 5);
        Console.WriteLine(c1 + c2);
        Console.WriteLine(c1 - c2);


        Manager manager = new Manager();
        manager.Work();

        BaseClass obj1 = new DerivedClass1();
        BaseClass obj2 = new DerivedClass2();
        obj1.DisplayMessage();
        obj2.DisplayMessage();
        ((DerivedClass2)obj2).DisplayMessage();

        Duration d1 = new Duration(3, 10, 5);
        Console.WriteLine(d1);
        Duration D2 = new Duration(7800);
        Console.WriteLine(D2);
        Duration D3 = new Duration(666);
        Console.WriteLine(D3);
        D3 = d1 + D2;
        D3 = d1 + 7800;
        D3 = 666 + D3;
        D3 = ++d1;
        D3 = --D2;
        d1 = d1 - D2;
        Console.WriteLine(d1);

        if (d1 > D2)
            Console.WriteLine("D1 is greater");
        if (d1 <= D2)
            Console.WriteLine("D1 is less than or equal to D2");
        if (d1)
            Console.WriteLine("D1 is positive");
        DateTime obj = (DateTime)d1;
        Console.WriteLine(obj);





    }
}
#region Part01
//Q1) Write a class named Calculator that contains a method named Add. Overload the Add method to:
//Accept two integers and return their sum.
//Accept three integers and return their sum.
//Accept two doubles and return their sum.

class Calculator
{
    public  int Add(int x ,int y)
    {
        return x + y;
    }
    public  int Add(int x, int y,int z)
    {
        return x + y+z;
    }
    public  double Add(double x, double y)
    {
        return x + y;
    }
}


//Q2) Create a class named Rectangle with the following constructors:
//A parameterless constructor that sets the width and height to 0.
//A constructor that accepts width and height as integers.
//A constructor that accepts a single integer and sets both width and height to that value.

class Rectangle
{
    public double Width { get; }
    public double Height { get; }
    public Rectangle(){
        Width = 0;
        Height = 0;
    }
    public Rectangle(int width,int height)
    {
        Width= width;
        Height = height;
    }
    public Rectangle(int value)
    {
        Width= value;
        Height = value;
    }
}



//Q3) Define a class Complex Number that represents a complex number with real and imaginary parts.
//     *Note: Overload the +, - operator to add and subtract two complex numbers.	
class ComplexNumber
{
    public double Real { get; }
    public double Imaginary {  get; }

    public ComplexNumber(double real, double imaginary)
    {
        Real= real;
        Imaginary= imaginary;
    }
    public static ComplexNumber operator+(ComplexNumber a , ComplexNumber b){
        return new ComplexNumber( (a.Real + b.Real),(a.Imaginary+b.Imaginary));
    }
    public static ComplexNumber operator- (ComplexNumber a, ComplexNumber b) {
        return new ComplexNumber((a.Real - b.Real) , (a.Imaginary - b.Imaginary));
    }
    public override string ToString() {
        return $"{Real} + ({Imaginary})i";
    }
}


//Question 4)   
//a) Create a base class named Employee with method That Works as it prints    "Employee is  working".

//b) Create a derived class named Manager that overrides the Work method to print "Manager is managing". 
//    *Ensure that the Manager class also calls the Work method of the Employee class within its Overridden method.

class Employee
{
    public virtual void Work()
    {
        Console.WriteLine("Employee is  working");
    }
}
class Manager : Employee
{
    public override void Work() {
        base.Work();
        Console.WriteLine("Manager is managing");
    }
}

//Question 5)  
//a) Create a base class BaseClass with a virtual method DisplayMessage that prints  "Message from BaseClass".
class BaseClass
{
    public virtual void DisplayMessage() { Console.WriteLine("Message from BaseClass");
    }
}

//b) Create a derived class DerivedClass1 that overrides the DisplayMessage method using the override keyword.

class DerivedClass1 : BaseClass
{
    public override void DisplayMessage()
    {
        base.DisplayMessage();
        Console.WriteLine("Message from DerivedClass1");
    }
}



//C) Create another derived class DerivedClass2 that hides the DisplayMessage method using the new keyword.
class DerivedClass2:BaseClass
{
    public new void DisplayMessage() { Console.WriteLine("Message from DerivedClass2");
    }
}
// Then explain the difference between using override and new(using binding behavior)	
//override:use Dynamiv binding so the actual object determine overriden method run.
//new:hides inherited method refernce Compile time determine which method call
#endregion

#region Part02
//1-Define Class Duration To include Three Attributes Hours, Minutes and Seconds.
//2-Override All Systems. Object Members [To String(), Equals(),GetHashCode() ] .
//3-Define All Required Constructors to Produce this output:
//Duration D1 =new Duration (1,10,15);
//D1.ToString(); 
//Output: Hours: 1, Minutes :10, Seconds :15

//Duration D1 =new Duration (3600);
//D1.ToString(); 
//Output: Hours: 1, Minutes :0, Seconds :0

//Duration D2 =new Duration (7800);
//D2.ToString(); 
//Output: Hours: 2, Minutes :10, Seconds :0

//Duration D3 =new Duration (666);
//D3.ToString(); 
//Output: Minutes :11, Seconds :6

class Duration : IEquatable<Duration>
{
    public int Hours { get; }
    public int Minutes { get; }
    public int Seconds { get; }
    public Duration(int hours, int minutes, int seconds)
    {
        if (hours < 0 || minutes < 0 || seconds < 0)
            throw new ArgumentOutOfRangeException(
                "Duration components cannot be negative.");

        int total = checked(hours * 3600 + minutes * 60 + seconds);

        Hours = total / 3600;
        Minutes = (total % 3600) / 60;
        Seconds = total % 60;
    }
    public Duration(int totalSeconds)
    {
        if (totalSeconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalSeconds));
        }
        Hours = totalSeconds / 3600;
        Minutes = (totalSeconds % 3600) / 60;
        Seconds = totalSeconds % 60;
    }

    private int totalSeconds =>
        checked(Hours * 3600 + Minutes * 60 + Seconds);

    public override string ToString()
    {
        if (Hours > 0)
            return $"Hours: {Hours}, Minutes :{Minutes}, Seconds :{Seconds}";

        if (Minutes > 0)
            return $"Minutes :{Minutes}, Seconds :{Seconds}";

        return $"Seconds :{Seconds}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Duration other && Equals(other);
    }

    public bool Equals(Duration? other)
    {
        return other is not null && totalSeconds == other.totalSeconds;
    }
    public override int GetHashCode()
    {
        return totalSeconds.GetHashCode();
    }




    //4 - Implement All required Operators overloading to enable this Code:
    //D3 = D1 + D2
    //D3 = D1 + 7800
    //D3 = 666 + D3
    //D3 = ++D1(Increase One Minute)
    //D3 = --D2(Decrease One Minute)
    //D1 = D1 - D2
    //If(D1 > D2)
    //If(D1 <= D2)
    //If(D1)
    //DateTime Obj = (DateTime)D1
    private static Duration FromTotalSecond(int totalSeconds)
    {
        return new Duration(totalSeconds);
    }
    public static Duration operator +(Duration a, Duration b)
    {
        return FromTotalSecond(checked(a.totalSeconds + b.totalSeconds));
    }
    public static Duration operator -(Duration a, Duration b)
    {
        return FromTotalSecond(checked(a.totalSeconds - b.totalSeconds));
    }
    public static Duration operator +(Duration a ,int seconds)
    {
        return FromTotalSecond(checked(a.totalSeconds + seconds));
    }
    public static Duration operator +(int seconds, Duration d)
    {
        return d + seconds;
    }
    public static Duration operator ++(Duration d)
    {
        return FromTotalSecond(d.totalSeconds+60);
    }

    public static Duration operator --(Duration d)
    {
        return FromTotalSecond(checked(d.totalSeconds - 60));
    }
    public static bool operator >(Duration a, Duration b)
    {
        return a.totalSeconds > b.totalSeconds;
    }

    public static bool operator <(Duration a, Duration b)
    {
        return a.totalSeconds < b.totalSeconds;
    }

    public static bool operator >=(Duration a, Duration b)
    {
        return a.totalSeconds >= b.totalSeconds;
    }

    public static bool operator <=(Duration a, Duration b)
    {
        return a.totalSeconds <= b.totalSeconds;
    }
    public static bool operator true(Duration d)
    {
        return d is not null && d.totalSeconds > 0;
    }

    public static bool operator false(Duration d)
    {
        return d is null || d.totalSeconds == 0;
    }
    public static explicit operator DateTime(Duration d)
    {
        return DateTime.MinValue.AddSeconds(d.totalSeconds);
    }
}

#endregion