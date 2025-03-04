

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    internal class MultOperatorNode : OperatorNode
    {
        private static char @operator = '*';
        private static int priority = 2;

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
