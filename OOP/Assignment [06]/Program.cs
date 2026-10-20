using Microsoft.VisualBasic;
using System.Drawing;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;
class program
{
    public static void Main(string[] args)
    {
        #region Q1
        Point3D p = new Point3D(10, 10, 10);
        Console.WriteLine(p);
        Point3D p1 = ReadPoint("P1");
        Point3D p2 = ReadPoint("P2");
        Console.WriteLine(p1 == p2 ? "P1 and P2 are equal" : "P1 and P2 are different");
        Point3D[] points =
       {
            new Point3D(3, 4, 1),
            new Point3D(1, 8, 2),
            new Point3D(1, 2, 3),
            new Point3D(2, 5, 4)
        };
        Array.Sort(points, (a, b) =>
        {
            int result = a.X.CompareTo(b.X);
            if (result == 0)
            {
                result = a.Y.CompareTo(b.Y);
            }
            return result;

        }
        );
        Console.WriteLine("\nSorted points:");
        foreach (Point3D point in points)
            Console.WriteLine(point);
        Point3D clonedPoint = (Point3D)p1.Clone();
        Console.WriteLine($"\nCloned point: {clonedPoint}");
        static Point3D ReadPoint(string pointName)
        {
            int x = ReadCordinate($"{pointName} - Enter X:");
            int y = ReadCordinate($"{pointName} - Enter Y:");
            int z = ReadCordinate($"{pointName} - Enter Z:");
            return new Point3D(x, y, z);
        }
        static int ReadCordinate(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value)) { return value; }
                Console.WriteLine("Invalid input. Please enter an integer.");
            }
        }
        #endregion

        #region Q2
        Console.WriteLine(Maths.Add(10, 5));
        Console.WriteLine(Maths.Subtract(10, 5));
        Console.WriteLine(Maths.Multiply(10, 5));
        Console.WriteLine(Maths.Divide(15,5));
        #endregion

        #region Q3
        //Part 4: Integration
        //Write a program that:
        //Ask the user to input their type (Regular, Premium, or Guest).
        //Allows the user to input product details (price and quantity).
        //Calculates and displays the total discount and final price after applying the appropriate discount.
        Console.WriteLine("Enter user type (Regular, Premium, Guest):");
        string userType=Console.ReadLine().Trim().ToLower()??"";
        User? user = userType switch
        {
            "regular" => new RegularUser("Regular Customer "),
            "premium" => new PremiumUser("Premium Customer "),
            "guest" => new GuestUser("Guest Customer"),
            _ => null
        };
        if(user is null)
        {
            Console.WriteLine("Invalid user type.");
            return;
        }
        decimal price;
        while (true)
        {
            Console.WriteLine("Enter product price:");
            if (decimal.TryParse(Console.ReadLine(), out price) && price >= 0) { break; }            
            Console.WriteLine("Invalid price. Try again.");
        }

        int quantity;
        while (true)
        {
            Console.WriteLine("Enter quantity:");
            if (int.TryParse(Console.ReadLine(), out quantity) && quantity >= 0) { break; }
            Console.WriteLine("Invalid quantity. Try again.");
        }
        decimal subtotal = price * quantity;
        Discount discount = user.GetDiscount();
        decimal discountAmount=Math.Min(discount.CalculateDiscount(price, quantity),subtotal);
        decimal finalPrice = subtotal - discountAmount;
        Console.WriteLine($"\nUser: {user.Name}");
        Console.WriteLine($"Discount Type: {discount.Name}");
        Console.WriteLine($"Subtotal: {subtotal:F2}");
        Console.WriteLine($"Discount Amount: {discountAmount:F2}");
        Console.WriteLine($"Final Price: {finalPrice:F2}");
        #endregion

    }
    #region First Project:
    //Define 3D Point Class and the basic Constructors (use chaining in constructors).
    //Override the ToString Function to produce this output:
    //Point3D P = new Point3D(10, 10, 10);
    //Console.WriteLine(P.ToString());
    //Output: “Point Coordinates: (10, 10, 10)”.
    //Read from the User the Coordinates for 2 points P1, P2 (Check the input using try Pares, Parse, Convert).
    //Try to use ==
    //If(P1 == P2)   Does it work properly? 
    //Define an array of points and sort this array based on X &Y coordinates.
    //Implement ICloneable interface to be able to clone the object.
    class Point3D : ICloneable
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
        public Point3D() : this(0, 0, 0)
        {
        }
        public Point3D(int x, int y) : this(x, y, 0)
        {

        }
        public Point3D(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }
        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }
        public static bool operator ==(Point3D? a, Point3D? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null && b is null) return false;
            return a.X == b.X && a.Y == b.Y && a.Z == b.Z;
        }
        public static bool operator !=(Point3D? a, Point3D? b)
        {
            return !(a == b);
        }
        public override bool Equals(object? obj)
        {
            return obj is Point3D other && this == other;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }

        public object Clone()
        {
            return new Point3D(X, Y, Z);
        }
    }
}

