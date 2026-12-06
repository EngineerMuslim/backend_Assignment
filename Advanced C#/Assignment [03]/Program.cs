using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

class program {

    #region Part1
    #region Q1
    //Define A Method To Take A String And Return Count Of Uppercase Characters in it. 
    public static int GetCountOfUppercaseCharacters(string input)
    {
        int count = 0;
        if (!string.IsNullOrEmpty(input))
        {
            foreach (char c in input)
            {
                if (char.IsUpper(c))
                {
                    count++;
                }
            }

        }
        return count;
    }
    public static int GetCountofLowerCase(string input) 
    { 
        int count = 0;
        if(!string.IsNullOrEmpty(input))
        {
            foreach (char c in input)
            {
                if (char.IsLower(c))
                {
                    count++;
                }
            }
        }
        return count;
    }


    #endregion

    #region Q2
    //Define A Method To Take an array Of Int and Sort it Using Bubble Sort Algorithm
    //Define A Method To Take an array Of Int and Sort it Using Bubble Sort Algorithm In Descending Order
    //Refactor Your Code To Make Bubble Sort() Method Accept An Array Of Any Type
    public  static void BubbleSort(int[] arr)
    {
        for(int i=0; i < arr.Length - 1; i++)
        {
            for(int j = 0; j < arr.Length - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }
    static void BubbleSortDescending(int[] arr)
    {
        for (int i= 0; i < arr.Length-1; i++)
        {
            for(int j = 0; j < arr.Length - i - 1; j++)
            {
                if(arr[j] < arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }
    delegate bool ComparebetweenTwoNumbers<T>(T a, T b);
    static void BubbleSort<T>(T[]arr, ComparebetweenTwoNumbers<T> compare)
    {
        for(int i=0;i<arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - i - 1; j++)
            {
                if (compare(arr[j], arr[j + 1]))
                {
                    T temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }
    #endregion

    #region Q3
    //Define A Method To Take an List of Int and Return List With Filtered Numbers 
    //    Get Odd Numbers
    //    Get Even Numbers
    //Get Numbers Divisible by 7
    //Get Numbers Divisible By 10
    //Refactor Your Code To Make Method Accept A List Of Any Type
    //    Get String With Length Less Than 4
    //Get String With Length More Than 4
    delegate bool Filter<T>(T item);
    static List<T>FilterdList<T>(List<T> list, Filter<T> filter)
    {
        List<T> filteredList = new List<T>();
        foreach (T item in list)
        {
            if (filter(item))
            {
                filteredList.Add(item);
            }
        }
        return filteredList;
    }


    #endregion



    #endregion
    public static void Main(string[] args)
    {
        #region Test part1
        #region Q1
        Func<string, int>? StringFunc;
        StringFunc=program.GetCountOfUppercaseCharacters;
        StringFunc += program.GetCountofLowerCase;
        Console.WriteLine(StringFunc.Invoke("Hello World"));
        #endregion

        #region Q2
        int[] arr = { 5, 2, 8, 1, 4 };
        Console.WriteLine("Assending order :");
        program.BubbleSort(arr);
        Console.WriteLine(string.Join(", ", arr));
        int[] arr2 = { 5, 2, 8, 1, 4 };
        Console.WriteLine("Descending order :");
      program.BubbleSortDescending(arr2);
        Console.WriteLine(string.Join(", ", arr2));
        int[] arr3 = { 5, 2, 8, 1, 4 };
        program.BubbleSort(arr3, (x, y) => x > y);
        Console.WriteLine(string.Join(", ", arr3));
        #endregion

        #region Q3
    List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        // Get odd numbers
        List<int> oddNumber = program.FilterdList(numbers, n => (n % 2 != 0));
        Console.WriteLine("Odd numbers: " + string.Join(", ", oddNumber));
        // Get even numbers
        List<int> evenNumbers = program.FilterdList(numbers, n => (n % 2 == 0));
        Console.WriteLine("Even numbers: " + string.Join(", ", evenNumbers));
        // Get numbers divisible by 7
        List<int> divisibleBy7 = program.FilterdList(numbers, n => (n % 7 == 0));
        Console.WriteLine("Numbers divisible by 7: " + string.Join(", ", divisibleBy7));
        // Get numbers divisible by 10
        List<int> divisibleBy10 = program.FilterdList(numbers, n => (n % 10 == 0));
        Console.WriteLine("Numbers divisible by 10: " + string.Join(", ", divisibleBy10));
        // Get strings with length less than 4
        List<string> strings = new List<string> { "cat", "dog", "elephant", "giraffe", "hippopotamus" };
        List<string> shortStrings = program.FilterdList(strings, s => s.Length < 4);
        Console.WriteLine("Strings with length less than 4: " + string.Join(", ", shortStrings));
        // Get strings with length more than 4
        List<string> longStrings = program.FilterdList(strings, s => s.Length > 4);
        Console.WriteLine("Strings with length more than 4: " + string.Join(", ", longStrings));

        #endregion

        #endregion
    }
}