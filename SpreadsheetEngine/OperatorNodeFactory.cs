namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// factory class for creating operator nodes.
    /// </summary>
    internal class OperatorNodeFactory
    {
        /// <summary>
        /// creates new operator node.
        /// </summary>
        /// <param name="operator">operator.</param>
        /// <returns>operaotr node based on operator.</returns>
        /// <exception cref="NotSupportedException">not supported.</exception>
        public static Node CreateNode(string @operator)
        {
            if (@operator == "+")
            {
                return new AdditionOperatorNode();
            }

            if (@operator == "-")
            {
                return new SubtractionOperatorNode();
            }

            if (@operator == "*")
            {
                return new MultOperatorNode();
            }

            if (@operator == "/")
            {
                return new DivOperatorNode();
            }

            if (@operator == "(")
            {
                return new OpenParenthesesOperatorNode();
            }

            if (@operator == ")")
            {
                return new ClosedParenthesesOperatorNode();
            }

            throw new NotSupportedException();
        }
    }
}
