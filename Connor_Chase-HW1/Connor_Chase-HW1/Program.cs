using Connor_Chase_HW1;
using System;


internal class Program
{
    static string[] getInput()
    {
        Console.WriteLine("Please enter string of numbers [0-100] on a single line. Add a space after each number:");
        String input = Console.ReadLine();

        string[] splitStrings = input.Split(' '); // array of string to hold each split string
        return splitStrings;
    }

    static int minLevels(int treeCount)
    {
        return 1 + (int)Math.Floor(Math.Log2(treeCount)); // +1 to account for root
    }

    static void Main()
    {
        string[] inputs = getInput();

        MyBST bst = new MyBST();
        
        foreach (String s in inputs)
        {
            if (!string.IsNullOrEmpty(s))
            {
                bst.insert(int.Parse(s));
            }
        }
        Console.WriteLine("Tree printed in order:");
        bst.printInOrder();

        Console.WriteLine("Number of items: " + bst.count());
        Console.WriteLine("Number of levels: " + bst.levels());
        Console.WriteLine("Theroretical minimum levels: " + minLevels(bst.count()));
    }
}
 
