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
    }
}
