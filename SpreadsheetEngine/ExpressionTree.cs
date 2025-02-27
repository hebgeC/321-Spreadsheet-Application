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
            throw new NotImplementedException();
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
