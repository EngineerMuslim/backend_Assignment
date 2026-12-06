
using System.Collections;
using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;
class program
{
    #region Q2
    //2.Given a number N and an array of N numbers. Determine if it's palindrome or not.
    //Ex:
    //Input:
    //5
    //1 3 2 3 1
    //Output:
    //YES
static bool IsPalindrome(int[] arr)
    {
        int left = 0;
        int right = arr.Length - 1;
        while (left < right)
        {
            if (arr[left] != arr[right])
            {
                return false;
            }
            left++;
            right--;
        }
        return true;
    }

    #endregion

    #region Q3
    //3.Given a Queue, implement a function to reverse the elements of a queue using a stack.
    static void ReverseQueue(Queue<int> queue)
    {
        Stack<int> stack = new Stack<int>();

        while (queue.Count > 0)
        {
            stack.Push(queue.Dequeue());
        }

        while (stack.Count > 0)
        {
            queue.Enqueue(stack.Pop());
        }
    }

    #endregion

    #region Q4
    //    4. Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.
    //Ex:
    //Input: [()] { }
    //Output: Balanced
    static bool isBalanced(string str)
    {
        Stack<char> stack = new Stack<char>();

        foreach (char c in str)
        {
            if (c == '(' || c == '{' || c == '[')
            {
                stack.Push(c);
            }
            else if (c == ')' || c == '}' || c == ']')
            {
                if (stack.Count == 0)
                    return false;

                char top = stack.Pop();

                if ((c == ')' && top != '(') ||
                    (c == '}' && top != '{') ||
                    (c == ']' && top != '['))
                {
                    return false;
                }
            }
        }

        return stack.Count == 0;
    }

    #endregion

    #region Q5
    //5.Given an array, implement a function to remove duplicate elements from an array.
    static int[] RemoveDuplicates(int[] arr)
    {
        HashSet<int> set = new HashSet<int>();
        List<int> result = new List<int>();
        foreach (int num in arr)
        {
            if (set.Add(num))
            {
                result.Add(num);
            }
        }
        return result.ToArray();
    }

    #endregion

    #region Q6
    //6.Given an array list , implement a function to remove all odd numbers from it.
    static void RemoveOddNumbers(ArrayList list)
    {
       for(int i= list.Count-1;i>=0; i--)
        {
            if ((int)list[i]!% 2 != 0)
            {
                list.RemoveAt(i);
            }
        }
    }

    #endregion

    #region Q8
    //8.Create a function that pushes a series of integers onto a stack. Then, search 
    //    for a target integer in the stack. If the target is found, print a message 
    //    indicating that the target was found and how many elements were checked
    //    before finding the target (“Target was found successfully and the count = 5”). If the target is not found, print a message indicating that the target was not found(“Target was not found”).
    //Note : take the target as input from the user
    static void SearchInStack(Stack<int> stack, int target)
    {
        int count = 0;
        foreach (int num in stack)
        {
            count++;
            if (num == target)
            {
                Console.WriteLine($"Target was found successfully and the count = {count}");
                return;
            }
        }
        Console.WriteLine("Target was not found");
    }
    #endregion

    #region Q9
    //9. Given two arrays, find their intersection. Each element in the result
    //should appear as many times as it shows in both arrays.
    //Ex : 
    //Input :
    //Size Of Both Arrays : 5 , 3
    //Array 01 : [1,2,3,4,4] 
    //Array 02 : [10,4,4]
    //Output : 
    //[4,4]
    //9. Given two arrays, find their intersection. Each element in the result
    //should appear as many times as it shows in both arrays.
    //Ex : 
    //Input :
    //Size Of Both Arrays : 5 , 3
    //Array 01 : [1,2,3,4,4] 
    //Array 02 : [10,4,4]
    //Output : 
    //[4,4]
    static List<int> FindIntersection(int[] arr1, int[] arr2)
    {
        Dictionary<int, int> dict = new Dictionary<int, int>();
        List<int> result = new List<int>();
        foreach (int num in arr1)
        {
            if (dict.ContainsKey(num))
            {
                dict[num]++;
            }
            else
            {
                dict[num] = 1;
            }
        }
        foreach (int num in arr2)
        {
            if (dict.ContainsKey(num) && dict[num] > 0)
            {
                result.Add(num);
                dict[num]--;
            }
        }
        return result;
    }
    #endregion

    #region Q10
    //10.Given an ArrayList of integers and a target sum, find if there is a contiguous
    //    sub list that sums up to the target.
    //Ex : 
    //Input:
    //ArrayList: [1, 2, 3, 7, 5]
    //target sum : 12
    //Output:
    //contiguous sub list: [2, 3, 7]
    static ArrayList? FindContiguousSublist(ArrayList list, int targetSum)
    {
        int sum = 0;
        int start = 0;

        for (int end = 0; end < list.Count; end++)
        {
            sum += (int)list[end]!;

            while (sum > targetSum && start <= end)
            {
                sum -= (int)list[start]!;
                start++;
            }

            if (sum == targetSum)
            {
                ArrayList sublist = new ArrayList();

                for (int i = start; i <= end; i++)
                {
                    sublist.Add(list[i]);
                }

                return sublist;
            }
        }

        return null;
    }
    #endregion

