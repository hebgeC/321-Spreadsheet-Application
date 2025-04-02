namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Command for changing cell text.
    /// </summary>
    public class ChangeCellTextCommand : ICommand
    {
        private Cell cell;
        private string newText;
        private string oldText;

        /// <summary>
        /// Gets command title.
        /// </summary>
        public string Title
        {
            get
            {
                return "cell text change";
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeCellTextCommand"/> class.
        /// </summary>
        /// <param name="cell">reference cell.</param>
        /// <param name="text">text.</param>
        public ChangeCellTextCommand(Cell cell, string text)
        {
            this.cell = cell;
            this.newText = text;
            this.oldText = cell.Text;
        }

        /// <summary>
        /// Executes the command.
        /// </summary>
        public void Execute()
        {
            this.cell.Text = this.newText;
        }

        /// <summary>
        /// Un-executes the command.
        /// </summary>
        public void UnExecute()
        {
            this.cell.Text = this.oldText;
        }
    }
}
