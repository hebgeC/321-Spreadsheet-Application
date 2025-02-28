
using static System.Net.Mime.MediaTypeNames;
using SpreadsheetEngine;
using System.Runtime.CompilerServices;
/// <summary>
/// console app for interacting with expression tree class
/// </summary>
class Program
{
    static void Main()
    {
        string currentExpression = "A1-12-C1";
        // default expression tree
        ExpressionTree tree = new ExpressionTree(currentExpression);

        while (true)
        {
            Console.Write(
                "Variables are evaluated as 0 until set by user\n" +
                "Menu (current expression=" + "'" + currentExpression + "'" + ")\n" +
                "1 = Enter a new expression\n" +
                "2 = Set a variable value\n" +
                "3 = Evaluate tree\n" +
                "4 = Quit\n"
                );

            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":

                    Console.WriteLine("Enter new expression:");
                    currentExpression = Console.ReadLine();
                    ExpressionTree tree1 = new ExpressionTree(currentExpression);
                    tree = tree1;

                    break;

                case "2":

                    Console.WriteLine("Enter variable name:");
                    string variable = Console.ReadLine();

                    Console.WriteLine("Enter variable value:");
                    string value = Console.ReadLine();

                    if (double.TryParse(value, out double number))
                    {
                        tree.SetVariable(variable, number);
                    }

                    break;

                case "3":

                    double result = tree.Evaluate();
                    Console.WriteLine(result.ToString());

                    break;

                case "4":
                    return;
            }
        }
    }
}