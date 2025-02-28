namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Node containing operator and child nodes.
    /// </summary>
    internal class OperatorNode : Node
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
        internal Node? Left { get; set; }

        /// <summary>
        /// Gets or sets right child.
        /// </summary>
        internal Node? Right { get; set; }
    }
}