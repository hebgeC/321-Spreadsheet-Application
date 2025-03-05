namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// class for node containing ')'.
    /// </summary>
    internal class ClosedParenthesesOperatorNode : OperatorNode
    {
        private char @operator = ')';
        private int priority = -1; // priority is arbitrary here.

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
    }
}
