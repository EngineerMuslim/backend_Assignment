//Q1.Write a program that allows the user to enter a number then print it.
//Answer:
using System.Security.Principal;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.Write("Enter A Number :");
int number = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("The Number is :"+number);
//                            **************************************************
//Q2.Write a C# program that converts a string to an integer, but the string contains non-numeric characters.
//Mention what will happen.

//string Str = "hussein19";
//int num= Convert.ToInt32(Str);
//Console.WriteLine(num); //program will throw a FormatException because the string contains non-numeric characters.
//                            **************************************************
//Q3.Write a C# program that performs a simple arithmetic operation with floating-point numbers.
//Mention what will happen.
double num1 = 10.5;
double num2 = 6.5;
double result = num1 + num2;
Console.WriteLine("Result = " + result); // program will add the two floating-point numbers and print the result.                     
//                            **************************************************                         
//Q4. Write a C# program that extracts a substring from a given string.
string text = "Happy Day";
string result4 = text.Substring(0, 5);
Console.WriteLine("Result is "+ result4);
//                            **************************************************
//Q5.Assigning one value type variable to another, modifying the value of one variable, 
// and mentioning what will happen.
int x = 5;
int y = x;
y = 10;
Console.WriteLine("x :"+x);//Modifying y does not affect x.
Console.WriteLine("y :"+y);//the value is copied , Value types store their own values

//                            **************************************************
//Q6. Assigning one reference type variable to another, modifying the object through one variable,
//and mentioning what will happen.
int[] arr1 = { 1, 2, 3 };
int[] arr2 = arr1;
arr2[2] = 4;
Console.WriteLine("arr1[2] :" + arr1[2]);
Console.WriteLine("arr2[2] :" + arr2[2]);//both variables refer to the same array ,Reference type variables store references to objects
//                            **************************************************
//Q7. Take two string variables and print them as one variable.
string firstName = "Hussein";
string lastName = "Ibrahim";
//string fullName =firstName +" "+ lastName;
string fullName = $"{firstName} {lastName}";
Console.WriteLine(fullName);
//                            **************************************************
//Q8. Calculate simple interest.
//Formula: Interest = (principal * rate * time) / 100
Console.Write("Enter principal rate :");
double principal = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter rate :");
double rate = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter time :");
double time = Convert.ToDouble(Console.ReadLine());
double interest=(principal*rate*time) /100;
Console.Write("Simple Interest = " + interest);
//                            **************************************************
//Q9. Calculate Body Mass Index (BMI).
//Formula: BMI = Weight / (Height * Height)
Console.Write("Enter weight in kilograms: ");
double weight = Convert.ToDouble(Console.ReadLine());
Console.Write("Enter height in meters: ");
double height = Convert.ToDouble(Console.ReadLine());
double bmi = weight / (height * height);
Console.WriteLine("BMI = " + bmi);
//                            **************************************************
//Q10. Use the ternary operator to check the temperature.
//-Below 10 degrees: Just Cold
//-Above 30 degrees: Just Hot
//-Otherwise: Just Good
Console.Write("Enter temperature :");
double temperature=Convert.ToDouble(Console.ReadLine());
string result10 = temperature < 10 ? "Just Cold" : temperature > 30 ? "Just Hot" : " Just Good";
Console.WriteLine(result10);
//                            **************************************************
//Q11. Take a date from the user and display it in various formats using string interpolation.
Console.Write("enter a day : ");
int day=Convert.ToInt32(Console.ReadLine());
Console.Write("enter a month : ");
int month = Convert.ToInt32(Console.ReadLine());
Console.Write("enter a year : ");
int year = Convert.ToInt32(Console.ReadLine());
//by using concatnation
Console.WriteLine("Today's date:"+ day + " / " + month + " / " + year);
Console.WriteLine("Today's date:" + day + " - " + month + " - " + year);
// by using string interpolation
Console.WriteLine($"Today's date:{day} / {month} / {year}");
Console.WriteLine($"Today's date:{day} - {month} - {year}");
Console.WriteLine($"Today's date: {day}, {month}, {year}");
//                            **************************************************
//Q12. Print Yes if a number is divisible by both 3 and 4; otherwise, print No.
Console.Write("Enter a number: ");
int num = Convert.ToInt32(Console.ReadLine());
if (num % 3 == 0 && num% 4 == 0)
{
    Console.WriteLine("Yes");
}
else
{
    Console.WriteLine("No");
}
//                            **************************************************
//Q13. Print negative if the integer is negative; otherwise, print positive.
Console.Write("Enter an integer: ");
int numb = Convert.ToInt32(Console.ReadLine());
if (numb < 0)
{
    Console.WriteLine("negative");
}
else
{
    Console.WriteLine("positive");
}
//                            **************************************************
//Q14.Take three integers and print the maximum and minimum elements.
Console.Write("Enter the first number: ");
int a = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter the second number: ");
int b = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter the third number: ");
int c = Convert.ToInt32(Console.ReadLine());
int max=Math.Max(a,(Math.Max(b,c)));
int min = Math.Min(a, (Math.Min(b, c)));
Console.WriteLine("Max element = " + max);
Console.WriteLine("Min element = " + min);
//                            **************************************************
//Q15. Check whether an integer is even or odd.
Console.Write("Enter an integer: ");
int number1 = Convert.ToInt32(Console.ReadLine());
if (number1 % 2 == 0)
{
    Console.WriteLine("Even");
}
else
{
    Console.WriteLine("Odd");
}
//                            **************************************************
//Q16. Check whether a character is a vowel or a consonant.
Console.Write("enter a charachter :");
char charachter=Convert.ToChar(Console.ReadLine());
charachter = char.ToLower(charachter);
if (charachter == 'i' || charachter == 'o' ||
    charachter == 'e' || charachter == 'a' ||
    charachter == 'u') 
{
    Console.WriteLine("Vowel");
}
else
{
    Console.WriteLine("Consonant");
}
//                            **************************************************
//Q17. Input a month number and print the number of days in that month.
Console.Write("Month Number: ");
int mnth = Convert.ToInt32(Console.ReadLine());
//if (mnth == 1 || mnth == 3 || mnth == 5 ||
//    mnth == 7 || mnth == 8 || mnth == 10 ||
//    mnth == 12)
//{
//    Console.WriteLine("Days in Month: 31");
//}
//else if (mnth == 4 || mnth == 6 ||
//         mnth == 9 || mnth == 11)
//{
//    Console.WriteLine("Days in Month: 30");
//}
//else if (mnth == 2)
//{
//    Console.WriteLine("Days in Month: 28");
//}
//else
//{
//    Console.WriteLine("Invalid month number");
//}
// by using switch 
int days;
switch (mnth)
{
    case 1:
    case 3:
    case 5:
    case 7:
    case 8:
    case 10:
    case 12: days = 31;
        break;
    case 4:
    case 6:
    case 9:
    case 11: days = 30;
        break;
    case 2:days = 28;
        break;
    default: 
        Console.WriteLine("Invalid Month");
        return;
}
Console.WriteLine("Days in Month: " + days);


//                            **************************************************




