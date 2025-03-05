namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Node containing a constant value.
    /// </summary>
    internal class ConstantNode : Node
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

        /// <summary>
        /// Evaluates node.
        /// </summary>
        /// <param name="variables">variables incase evaluation must reference variables in the expression.</param>
        /// <returns>value of node at a point in the tree.</returns>
        public override double Evaluate(Dictionary<string, double> variables)
        {
            return this.Value;
        }
    }
}
