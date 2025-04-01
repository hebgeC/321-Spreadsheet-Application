namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Invokes commands on the spreadsheet.
    /// </summary>
    public class SpreadSheetInvoker
    {
        private Stack<ICommand> undo = new Stack<ICommand>();
        private Stack<ICommand> redo = new Stack<ICommand>();

        public SpreadSheetInvoker() { }

        /// <summary>
        /// Enqueue a command.
        /// </summary>
        /// <param name="command">command.</param>
        public void SetCommand(ICommand command)
        {
            this.undo.Push(command);
        }

        /// <summary>
        /// pops and executes command from command queue.
        /// </summary>
        /// <param name="spreadsheet">reference to spreadsheet.</param>
        public void ExecuteCommand()
        {
            this.undo.Peek().Execute();
        }

        /// <summary>
        /// Undo function.
        /// </summary>
        public void Undo()
        {
            if (this.undo.Count > 0)
            {
                ICommand command = this.undo.Pop();
                this.redo.Push(command);
                command.UnExecute();
            }
        }

        /// <summary>
        /// redo function.
        /// </summary>
        public void Redo()
        {
            if (this.redo.Count > 0)
            {
                ICommand command = this.redo.Pop();
                this.undo.Push(command);
                command.Execute();
            }
        }
    }
}
