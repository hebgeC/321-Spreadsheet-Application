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
    using static SpreadsheetEngine.ExpressionTree;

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
            this.root = this.Construct(expression);
        }

        /// <summary>
        /// Parses given expression into expression tree.
        /// </summary>
        /// <returns>root node of expression tree.</returns>
        private Node Construct(string expression)
        {
            List<string> postfixExpression = new List<string>(this.ConvertToPostfix(expression));
            string[] operators = { "+", "-", "*", "/" };
            Stack<Node> stack = new Stack<Node>();
            VariableNode tempVariableNode;
            ConstantNode tempConstantNode;
            OperatorNode tempOperatorNode;
            bool isConstant;

            // parse the list for variables
            foreach (string term in postfixExpression)
            {
                isConstant = double.TryParse(term, out double number);
                // if term isnt an operator and isnt a constant
                if (!operators.Contains(term) && !isConstant)
                {
                    // remember, variables = 0 until set by the user
                    this.variables.Add(term, 0);

                    // create variable node
                    tempVariableNode = new VariableNode(term);
                    stack.Push(tempVariableNode);
                }

                // not an operator, and we know its not a variable if it reaches this point
                else if (isConstant)
                {
                    tempConstantNode = new ConstantNode(number);

                    stack.Push(tempConstantNode);
                }

                // its an operator
                else
                {
                    tempOperatorNode = new OperatorNode(term);

                    tempOperatorNode.Left = stack.Pop();
                    tempOperatorNode.Right = stack.Pop();

                    stack.Push(tempOperatorNode);
                }
            }

            return stack.Pop();
        }

        /// <summary>
        /// Converts a given expression to postfix notation.
        /// </summary>
        /// <param name="expression">given infix expression.</param>
        /// <returns>list of each expression term and operator in postfix order.</returns>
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
                    else
                    {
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

        /// <summary>
        /// returns the priority level of a given operator.
        /// </summary>
        /// <param name="operator1">operator.</param>
        /// <returns>priority level.</returns>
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
        /// <returns>evaluated value of expression tree.</returns>
        public double Evaluate()
        {
            return this.Evaluate(this.root);
        }

        /// <summary>
        /// recursive function to evaluate tree.
        /// </summary>
        /// <param name="root">root node of evaluation tree.</param>
        /// <returns>evaluated value of tree.</returns>
        private double Evaluate(Node root)
        {
            // the node is a constant node
            if (root is ConstantNode constantNode) // pattern matching! shoutout to those poor souls in 355 who had to learn Haskell.
            {
                return constantNode.Value;
            }

            // the node is a varaible node
            if (root is VariableNode variableNode)
            {
                return this.variables[variableNode.Name];
            }

            // the node is an operator node
            if (root is OperatorNode operatorNode)
            {
                // but which one?
                switch (operatorNode.Operator)
                {
                    case "+":
                        return this.Evaluate(operatorNode.Left) + this.Evaluate(operatorNode.Right);
                    case "-":
                        return this.Evaluate(operatorNode.Left) - this.Evaluate(operatorNode.Right);
                    case "*":
                        return this.Evaluate(operatorNode.Left) * this.Evaluate(operatorNode.Right);
                    case "/":
                        return this.Evaluate(operatorNode.Left) / this.Evaluate(operatorNode.Right);
                    default: // if it is not any of the operators that we support, throw an exception:
                        throw new NotSupportedException(
                            "Operator " + operatorNode.Operator.ToString() + " not supported.");
                }
            }

            throw new NotSupportedException();
        }

        protected internal abstract class Node
        {
        }

        protected class ConstantNode : Node
        {
            public ConstantNode(double value)
            {
                this.Value = value;
            }

            public double Value { get; set; }
        }

        protected class VariableNode : Node
        {
            public VariableNode(string name)
            {
                this.Name = name;
            }

            public string? Name { get; set; }
        }

        protected internal class OperatorNode : Node
        {
            public OperatorNode(string c)
            {
                this.Operator = c;
                this.Left = this.Right = null;
            }

            public string? Operator { get; set; }

            public Node? Left { get; set; }

            public Node? Right { get; set; }
        }
    }
}
