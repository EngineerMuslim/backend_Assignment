using System.Collections;

class program
{
    #region Q2
    //You are given an ArrayList containing a sequence of elements. try to reverse 
    //    the order of elements in the ArrayList in-place(in the same arrayList) without
    //    using the built-in Reverse.Implement a function that takes the ArrayList as 
    //    input and modifies it to have the reversed order of elements.
    static void ReverseArrayList(ArrayList list)
    {
        int left = 0;
        int right = list.Count - 1;
        while(left < right)
        {
            object? temp = list[left];
            list[left] = list[right];
            list[right] = temp;
            left++;
            right--;
        }
    }

    #endregion

    #region Q3
    //You are given a list of integers. Your task is to find and return a new list 
    //    containing only the even numbers from the given list.
    static List<int> GetEvenNumbers(List<int> numbers)
    {
        List<int> evenNumbers = new List<int>();
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                evenNumbers.Add(number);
            }
        }
        return evenNumbers;
    }

    #endregion

    #region Q5
    //Given a string, find the first non-repeated character in it and return its index.
    //    If there is no such character, return 
    //Hint: you can use dictionary
    static int FirstUniqueChar(string s)
    {
        Dictionary<char,int>charcount= new Dictionary<char, int>();
        foreach(char c in s)
        {
            if (charcount.ContainsKey(c))
            {
                charcount[c]++;
            }
            else
            {
                charcount[c] = 1;
            }
        }
        for(int i = 0; i < s.Length; i++)
        {
            if(charcount[s[i]] == 1)
            {
                return i;
            }
        }
        return -1;
    }


    #endregion
    static void Main(string[] args)
    {
        // Test Range<T> class
        Range<int> intRange = new Range<int>(1, 10);
        Console.WriteLine(intRange.IsInRange(5));
        Console.WriteLine(intRange.Length()); 
        Range<double> doubleRange = new Range<double>(1.5, 5.5);
        Console.WriteLine(doubleRange.IsInRange(3.0)); 
        Console.WriteLine(doubleRange.Length());

        // Test ReverseArrayList method
        ArrayList list = new ArrayList() { 1, 2, 3, 4, 5 };
        ReverseArrayList(list);
        foreach (var item in list)
        {
            Console.Write(item + " ");
        }

        // Test GetEvenNumbers method
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        List<int> evenNumbers = GetEvenNumbers(numbers);
        Console.WriteLine("\nEven numbers:");
        foreach (int number in evenNumbers)
        {
            Console.Write(number + " ");
        }

        // Test FixedSizeList<T> class
        FixedSizeList<int> numbeers = new FixedSizeList<int>(3);
        numbeers.Add(10);
        numbeers.Add(20);
        numbeers.Add(30);
        Console.WriteLine(numbeers.Get(1));


        // Test FirstUniqueChar method
        string testString = "abrar";
        Console.WriteLine(FirstUniqueChar(testString));
        Console.WriteLine(FirstUniqueChar("aabbcc"));
    }
}



#region Q1
//Create a generic Range<T> class that represents a range of values from a minimum 
//    value to a maximum value. 
//The range should support basic operations such as checking if a value is within 
//    the range and determining the length of the range.
//Requirements:
//Create a generic class named Range<T> where T represents the type of values.
//Implement a constructor that takes the minimum and maximum values to define the range.
//Implement a method IsInRange(T value) that returns true if the given  value is 
//    within the range, otherwise false.
//Implement a method Length() that returns the length of the range (the difference 
//    between the maximum and minimum values).
//Note: You can assume that the type T used in the Range<T> class implements the 
//    IComparable<T> interface to allow for comparisons.
class Range<T> where T : IComparable<T>
{
    public T Min;
    public T Max;
    public Range(T min, T max)
    {
        if (min.CompareTo(max) > 0)
        {
            throw new ArgumentException("Minimum value cannot be greater than maximum value.");
        }
        Min = min;
        Max = max;
    }
    public bool IsInRange(T value)
    {
        return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
    }
    public double Length()
    {
     
        return (dynamic) Max -( dynamic) Min;
    }
}


#endregion

#region Q4
//implement a custom list called FixedSizeList<T> with a predetermined capacity. 
//    This list should not allow more elements than its capacity and should 
//    provide clear messages if one tries to exceed it or access invalid indices.
//Requirements:
//Create a generic class named FixedSizeList<T>.
//Implement a constructor that takes the fixed capacity of the list as a parameter.
//Implement an Add method that adds an element to the list, but throws an exception 
//if the list is already full.
//Implement a Get method that retrieves an element at a specific index in the list 
//but throws an exception for invalid indices.
class FixedSizeList<T>
{
    private readonly List<T> items = new List<T>();
    private readonly int Capacity;
    public FixedSizeList(int capacity)
    {
        if (capacity <0)
        {
            throw new ArgumentException("Capacity must be greater than zero.");
        }
        Capacity = capacity;
    }
    public void Add(T item)
    {
        if (items.Count >= Capacity)
        {
            throw new InvalidOperationException("List is full. Cannot add more elements.");
        }
        items.Add(item);
    }
    public T Get(int index)
    {
        if (index < 0 || index >= items.Count)
        {
            throw new IndexOutOfRangeException("Invalid index.");
        }
        return items[index];
    }
}

#endregion
