namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    internal class LoadSpreadsheetCommand : ICommand
    {
        private Spreadsheet spreadsheet; // the spredsheet we want to load?

        public LoadSpreadsheetCommand(Spreadsheet spreadsheet)
        {
            this.spreadsheet = spreadsheet;
        }

        public string Title
        {
            get
            {
                return "load";
            }
        }

        public void Execute()
        {
            // call spreadsheet load method
        }

        public void UnExecute()
        {
            // should not be an undo method
        }
    }
}
