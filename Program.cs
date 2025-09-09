// Create a function that finds the index of a given item in the array
// Examples
// Search([1, 5, 3], 5) ➞ 1
// Search([9, 8, 3], 3) ➞ 2
// Search([1, 2, 3], 4) ➞ -1
// Notes If the item is not present, return -1.

using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(Search(new int[] { 1, 5, 3 }, 5));  // ➞ 1
        Console.WriteLine(Search(new int[] { 9, 8, 3 }, 3));  // ➞ 2
        Console.WriteLine(Search(new int[] { 1, 2, 3 }, 4));  // ➞ -1
    }

    static int Search(int[] arr, int item)
    {
        int index = 0;
        foreach (int num in arr)
        {
            if (num == item)
                return index;  // found index
            index++;
        }
        return -1; // not found
    }
}