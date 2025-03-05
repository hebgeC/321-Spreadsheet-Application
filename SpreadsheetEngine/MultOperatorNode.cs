

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    internal class MultOperatorNode : OperatorNode
    {
        private char @operator = '*';
        private int priority = 2;

        public override char Operator
        {
            get { return @operator; }
        }

        public int Priority
        {
            get { return priority; }
        }
    }
}
