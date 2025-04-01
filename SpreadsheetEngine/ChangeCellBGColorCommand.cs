namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Command to change a cells background newColor.
    /// </summary>
    public class ChangeCellBGColorCommand : ICommand
    {
        private Cell cell;
        private uint newColor;
        private uint prevColor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeCellBGColorCommand"/> class.
        /// </summary>
        /// <param name="cell">referenced cell.</param>
        /// <param name="color">newColor to change to.</param>
        public ChangeCellBGColorCommand(Cell cell, uint color)
        {
            this.cell = cell;
            this.newColor = color;
            this.prevColor = cell.BGColor;
        }

        /// <summary>
        /// Executes the command.
        /// </summary>
        public void Execute()
        {
            this.cell.ChangeBGColor(this.newColor);
        }

        /// <summary>
        /// Un-executes the command.
        /// </summary>
        public void UnExecute()
        {
            this.cell.ChangeBGColor(this.prevColor);
        }
    }
}