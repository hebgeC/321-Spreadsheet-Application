namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class LoadSpreadsheetCommand : ICommand
    {
        private Spreadsheet spreadsheet; // the spredsheet we want to load to
        private FileStream fs;


        public LoadSpreadsheetCommand(Spreadsheet spreadsheet, FileStream fs)
        {
            this.spreadsheet = spreadsheet;
            this.fs = fs;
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
            this.spreadsheet.Load(this.fs);
        }

        public void UnExecute()
        {
        }
    }
}
