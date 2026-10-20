//1. Design and implement a Class for the employees in a company:
using System;
using System.Globalization;
//Notes:
//- Employees are identified by an ID, Name, security level, salary, hire date and Gender.
//- We need to restrict the Gender field to be only M or F [Male or Female] 
//- Assign the following security privileges to the employee
//(guest, Developer, secretary and DBA) in a form of Enum.
//- We want to provide the Employee Class to represent Employee data in a string Form
//(override ToString ()), display employee salary in a currency format. [Use String.Format() Function].
//2.Develop a Class to represent the Hiring Date Data:
//- Consisting of fields to hold the day, month and Years.
//3.Create an array of Employees with size three a DBA, Guest and the third one is security officer who have
//full permissions. (Employee [] EmpArr;)
//Notes:
//- Implement All the Necessary Member Functions on the Class (Getters, Setters)
//- Define all the Necessary Constructors for the Class
//- Allow NO RUNTIME errors if the user inputs any data
//- Write down all the necessary Properties (Instead of setters and getters)1.
//Design and implement a Class for the employees in a company:

Employee[] EmpArr = new Employee[3];
EmpArr[0] = ReadEmployee(SecurityLevel.DBA);
EmpArr[1]= ReadEmployee(SecurityLevel.Guest);
EmpArr[2]= ReadEmployee(SecurityLevel.SecurityOfficer);
foreach (var emp in EmpArr)
{
    Console.WriteLine(emp);
}

static Employee ReadEmployee(SecurityLevel level)
{
    Console.WriteLine($"\nEnter data for {level}");
    int id;
    while (true)
    {
        Console.Write("ID :");
        if (int.TryParse(Console.ReadLine(), out id) && id > 0)
        {
            break;
        }
        Console.WriteLine("Enter Valid Id");
    }
    Console.Write("Name :");
    string NAme = Console.ReadLine() ?? "";
    if (string.IsNullOrWhiteSpace(NAme))
    {
        Console.Write("Name cannot be empty. Enter name: ");
        NAme = Console.ReadLine() ?? "";
    }
    decimal Salary;
    while (true)
    {
        Console.Write("Salay :");
        if (decimal.TryParse(Console.ReadLine(), out Salary) && Salary >= 0)
        {
            break;
        }
        Console.WriteLine("Enter a valid non-negative salary.");
    }

    char Gender;
    while (true)
    {
        Console.Write("Gender (M/F): ");
        string input = Console.ReadLine() ?? "";
        if (input.Length == 1)
        {
            char value = char.ToUpperInvariant(input[0]);
            if (value == 'M' ||value == 'F')
            {
                Gender = value;
                break;
            }
            Console.WriteLine("Gender must be M or F.");
        }
    }
    DateTime date;
    while (true)
    {
        Console.Write("Hire date (dd/MM/yyyy): ");
        string input = Console.ReadLine() ?? "";
        if (DateTime.TryParseExact(input, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
        {
            break;
        }
        Console.WriteLine("Enter a valid date, e.g. 17/10/2026.");
    }
    HiringDate hiringDate = new HiringDate(date.Day, date.Month, date.Year);
    return new Employee(id, NAme, level, Salary, hiringDate, Gender);
}
class HiringDate
{
    public int Day { get; }
    public int Month { get; }
    public int Year { get; }
    public HiringDate(int day, int month, int year)
    {
        DateTime date=new DateTime(year, month, day);
        Day=date.Day;
        Month= date.Month;
        Year= date.Year;
    }
}
enum SecurityLevel
{
    Guest, Developer, secretary , DBA , SecurityOfficer
}
[Flags]
enum Permissions
{
    None=0,
    Read=1,
    Write=2,
    Delet=4,
    Execute=8,
    FullPermissions=Read|Write|Delet |Execute
}
class Employee
{
    public int Id { get; }
    public string Name { get; }
    public SecurityLevel SecurityLevel { get; }
    public decimal Salary { get; }
    public HiringDate DireDate { get; }
    public char Gender { get; }
    public Permissions EmployeePermission { get; }

    public Employee(int id, string name, SecurityLevel securityLevel, decimal salary, HiringDate direDate, char gender)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is Required");
        }
        if (salary < 0) { throw new ArgumentOutOfRangeException(nameof(salary)); }
        if (gender != 'M' && gender != 'F')
        {
            throw new ArgumentException("Gender must be Male Or Female");
        }
        Id = id;
        Name = name;
        SecurityLevel = securityLevel;
        Salary = salary;
        DireDate = direDate;
        Gender = gender;

        EmployeePermission = SecurityLevel switch { 
            SecurityLevel.SecurityOfficer => Permissions.FullPermissions ,
            SecurityLevel.DBA=> Permissions.FullPermissions,
            _ =>Permissions.None
        
        };

    }

    public override string ToString()
    {
        return string.Format("Id :{0} \n Name :{1} \n Security Level :{2} \n Salary :{3:c} \n Direction :{4} \n Gender :{5} \n Permissions: {6}", 
            Id,
            Name,
            SecurityLevel,
            Salary,
            DireDate,
            Gender,
            EmployeePermission
            );
    } }
    
