namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// class for '/' node.
    /// </summary>
    internal class DivOperatorNode : OperatorNode
    {
        private char @operator = '/';
        private int priority = 2;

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
            double denominator = this.Right.Evaluate(variables);
            if (denominator == 0)
            {
                throw new Exception("Cant divide by Zero");
            }
            else
            {
                return this.Left.Evaluate(variables) / denominator;
            }
        }
    }
}
