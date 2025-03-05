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
    internal abstract class OperatorNode : Node
    {
        /// <summary>
        /// Gets or sets left child.
        /// </summary>
        internal Node? Left { get; set; }

        /// <summary>
        /// Gets or sets right child.
        /// </summary>
        internal Node? Right { get; set; }

        public int Priority
        {
            get;
        }

        public abstract char Operator
        {
            get;
        }
    }
}