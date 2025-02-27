// <copyright file="ExpressionTree.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Constructs expression tree to evaluate given expression.
    /// </summary>
    internal class ExpressionTree
    {
        private Dictionary<string, double> variables = []; // this notation '[]' is the same as 'new Dictionary<string, double>()'

        private Node root;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpressionTree"/> class.
        /// Build expression tree from given expression.
        /// </summary>
        /// <param name="expression">expression to build tree from.</param>
        public ExpressionTree(string expression)
        {
            //this.root = this.Construct(expression);
        }

        /// <summary>
        /// Parses given expression into expression tree.
        /// </summary>
        /// <returns>root node of expression tree.</returns>
        //private Node Construct(string expression)
        //{
        //    char[] operators = { '+', '-', '*', '/' };

        //    char[] currentTerm = Array.Empty<char>();

        //    foreach (char character in expression.ToCharArray())
        //    {
        //    //    // check to see if we've hit an operator
        //    //    if (operators.Contains(character))
        //    //    {
        //    //        // found operator, create operator node
        //    //        OperatorNode operatorNode = new OperatorNode(character);

        //    //        if (this.root == null)
        //    //        {
        //    //            this.root = operatorNode;
        //    //        }
        //    //        else
        //    //        {

        //    //        }

        //    //    }

        //    //    currentTerm.Append(character); // collect the current term

        //    //}
        //    return Node temp = new Node();
        //}


        private List<string> ConvertToPostfix(string expression)
        {
            char[] operators = { '+', '-', '*', '/' };

            Stack<char> stack = new Stack<char>();

            StringBuilder currentTerm = new StringBuilder();

            // array containg expression in postfix notation. each constant, variable, and operator is treated as a string.
            List<string> postfix = new List<string>();

            foreach (char character in expression.ToCharArray())
            {
                // check for operator
                if (operators.Contains(character))
                {
                    // push operator onto stack if the stack is empty
                    if (stack.Count == 0)
                    {
                        stack.Push(character);
                    }
                    else if (this.PriorityLevel(stack.Peek()) > this.PriorityLevel(character))
                    {
                        // incoming operator has lower priority that top stack operator
                        // need to pop stack until top operator has less priority or the stack is empty
                        while (stack.Count != 0)
                        {
                            if (this.PriorityLevel(stack.Peek()) < this.PriorityLevel(character))
                            {
                                // append the operator to the resulting postfix expression
                                postfix.Append(stack.Pop().ToString());
                            }
                        }

                        // now we can put the incoming operator on the stack
                        stack.Push(character);
                    }

                    // add the current term to the resulting postfix expression
                    postfix.Add(currentTerm.ToString());

                    // need to empty this so that we can record the next term.
                    currentTerm.Clear();
                }

                // constant or variable
                else
                {
                    currentTerm.Append(character);
                }
                expression = expression.Remove(0, 1);
            }

            // reached the end of the expression. pop remaining operators from stack
            if (expression.Length == 0)
            {
                postfix.Add(currentTerm.ToString());

                while (stack.Count > 0)
                {
                    postfix.Add(stack.Pop().ToString());
                }
            }

            return postfix;
        }

        private int PriorityLevel(char operator1)
        {
            if (operator1 == '+' || operator1 == '-')
            {
                return 1;
            }
            else if (operator1 == '*' || operator1 == '/')
            {
                return 2;
            }
            else
            {
                return 0;
            }
        }


        /// <summary>
        /// Sets the specified variable within the ExpressionTree variables dictionary.
        /// </summary>
        /// <param name="variableName">variable name to set.</param>
        /// <param name="variableValue">variable value to set.</param>
        public void SetVariable(string variableName, double variableValue)
        {
            this.variables[variableName] = variableValue;
        }

        /// <summary>
        /// evaluates the expression to a double value.
        /// </summary>
        /// <returns>evaluated value of expression.</returns>
        public double Evaluate()
        {
            throw new NotImplementedException();
        }


        private abstract class Node
        {
        }

        private class ConstantNode : Node
        {
            public double Value { get; set; }
        }

        private class VariableNode : Node
        {
            public string? Name { get; set; }
        }

        private class OperatorNode : Node
        {
            public OperatorNode(char c)
            {
                this.Operator = c;
                this.Left = this.Right = null;
            }

            public char Operator { get; set; }

            public Node? Left { get; set; }

            public Node? Right { get; set; }
        }
    }
}
