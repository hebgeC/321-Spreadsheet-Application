using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpreadsheetEngine
{
    internal class OperatorNodeFactory
    {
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

            throw new NotSupportedException();
        }
    }
}
