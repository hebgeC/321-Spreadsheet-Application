namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Node containing variable.
    /// </summary>
    internal class VariableNode : Node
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

        /// <summary>
        /// Evaluates node.
        /// </summary>
        /// <param name="variables">variables incase evaluation must reference variables in the expression.</param>
        /// <returns>value of node at a point in the tree.</returns>
        public override double Evaluate(Dictionary<string, double> variables)
        {
            return variables[this.Name];
        }
    }
}
