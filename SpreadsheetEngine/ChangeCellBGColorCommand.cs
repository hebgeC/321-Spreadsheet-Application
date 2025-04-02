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
        private List<Cell> cells;
        private List<uint> newColor;
        private List<uint> prevColor;

        /// <summary>
        /// Gets command title.
        /// </summary>
        public string Title
        {
            get
            {
                return "cell color change";
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeCellBGColorCommand"/> class.
        /// </summary>
        /// <param name="cell">referenced cell.</param>
        /// <param name="color">newColor to change to.</param>
        public ChangeCellBGColorCommand(List<Cell> cells, uint color)
        {
            this.cells = new List<Cell>();
            this.newColor = new List<uint>();
            this.prevColor = new List<uint>();

            foreach (Cell cell in cells)
            {
                this.cells.Add(cell);
                this.newColor.Add(color);

                if (cell.BGColor == 0)
                {
                    this.prevColor.Add(0xFFFFFFFF);
                }
                else
                {
                    this.prevColor.Add(cell.BGColor);
                }
            }
        }

        /// <summary>
        /// Executes the command.
        /// </summary>
        public void Execute()
        {
            int index = 0;

            foreach (Cell cell in this.cells)
            {
                cell.BGColor = this.newColor[index];
                index++;
            }
        }

        /// <summary>
        /// Un-executes the command.
        /// </summary>
        public void UnExecute()
        {
            int index = 0;

            foreach (Cell cell in this.cells)
            {
                cell.BGColor = this.prevColor[index];
                index++;
            }
        }
    }
}