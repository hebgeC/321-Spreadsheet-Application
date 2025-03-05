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

    internal class AdditionOperatorNode : OperatorNode
    {
        private char @operator = '+';
        private int priority = 1;

        public override char Operator
        {
            get { return @operator; }
        }

        public int Priority
        {
            get { return priority; }
        }
    }
}
