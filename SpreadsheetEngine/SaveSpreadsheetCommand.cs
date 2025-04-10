namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Command to save the spreadsheet.
    /// </summary>
    public class SaveSpreadsheetCommand : ICommand
    {
        private Spreadsheet spreadsheet; // the spredsheet we want to save
        private FileStream fs;

        /// <summary>
        /// Initializes a new instance of the <see cref="SaveSpreadsheetCommand"/> class.
        /// </summary>
        /// <param name="spreadsheet">spreadsheet.</param>
        /// <param name="fs">filestream.</param>
        public SaveSpreadsheetCommand(Spreadsheet spreadsheet, FileStream fs)
        {
            this.spreadsheet = spreadsheet;
            this.fs = fs;
        }

        /// <summary>
        /// Gets command title.
        /// </summary>
        public string Title
        {
            get
            {
                return "save";
            }
        }

        /// <summary>
        /// Executes the command.
        /// </summary>
        public void Execute()
        {
            this.spreadsheet.Save(this.fs);
        }

        /// <summary>
        /// Un-executes the command.
        /// </summary>
        public void UnExecute()
        {
        }
    }
}
