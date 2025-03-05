// <copyright file="AdditionOperatorNode.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// Connor Chase.
// 11796917.
namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// class for '+' node.
    /// </summary>
    internal class AdditionOperatorNode : OperatorNode
    {
        private char @operator = '+';
        private int priority = 1;

        /// <summary>
        /// Gets operaotr.
        /// </summary>
        public override char Operator
        {
            get { return this.@operator; }
        }

        /// <summary>
        /// Gets Priority.
        /// </summary>
        public override int Priority
        {
            get { return this.priority; }
        }

        /// <summary>
        /// Evaluates node.
        /// </summary>
        /// <param name="variables">variables incase evaluation must reference variables in the expression.</param>
        /// <returns>value of node at a point in the tree.</returns>
        public override double Evaluate(Dictionary<string, double> variables)
        {
            return this.Left.Evaluate(variables) + this.Right.Evaluate(variables);
        }
    }
}
