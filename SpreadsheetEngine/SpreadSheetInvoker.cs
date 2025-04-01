namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Invokes commands on the spreadsheet.
    /// </summary>
    public class SpreadSheetInvoker
    {
        /// <summary>
        /// Enqueue a command.
        /// </summary>
        /// <param name="command">command.</param>
        /// <param name="spreadsheet">reference to spreadsheet.</param>
        public static void EnqueueCommand(ICommand command, Spreadsheet spreadsheet)
        {
            spreadsheet.CommandQueue.Enqueue(command);
        }

        /// <summary>
        /// pops and executes command from command queue.
        /// </summary>
        /// <param name="spreadsheet">reference to spreadsheet.</param>
        public static void PopCommand(Spreadsheet spreadsheet)
        {
            spreadsheet.CommandQueue.Dequeue().Execute();
        }
    }
}
