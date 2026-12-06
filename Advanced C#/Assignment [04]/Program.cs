
using System;
using System.Collections;
using System.Collections.Generic;
class Program
{
    #region Q1
    //Given an array of integers, count the frequency of each element using a hash table.
    static void CountFrequency(int[] numbers)
    {
        Hashtable frequencyTable = new Hashtable();
        foreach (int number in numbers)
        {
            if (frequencyTable.ContainsKey(number))
            {
                frequencyTable[number] = (int)frequencyTable[number] + 1;
            }
            else
            {
                frequencyTable[number] = 1;
            }
        }

        foreach (DictionaryEntry entry in frequencyTable)
        {
            Console.WriteLine($"Element: {entry.Key}, Frequency: {entry.Value}");
        }
    }

    #endregion

    #region Q2
    //You have a hashtable where its values are integers, find the key associated with the highest value.
static void findKeyWithHighestValue(Hashtable items)
    {
        if(items.Count == 0)
        {
            Console.WriteLine("The hashtable is empty.");
            return;
        }
        int maxValue = int.MinValue;
        object maxKey = null;
        foreach(DictionaryEntry item in items)
        {
           int currentValue = (int)item.Value;
            if(currentValue > maxValue)
            {
                maxValue = currentValue;
                maxKey = item.Key;
            }

        }
        Console.WriteLine($"Key with the highest value: {maxKey}, Value: {maxValue}");
    }
    #endregion

    #region Q3
    //You have a hashtable , the  user will enter targetValue find all keys that associated with a specific targetValue
//    Note : if the targetValue not found print(“Key not found”)
//Ex:
//Input : 
//{ "key1", "apple" }, { "key2", "banana" }, { "key3", "apple" }
//apple
//Output:
//key1
//key3
static void findKeysWithTargetValue(Hashtable items, object targetValue)
    {
        bool found = false;
        foreach (DictionaryEntry item in items)
        {
            if (item.Value.Equals(targetValue))
            {
                Console.WriteLine($"Key: {item.Key}");
                found = true;
            }
        }
        if (!found)
        {
            Console.WriteLine("Key not found");
        }
    }
    #endregion

    #region Q4
    //Given an array of strings, group anagrams together.
    static void groupAnagrams(string[] words)
    {
   Dictionary<string, List<string>> group = new Dictionary<string, List<string>>();
        foreach (string word in words)
        {
            char[] chars = word.ToCharArray();
            Array.Sort(chars);
            string key = new string(chars);
            if(group.ContainsKey(key))
            {
                group[key].Add(word);
            }
            else
            {
                group[key] = new List<string> { word };
            }
        }
        foreach(var item in group)
        {
            Console.WriteLine(string.Join(", ", item.Value));
        }
    }
    #endregion

    #region Q5
    //Given an array of integers, check if the array contains any duplicates.
    static bool ConatainsDuplication(int[] numbers)
    {
        HashSet<int> items=new HashSet<int>();
        foreach (var number in numbers)
        {
            if (items.Contains(number))
            {
                return true;
            }
            items.Add(number);
        }
        return false;
    }
    #endregion

    #region Q6
    //Implement a SortedDictionary that stores student IDs (int) and their names (string).
    //Perform operations like adding, removing, and retrieving student names.
    static void ManageStudents()
    {
        SortedDictionary<int,string>students=new SortedDictionary<int, string>();
        students.Add(101, "Alice");
        students.Add(102, "Bob");
        students.Add(103, "Charlie");
        students.Add(104, "David");
        int searchId = 102;
        if(students.ContainsKey(searchId))
        {
            Console.WriteLine($"Student ID: {searchId}, Name: {students[searchId]}");
        }
        else
        {
            Console.WriteLine($"Student ID: {searchId} not found.");
        }
        students.Remove(103);
        Console.WriteLine("Students after removal:");
        foreach (KeyValuePair<int, string> student in students)
        {
            Console.WriteLine($"Student ID: {student.Key}, Name: {student.Value}");
        }
    }
    #endregion

