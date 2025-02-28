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
    public class ExpressionTree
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
        /// Sets the specified variable within the ExpressionTree variables dictionary.
        /// </summary>
        /// <param name="variableName">variable name to set.</param>
        /// <param name="variableValue">variable value to set.</param>
        public void SetVariable(string variableName, double variableValue)
        {
            if (this.variables.ContainsKey(variableName))
            {
                this.variables[variableName] = variableValue;
            }
            else
            {
                throw new Exception("Variable doesnt exist");
            }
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
            List<string> postfixExpression = new List<string>();

            foreach (char character in expression)
            {
                if (operators.Contains(character))
                {
                    // add the current term to the resulting postfixExpression expresssion.
                    if (currentTerm.Length > 0)
                    {
                        postfixExpression.Add(currentTerm.ToString());
                        currentTerm.Clear();
                    }

                    // pop operators from the stack if the incoming operator has a lower priority than the operator on top of the stack
                    while (stack.Count > 0 && this.PriorityLevel(stack.Peek()) >= this.PriorityLevel(character))
                    {
                        postfixExpression.Add(stack.Pop().ToString());
                    }

                    // push the incoming operator onto the stack
                    stack.Push(character);
                }
                else
                {
                    // build the current term with the incoming character. if we make it here, we know it isnt an operator
                    currentTerm.Append(character);
                }
            }

            // at this point weve gone through every character in the expression, so we add the current term to the resulting postfixExpression expression
            postfixExpression.Add(currentTerm.ToString());

            // add any remaining operators from the stack
            while (stack.Count > 0)
            {
                postfixExpression.Add(stack.Pop().ToString());
            }

            return postfixExpression;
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
                        return this.Evaluate(operatorNode.Right) - this.Evaluate(operatorNode.Left);
                    case "*":
                        return this.Evaluate(operatorNode.Left) * this.Evaluate(operatorNode.Right);
                    case "/":
                        if (this.Evaluate(operatorNode.Left) == 0)
                        {
                            throw new Exception("Cant divide by Zero");
                        }

                        return this.Evaluate(operatorNode.Right) / this.Evaluate(operatorNode.Left);

                    default: // if it is not any of the operators that we support, throw an exception:
                        throw new NotSupportedException(
                            "Operator " + operatorNode.Operator.ToString() + " not supported.");
                }
            }

            throw new NotSupportedException();
        }

        /// <summary>
        /// Base class for any Node.
        /// </summary>
        protected internal abstract class Node
        {
        }

        /// <summary>
        /// Node containing a constant value.
        /// </summary>
        protected class ConstantNode : Node
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="ConstantNode"/> class.
            /// </summary>
            /// <param name="value">value.</param>
            public ConstantNode(double value)
            {
                this.Value = value;
            }

            /// <summary>
            /// Gets or sets value of the node.
            /// </summary>
            public double Value { get; set; }
        }

        /// <summary>
        /// Node containing variable.
        /// </summary>
        protected class VariableNode : Node
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="VariableNode"/> class.
            /// </summary>
            /// <param name="name">name.</param>
            public VariableNode(string name)
            {
                this.Name = name;
            }

            /// <summary>
            /// Gets or sets the variable name.
            /// </summary>
            public string? Name { get; set; }
        }

        /// <summary>
        /// Node containing operator and child nodes.
        /// </summary>
        protected class OperatorNode : Node
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="OperatorNode"/> class.
            /// </summary>
            /// <param name="op">operator.</param>
            public OperatorNode(string op)
            {
                this.Operator = op;
                this.Left = this.Right = null;
            }

            /// <summary>
            /// Gets or sets the stored operator.
            /// </summary>
            public string? Operator { get; set; }

            /// <summary>
            /// Gets or sets left child.
            /// </summary>
            public Node? Left { get; set; }

            /// <summary>
            /// Gets or sets right child.
            /// </summary>
            public Node? Right { get; set; }
        }
    }
}
