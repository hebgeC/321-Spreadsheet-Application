namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Base class for any Node.
    /// </summary>
    internal abstract class Node
    {
        /// <summary>
        /// returns vlaue of node.
        /// </summary>
        /// <param name="variables">dictionary of expression variables.</param>
        /// <returns>value of node as double.</returns>
        public abstract double Evaluate(Dictionary<string, double> variables);
    }
}
