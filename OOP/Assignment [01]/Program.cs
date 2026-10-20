//Q1. Create an Enum called WeekDays  with the days of the week (Monday to Sunday) as its members. Then,
//write a C# program that prints out all the days of the week using this Enum.

WeekDays[] days = (WeekDays[])Enum.GetValues(typeof(WeekDays));
foreach (var day in days)
{
    Console.WriteLine(day);
}

//Q2. Create an Enum called Season Write a C# program that takes a season name as input from the user and displays
//the corresponding month range for that season. Note range for seasons ( spring march to may ,
//summer June to August , autumn September to November , winter December to February)

Console.Write("Enter a season: ");
string input = Console.ReadLine() ?? "";
if(Enum.TryParse(input,true, out Season season)&& (Enum.IsDefined(typeof(Season), season))) { 
  switch (season)
    {
        case Season.Spring:
            Console.WriteLine("March to May");
            break;
        case Season.Summer:
            Console.WriteLine("June To Augest");
            break;
        case Season.Autumn:
            Console.WriteLine("September to November");
            break;
        case Season.Winter:
            Console.WriteLine("December to February");
            break;
    }
}



//Q3. Permissions: Read, Write, Delete, Execute Create Variable from previous Enum to Add and Remove Permission
//from variable, check if specific Permission existed inside variable

Permissions userPermission =Permissions.Read|Permissions.Write;
userPermission |= Permissions.Delete;
if((Permissions.Read & userPermission)==Permissions.Read)
{
    Console.WriteLine("Read permission exists.");
}
userPermission &= ~Permissions.Delete;
Console.WriteLine(userPermission);

//Q4. Create an Enum called Colors Write a C# program that takes a color name as input from the user and displays a
//message indicating whether the input color is a primary color or not.

Console.Write("Enter a color: ");
string colorInput = Console.ReadLine() ?? "";
if(Enum.TryParse(colorInput,true,out Colors color) && Enum.IsDefined(typeof(Colors), color))
{
    Console.WriteLine($"{color} is a primary color.");
}
else
{
    Console.WriteLine("This is not a primary color.");
}

enum WeekDays
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}

enum Season
{
    Spring, 
    Summer, 
    Autumn, 
    Winter
}

[Flags]
enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2,
    Delete = 4,
    Execute = 8
}

enum Colors
{
    Red, Green, Blue
}