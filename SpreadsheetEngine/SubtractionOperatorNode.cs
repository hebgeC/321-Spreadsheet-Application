
namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    internal class SubtractionOperatorNode : OperatorNode
    {
        private static char @operator = '-';
        private static int priority = 1;

        public static char Operator
        {
            get { return @operator; }
        }

        public static int Priority
        {
            get { return priority; }
        }
    }
}
