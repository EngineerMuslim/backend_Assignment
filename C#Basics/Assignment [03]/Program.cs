        //Q1. Find the sum of all elements of an array
        using System.Diagnostics.CodeAnalysis;
        Console.WriteLine("Enter the size of array");
        int size = Convert.ToInt32(Console.ReadLine());
        int[] arr = new int[size];
        int sum = 0;
        for (int ii = 0; ii < size; ii++)
        {
            Console.Write($"Enter element {ii}: ");
            arr[ii] = Convert.ToInt32(Console.ReadLine());
            sum += arr[ii];
        }
        Console.WriteLine("Sum = " + sum);
      //Q2. Merge two arrays sorted in ascending order
        int[] arr1 = { 1, 3, 5, 7 };
        int[] arr2 = { 2, 4, 6, 8 };
        int[] merged = new int[arr1.Length + arr2.Length];
        int i = 0, j = 0, k = 0;
        while (i < arr1.Length && j < arr2.Length)
        {
            if (arr1[i] <= arr2[j])
            {
                merged[k] = arr1[i];
                i++;
            }
            else
            {
                merged[k] = arr2[j];
                j++;
            }
            k++;
        }
        while (i < arr1.Length)
        {
            merged[k] = arr1[i];
            k++;
            i++;
        }
        while (j < arr2.Length)
        {
            merged[k] = arr2[j];
            k++;
            j++;
        }
        Console.WriteLine(string.Join(",", merged));
        //Q3. Count the frequency of each element
        int[] arr3 = { 1, 2, 2, 3, 1, 2, 4 };
        bool[] visited = new bool[arr3.Length];
        int count = 1;
        for (int v = 0; v < arr3.Length; v++)
        {
            if (visited[v])
            {
                continue;
            }
            for (int vv = v + 1; vv < arr3.Length; vv++)
            {
                if (arr3[v] == arr3[vv])
                {
                    count++;
                    visited[vv] = true;
                }
            }
            Console.WriteLine($"{arr3[v]} appears : {count}");
        }
        //Q4. Find the maximum and minimum elements
        int[] arr4 = { 8, 3, 12, 1, 9 };
        int max = arr4[0];
        int min = arr4[0];
        for (int f = 1; f < arr4.Length; f++)
        {
            if (arr4[f] > max)
            {
                max = arr4[f];
            }
            if (arr4[i] < min)
                min = arr4[i];
        }
        Console.WriteLine("Maximum = " + max);
        Console.WriteLine("Minimum = " + min);
//Q5.Find the second largest element

int[] arr5 = { 10, 5, 8, 10, 7 };
int largest = int.MinValue;
int secondLargest = int.MinValue;
bool foundSecond = false;
foreach (int numb in arr5)
{
    if (numb > largest)
    {
        secondLargest = largest;
        largest = numb;
        foundSecond = true;
    }
    else if (numb < largest &&
             (!foundSecond || numb > secondLargest))
    {
        secondLargest = numb;
        foundSecond = true;
    }
}

if (foundSecond)
    Console.WriteLine("Second largest = " + secondLargest);
else
    Console.WriteLine("No second distinct largest element.");

//Q6–Q7. Find the longest distance between two equal cells
Console.Write("Enter the size of the array: ");
int n = Convert.ToInt32(Console.ReadLine());
int[] arr6 = new int[n];
for (int i6 = 0; i6 < n; i6++)
{
    Console.Write($"Enter element {i6}: ");
    arr6[i6] = Convert.ToInt32(Console.ReadLine());
}
int maxDistance = -1;
for (int i7 = 0; i7 < n; i7++)
{
    for (int j7 = i7 + 1; j7 < n; j7++)
    {
        if (arr6[i7] == arr6[j7])
        {
            int distance = j7 - i7 - 1;
            if (distance > maxDistance)
                maxDistance = distance;
        }
    }
}
Console.WriteLine("Longest distance = " + maxDistance);
//Q8. Reverse the order of words
Console.Write("Enter a sentence: ");
string text = Console.ReadLine() ?? "";
string[] words = text.Split(' ',
StringSplitOptions.RemoveEmptyEntries
);