#endregion


#region Second Project:
//Define Class Maths that has four methods:
//Add()
//Subtract()
//Multiply()
//Divide()
//Each of them takes two parameters. Call each method in Main ().
//NOTE : Modify the program so that you do not have to create an instance of class to call the four methods.
class Maths
{
    public static double Add(double a, double b)
    {
        return a + b;
    }
    public static double Subtract(double a, double b)
    {
        return a - b;
    }
    public static double Multiply(double a, double b)
    {
        return a * b;
    }
    public static double Divide(double a, double b) 
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Can not Divide by zero");
        }return a/ b;
    } 
}


#endregion


#region Third Project:
//You are tasked with designing a system for an e-commerce platform that calculates discounts for different types of users and products.
//This system should utilize abstraction and include the following parts:
//Part 1: Abstract Discount Class
//Create an abstract class Discount with:
//An abstract method CalculateDiscount(decimal price, int quantity) that returns the discount amount based on the original price and quantity.
//A Name property to store the type of discount.
abstract class Discount
{
    public string Name { get; set; }
    protected Discount(string name)
    {
        Name = name;
    }
    public abstract decimal CalculateDiscount(decimal price, int quantity);
}
//Part 2: Specific Discounts
//Implement the following concrete discount classes:
//PercentageDiscount:
//Accepts a percentage(e.g., 10 %).
//Formula: Discount Amount = Price×Quantity×(Percentage/100)
//FlatDiscount:
//Accepts a fixed amount to be deducted (e.g., $50).
//Formula: Discount Amount = Flat Amount×min(Quantity,1)
//BuyOneGetOneDiscount:
//Applies a 50 % discount if the quantity is greater than 1.
//Formula: Discount Amount = (Price / 2)×(Quantity÷2)
 class PercentageDiscount : Discount
{
    private decimal Percentage { get; }
    public PercentageDiscount(decimal percentage) : base("Percentage Discount")
    {
        Percentage = percentage;
    }
    public override decimal CalculateDiscount(decimal price, int quantity)
    {
        return price * quantity * (Percentage / 100m);
    }
}
class FlatDiscount :Discount
{
    private decimal Amount { get; }
    public FlatDiscount(decimal amount) :base("Flat Discount")
    {
        Amount = amount;
    }
    public override decimal CalculateDiscount(decimal price, int quantity)
    {
        return quantity > 0 ? Amount : 0m;
    }
}
class BuyOneGetOneDiscount : Discount
{
    public BuyOneGetOneDiscount() : base("Buy One Get One Discount")
    {
    }
    public override decimal CalculateDiscount(decimal price, int quantity)
    {
        if (quantity <= 1)
           return 0m;

        return (price / 2m) * (quantity / 2);
    }
}
//Part 3: Discount Applicability
//Create an abstract class User with:
//A Name property to store the user name.
//An abstract method GetDiscount() that returns a Discount object.
//Implement the following specific user types:
//RegularUser: Applies a PercentageDiscount of 5%.
//PremiumUser: Applies a FlatDiscount of $100.
//GuestUser: No discount is applied
abstract class User
{
    public string Name { get; }
    protected User(string name)
    {
        Name = name;
    }
    public abstract Discount GetDiscount();
}
class RegularUser : User
{
    public RegularUser(string name) : base(name) { }

    public override Discount GetDiscount()
    {
        return new PercentageDiscount(5);
    }
}
class PremiumUser : User
{
    public PremiumUser(string name) : base(name) { }
    public override Discount GetDiscount()
    {
        return new FlatDiscount(100);
    }
}
class GuestUser : User
{
    public GuestUser(string name) : base(name) { }

    public override Discount GetDiscount()
    {
        return new FlatDiscount(0);
    }
}



#endregion