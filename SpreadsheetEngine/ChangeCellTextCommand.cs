using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpreadsheetEngine
{
    public class ChangeCellTextCommand : ICommand
    {
        private Cell cell;
        private string text;

        public ChangeCellTextCommand(Cell cell, string text)
        {
            this.cell = cell;
            this.text = text;
        }

        public void Execute()
        {
            this.cell.Text = this.text;
        }
    }
}