    #region Q7
    //Create an employee directory where employee IDs (int) are keys and
    //employee names (string) are values. Use a SortedList to manage and
    //retrieve employees in order of their IDs.
    static void ManageEmployeeDirectory()
    {
        SortedList<int, string> employeeDirectory = new SortedList<int, string>();
        employeeDirectory.Add(1001, "John");
        employeeDirectory.Add(1003, "Alice");
        employeeDirectory.Add(1002, "Bob");
        int searchId = 1002;
        if (employeeDirectory.ContainsKey(searchId))
        {
            Console.WriteLine($"Employee ID: {searchId}, Name: {employeeDirectory[searchId]}");
        }
        else
        {
            Console.WriteLine($"Employee ID: {searchId} not found.");
        }
        employeeDirectory.Remove(1003);
        Console.WriteLine("Employee Directory:");
        foreach (KeyValuePair<int, string> employee in employeeDirectory)
        {
            Console.WriteLine($"Employee ID: {employee.Key}, Name: {employee.Value}");
        }
    }
    #endregion

    #region Q8
    //Given an array of integers from 1 to N with some numbers missing,
    //find the missing numbers.
    static void FindMissingNumbers(int[] numbers, int number)
    {
        HashSet<int> employeeSet = new HashSet<int>();
        foreach (int n in numbers)
        {
            employeeSet.Add(n);
        }
        Console.WriteLine($"Missing employee IDs:");
        for (int i = 1; i <= number; i++)
        {
            if (!employeeSet.Contains(i))
            {
                Console.WriteLine(i);
            }
        }
    }

    #endregion

    #region Q9
    //You  have a list of integers with possible duplicates,
    //create a HashSet that contains only unique values.
    static HashSet<int> CreateUniqueHashSet(List<int> numbers)
    {
        HashSet<int> uniqueNumbers = new HashSet<int>(numbers);
      
        return uniqueNumbers;
    }
    #endregion

    #region Q10
    //You have a hashtable with unique values,
    //create a new hashtable where the keys and values are swapped.
    static Hashtable SwapKeysAndValues(Hashtable original)
    {
        Hashtable swappedTable = new Hashtable();
        foreach (DictionaryEntry item in original)
        {
            swappedTable.Add(item.Value, item.Key);
        }
        return swappedTable;
    }
    #endregion
   
    #region Q11
    //Find the union of two sets, returning the unique elements from both sets.
    static HashSet<int> FindUnionOfSets(HashSet<int>set1, HashSet<int> set2)
    {
        HashSet<int> unionSet = new HashSet<int>(set1);
       foreach(int number in set2)
        {
            unionSet.Add(number);
        }
        return unionSet;
    }
    #endregion