Array.Reverse(words);
Console.WriteLine(string.Join(" ", words));
//Q9. Copy a multidimensional array into another array
Console.Write("Enter number of rows: ");
        int rows = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter number of columns: ");
        int cols = Convert.ToInt32(Console.ReadLine());
        int[,] first = new int[rows, cols];
        int[,] second = new int[rows, cols];
        for (int i9 = 0; i9 < rows; i9++)
        {
            for (int j9 = 0; j9 < cols; j9++)
            {
                Console.Write($"Enter element [{i9},{j9}]: ");
                first[i9, j9] = Convert.ToInt32(Console.ReadLine());
            }
        }
        for (int i9 = 0; i9 < rows; i9++)
        {
            for (int j9 = 0; j9 < cols; j9++)
            {
                second[i9, j9] = first[i9, j9];
            }
        }
        Console.WriteLine("Second array:");
        for (int i9 = 0; i9 < rows; i9++)
        {
            for (int j9 = 0; j9 < cols; j9++)
            {
                Console.Write(second[i9, j9] + "\t");
            }

            Console.WriteLine();
        }
        //Q10. Print a one-dimensional array in reverse order
        int[] arr10 = { 1, 2, 3, 4, 5 };

        for (int i10 = arr.Length - 1; i10 >= 0; i10--)
        {
            Console.Write(arr10[i10] + " ");
        }

        //Q1. Passing value types by value vs. by reference
        static void ChangeByValue(int x)
        {
            x = 10;
        }
        static void ChangeByreference(ref int x)
        {
            x = 10;
        }
        int number = 100;
        ChangeByValue(number);
        Console.WriteLine(number);
        ChangeByreference(ref number);
        Console.WriteLine(number);

//Q2. Passing reference types by value vs. by reference

static void ChangeName(Person p)
{
p.name = "sara";
}

static void ReplaceName(ref Person p)
{
p = new Person
{
name = "reem"
};
}

Person p1 = new Person { name = "soad" };
ChangeName(p1);
Console.WriteLine(p1.name); // sara
ReplaceName(ref p1);
Console.WriteLine(p1.name); // reem


//Q3. Function that returns the sum and subtraction of two numbers
int x = 10, y = 5;
Calculate(x, y, out int resultSum, out int resultSub);
Console.WriteLine(resultSum);
Console.WriteLine(resultSub);

static void Calculate(int x, int y, out int sumResult, out int subResult)
{
    sumResult = x + y;
    subResult = x - y;
}

//Q4. Sum of the individual digits of a number
static int sumDigits(int x)
{
    x = Math.Abs(x);
    int sum = 0;
    while(x > 0)
    {
        int digit = x % 10;
        sum+= digit;
        x /= 10;
    }return sum;
}
Console.Write("Enter a number: ");
int num = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"the sum of {num} is {sumDigits(num)}");


//Q5. Create a function named IsPrime
static bool isPrime(int number)
{
    if (number < 2)
    {
        return false;
    }
    for(int i=2; i <= number/i; i++)
    {
        if (number % i == 0)
        {
            return false;
        }
    }return true;
}
Console.Write("Enter an integer: ");
int numbe = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(isPrime(numbe));

//Q6. MinMaxArray using reference parameters
static void MinMaxArray(int[] arr, out int min, out int max)
{
    min = arr[0];
    max = arr[0];
    for (int i = 1; i < arr.Length; i++)
    {
        if (arr[i] < min)
            min = arr[i];
        if (arr[i] > max)
            max = arr[i];
    }
}

int[] numbers = { 7, 2, 9, 4, 1 };
MinMaxArray(numbers, out int minimum, out int maximum);
Console.WriteLine("Minimum = " + minimum);
Console.WriteLine("Maximum = " + maximum);

//Q7. Iterative factorial function
static long Factorial (int number)
{
    if(number< 0)
    {
        throw new ArgumentException("number must be non nigative");
    }
    long result =1;
    for(int i=2; i <= number; i++)
    {
        result *= i;
    }
    return result;
}
Console.Write("Enter a number: ");
int number1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Factorial = " + Factorial(number1));

//Q8. ChangeChar
static string ChangeChar(string s,int position , char newChar)
{
    if (position < 0 || position >= s.Length)
    {
        throw new ArgumentOutOfRangeException(nameof(position));
    }
    char[] chars=s.ToCharArray();
    chars[position] = newChar;
    return new string (chars);
}
Console.Write("Enter a string: ");
string txt = Console.ReadLine() ?? "";
Console.Write("Enter position: ");
int position = Convert.ToInt32(Console.ReadLine());
Console.Write("Enter new character: ");
char newChar = Convert.ToChar(Console.ReadLine());
Console.WriteLine(ChangeChar(txt, position, newChar));

//class Person
class Person
{
    public string name = "";
}