    #region Q11
    //11.Given a queue reverse first K elements of a queue, keeping the remaining 
    //    elements in the same order 
    //Ex : 
    //Input:
    //queue: [1, 2, 3, 4, 5]
    //K = 3
    //Output:
    //Result: [3, 2, 1, 4, 5]
    static void ReverseFirstKElements(Queue<int> queue, int k)
    {
        if (k > queue.Count || k < 0)
        {
            throw new ArgumentException("Invalid value of K");
        }
        Stack<int> stack = new Stack<int>();
        for (int i = 0; i < k; i++)
        {
            stack.Push(queue.Dequeue());
        }
        while (stack.Count > 0)
        {
            queue.Enqueue(stack.Pop());
        }
        int size = queue.Count;
        for (int i = 0; i < size - k; i++)
        {
            queue.Enqueue(queue.Dequeue());
        }
    }

    #endregion
    static void Main(string[] args)
    {
        #region Q1
        //1.Given an array  consists of  numbers with size N and number of queries,
        //    in each query you will be given an integer X, and you should print how many 
        //    numbers in array that is greater than  X.
        //Ex:
        //Input:
        //Size Of Array: 3
        //  No.Of Queries : 3
        //  Array: 11 5 3
        //  Query 01 :  1
        //  Query 02 :  5
        //  Query 03 : 13
        //Output:
        //Query 01 : 3       //11,5,3
        //          Query 02 : 1       //11
        //  Query 03 : 0
        Console.WriteLine("Enter the size of the array:");
        int N = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the number of queries:");
        int Q = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the array elements:");
        int[] arr = new int[N];
        for (int i = 0; i < N; i++)
        {
            arr[i] = Convert.ToInt32(Console.ReadLine()!);
        }
        for(int i = 0; i < Q; i++)
        {
            Console.WriteLine($"Enter query {i + 1}:");
            int X = Convert.ToInt32(Console.ReadLine()!);
            int count = 0;
            for (int j = 0; j < N; j++)
            {
                if (arr[j] > X)
                {
                    count++;
                }
            }
            Console.WriteLine($"Query {i + 1}: {count}");
        }
        #endregion

        #region Q2
        int n = Convert.ToInt32(Console.ReadLine());
        int[] arr1 = new int[n];
        for (int i = 0; i < n; i++)
        {
            arr1[i] = Convert.ToInt32(Console.ReadLine());
        }
        Console.WriteLine(IsPalindrome(arr1)? "YES" : "NO");
        #endregion

        #region Q3
        Queue<int> queue = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
        ReverseQueue(queue);
        Console.WriteLine(string.Join(",",queue));
        #endregion

        #region Q4
string input = Console.ReadLine();
        Console.WriteLine(isBalanced(input) ? "Balanced" : "Not Balanced");

        #endregion

        #region Q5
        int[]arr5= { 1, 2, 3, 4, 4, 5, 5, 6 };
        int[] uniqueElements = RemoveDuplicates(arr5);
        Console.WriteLine("Array with duplicates removed:");
        Console.WriteLine(string.Join(",", uniqueElements));

        #endregion

        #region Q6
        ArrayList list = new ArrayList { 1, 2, 3, 4, 5, 6 };
        RemoveOddNumbers(list);
        Console.WriteLine("Array with odd numbers removed:");
        Console.WriteLine(string.Join(",", list));

        #endregion


        #region Q7
        //7.Implement a queue that can hold different data types. 
        //And insert the following data:
        //queue.Enqueue(1)
        //queue.Enqueue(“Apple”)
        //queue.Enqueue(5.28)
        Queue<object>queue7=new Queue<object>();
        queue7.Enqueue(1);
        queue7.Enqueue("Apple");
        queue7.Enqueue(5.28);
        foreach (var item in queue7)
        {
            Console.WriteLine(item);
        }


        #endregion


        #region Q8
    Stack<int> stack8 = new Stack<int>();
        stack8.Push(1);
        stack8.Push(2);
        stack8.Push(3);
        stack8.Push(4);
        stack8.Push(1);
        Console.WriteLine("Enter the target integer to search in the stack:");
        int target = Convert.ToInt32(Console.ReadLine());
        SearchInStack(stack8, target);
        #endregion

        #region Q9
      int[] arr9_1 = { 1, 2, 3, 4, 4 };
        int[] arr9_2 = { 10, 4, 4 };
        Console.WriteLine("Intersection of the two arrays:");
        Console.WriteLine(string.Join(",", FindIntersection(arr9_1, arr9_2)));

        #endregion

        #region Q10
        ArrayList list10 = new ArrayList { 1, 2, 3, 7, 5 };
        int targetSum = 12;
        Console.WriteLine("Contiguous sub list that sums up to the target:");
        ArrayList result10 = FindContiguousSublist(list10, targetSum);
        if (result10 != null)
        {
            Console.WriteLine(string.Join(",", result10));
        }
        else
        {
            Console.WriteLine("No contiguous sub list found.");
        }

        #endregion

        #region Q11
Queue<int> queue11 = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
        int k = 3;
        Console.WriteLine("Original queue:");
        Console.WriteLine(string.Join(",", queue11));
        ReverseFirstKElements(queue11, k);
        Console.WriteLine("Queue after reversing first {0} elements:", k);
        Console.WriteLine(string.Join(",", queue11));

        #endregion
    }
}