    #region Q12
    //You have a dictionary with string keys, the user will enter targetChar ,
    //count how many keys start with this targetChar.
//    Ex:
//Input : 
//{“apple”,1},
//{“animal”,2},
//{“airport”,3}
//a
//Output:
//3
static int CountKeysStartingWithChar(Dictionary<string,int>dictionary,char targetChar)
    {
        int count = 0;
        foreach (KeyValuePair<string,int> item in dictionary)
        {
            if(item.Key.StartsWith(targetChar.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                count++;
            }
        }
        return count;
    }
    #endregion

    #region Q13
    //You have a sorted set , the user will enter an integer target, find all elements that are greater than target and add them in the list.
static List<int> FindElementsGreaterThanTarget(SortedSet<int> sortedSet, int target)
    {
        List<int> result = new List<int>();
        foreach (int number in sortedSet)
        {
            if (number > target)
            {
                result.Add(number);
            }
        }
        return result;
    }
    #endregion

    #region Q14
    //You have a sorted list with integer values,
    //find all the keys associated with even values.
    static List<int> FindKeysWithEvenValues(SortedList<int, int> sortedList)
    {
        List<int> keysWithEvenValues = new List<int>();
        foreach (KeyValuePair<int, int> item in sortedList)
        {
            if (item.Value % 2 == 0)
            {
                keysWithEvenValues.Add(item.Key);
            }
        }
        return keysWithEvenValues;
    }
    #endregion

    static void Main(string[] args)
    {
        #region Test Q1 - Count Frequency

        int[] numbers = { 5, 5, 5, 2, 2, 8 };
        CountFrequency(numbers);

        #endregion

        #region Test Q2 - Find Key With Highest Value

        Hashtable items = new Hashtable();
        items.Add("apple", 10);
        items.Add("banana", 20);
        items.Add("orange", 15);

        findKeyWithHighestValue(items);

        #endregion

        #region Test Q3 - Find Keys With Target Value

        Hashtable items2 = new Hashtable();
        items2.Add("key1", "apple");
        items2.Add("key2", "banana");
        items2.Add("key3", "apple");

        findKeysWithTargetValue(items2, "apple");

        #endregion

        #region Test Q4 - Group Anagrams

        string[] words = { "eat", "tea", "tan", "ate", "nat", "bat" };

        groupAnagrams(words);

        #endregion

        #region Test Q5 - Check Duplicates

        int[] numbers2 = { 1, 2, 3, 4, 5, 1 };

        bool hasDuplicates = ConatainsDuplication(numbers2);

        Console.WriteLine($"Array contains duplicates: {hasDuplicates}");

        #endregion

        #region Test Q6 - Manage Students

        ManageStudents();

        #endregion

        #region Test Q7 - Manage Employee Directory

        ManageEmployeeDirectory();

        #endregion

        #region Test Q8 - Find Missing Numbers

        int[] employeeIds = { 1, 2, 4, 5, 7 };

        FindMissingNumbers(employeeIds, 10);

        #endregion

        #region Test Q9 - Create Unique HashSet

        List<int> numbersList = new List<int> { 1, 2, 3, 2, 4, 5, 3 };

        HashSet<int> uniqueNumbers = CreateUniqueHashSet(numbersList);

        Console.WriteLine("Unique Numbers:");

        foreach (int number in uniqueNumbers)
        {
            Console.WriteLine(number);
        }

        #endregion

        #region Test Q10 - Swap Keys And Values

        Hashtable fruits = new Hashtable();
        fruits.Add("apple", 1);
        fruits.Add("banana", 2);
        fruits.Add("orange", 3);

        Hashtable swappedFruits = SwapKeysAndValues(fruits);

        Console.WriteLine("Swapped Fruits:");

        foreach (DictionaryEntry item in swappedFruits)
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }

        #endregion

        #region Test Q11 - Find Union Of Sets

        HashSet<int> set1 = new HashSet<int> { 1, 2, 3, 4 };
        HashSet<int> set2 = new HashSet<int> { 3, 4, 5, 6 };

        HashSet<int> unionSet = FindUnionOfSets(set1, set2);

        Console.WriteLine("Union of Sets:");

        foreach (int number in unionSet)
        {
            Console.WriteLine(number);
        }

        #endregion

        #region Test Q12 - Count Keys Starting With Character

        Dictionary<string, int> dictionary = new Dictionary<string, int>();

        dictionary.Add("apple", 1);
        dictionary.Add("animal", 2);
        dictionary.Add("airport", 3);

        Console.WriteLine(
            $"Count of keys starting with 'a': {CountKeysStartingWithChar(dictionary, 'a')}"
        );

        #endregion

        #region Test Q13 - Find Elements Greater Than Target

        SortedSet<int> sortedSet = new SortedSet<int> { 1, 2, 3, 4, 5 };

        List<int> greaterElements = FindElementsGreaterThanTarget(sortedSet, 3);

        Console.WriteLine("Elements greater than 3:");

        foreach (int number in greaterElements)
        {
            Console.WriteLine(number);
        }

        #endregion

        #region Test Q14 - Find Keys With Even Values

        SortedList<int, int> sortedList = new SortedList<int, int>();

        sortedList.Add(1, 2);
        sortedList.Add(2, 3);
        sortedList.Add(3, 4);
        sortedList.Add(4, 5);
        sortedList.Add(5, 6);

        List<int> keysWithEvenValues = FindKeysWithEvenValues(sortedList);

        Console.WriteLine("Keys with even values:");

        foreach (int key in keysWithEvenValues)
        {
            Console.WriteLine(key);
        }

        #endregion
    }


}
