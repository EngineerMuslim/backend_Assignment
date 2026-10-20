//Q1. Define a struct "Person" with properties "Name" and "Age". Create an array of three "Person" objects and
//populate it with data. Then,write a C# program to display the details of all the persons in the array.
person[] persons = new person[3];
persons[0] = new person {name= "sara",age= 12 };
persons[1] = new person { name = "aalaa", age = 15 };
persons[2] = new person { name = "soad", age = 13 };
foreach(person person in persons)
{
    Console.WriteLine($"{person.name} has :{person.age} age");
}


//Q2. Calculate the distance between two points C# program that takes two points as input from the user and
//calculates the distance between them.
Console.Write("Enter X for point 1: ");
double x1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter Y for point 1: ");
double y1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter X for point 2: ");
double x2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter Y for point 2: ");
double y2 = Convert.ToDouble(Console.ReadLine());
Point p1=new Point { x=x1,y=y1 };
Point p2 = new Point { x = x2, y = y2 };
double dx=p2.x-p1.x;
double dy=p2.y-p1.y;
double distance =Math.Sqrt(dx*dx+dy*dy);
Console.WriteLine($"Distance = {distance:F2}");


//Q3. Find the oldest person Write a C# program that takes details of 3 persons as input from the user and displays
//the name and age of the oldest person.

person[] people = new person[3];
for(int i = 0; i < people.Length; i++)
{
    Console.Write($"Enter name of person {i + 1}: ");
    string name = Console.ReadLine() ?? "";
    Console.Write($"Enter age of person {i + 1}: ");
    int age = Convert.ToInt32(Console.ReadLine());
    people[i] = new person
    {
        name = name, age=age
    };
}
person oldest = people[0];
for(int i = 1; i < people.Length; i++)
{
    if(people[i].age > oldest.age)
    {
        oldest = people[i];
    }
}
Console.WriteLine($"Oldest person: {oldest.name}");
Console.WriteLine($"Age: {oldest.age}");


//Q4. Create a struct named Rectangle that represents a rectangle with the following fields:
//width(type: double)
//height(type: double)
//Implement encapsulation by making the fields private and provide public properties access and modify these values. Ensure the following conditions are met:
//The width and height should not be negative. If a negative value is provided, the setter should not update the field and should instead print an error message.
//Implement a public read -only property Area that calculates and returns the area of the rectangle (Area = width * height).
//Implement a method DisplayInfo that prints the rectangle's dimensions and area.
//Write a program to demonstrate the usage of this struct by creating an instance, setting values via properties, and displaying the area.
Rectangle rectangle = new Rectangle();
rectangle.Width = 100;
rectangle.Height = 100;
rectangle.DisplayInfo();












// struct
struct person
{
    public string name { get; set; }
    public int age { get; set; }
}


struct Point
{
    public double x { get; set; }
  public  double y { get; set; }
}

struct Rectangle
{
    private double width;
    private double height;
    public double Width
    {
        get
        {
            return width;
        }
        set
        {
            if (value < 0) { Console.WriteLine("width can not be negative"); }
            else { width = value; }
        }
    }
    public double Height
    {
        get
        {
            return height;
        }
        set
        {
            if (value < 0) { Console.WriteLine("height can not be negative"); }
            else
            {
                height = value;
            }
        }

    }
    public double Area
    {
        get
        {
            return width * height;
        }
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Width: {Width}");
        Console.WriteLine($"Height: {Height}");
        Console.WriteLine($"Area: {Area}");
    }

}