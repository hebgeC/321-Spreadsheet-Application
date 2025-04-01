namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Command to change a cells background color.
    /// </summary>
    public class ChangeCellBGColorCommand : ICommand
    {
        private Cell cell;
        private uint color;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeCellBGColorCommand"/> class.
        /// </summary>
        /// <param name="cell">referenced cell.</param>
        /// <param name="color">color to change to.</param>
        public ChangeCellBGColorCommand(Cell cell, uint color)
        {
            this.cell = cell;
            this.color = color;
        }

        /// <summary>
        /// Executes the command.
        /// </summary>
        public void Execute()
        {
            this.cell.ChangeBGColor(this.color);
        }
    }
}