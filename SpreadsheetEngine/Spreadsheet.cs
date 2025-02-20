// <copyright file="Spreadsheet.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// Connor Chase.
// 11796917.
namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Class to instantiate spreadsheet.
    /// </summary>
    internal class Spreadsheet
    {
        private Cell[,]? grid; // this warning will have to be supressed

        /// <summary>
        /// Initializes a new instance of the <see cref="Spreadsheet"/> class.
        /// </summary>
        /// <param name="rows">rows.</param>
        /// <param name="columns">columns.</param>
        public Spreadsheet(int rows, int columns)
        {
            if (rows <= 0 || columns <= 0)
            {
                throw new ArgumentException("Rows and columns must be greater than zero.");
            }

            this.Grid = new Cell[rows, columns];
            this.InitializeSpreadsheet(rows, columns);
        }

        /// <summary>
        /// notifies when a property of any cell changes.
        /// </summary>
        public event PropertyChangedEventHandler? CellPropertyChanged = delegate { };

        /// <summary>
        /// This LISTENS for any changes in a cell, and forwards the event to CellPropertyChanged.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Cell_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // this is where i do part 6 for the love of god

            // if the text of the cell changed, then Spreadsheet updates the Value of the cell
            // if Text does not start with '=', then Value = Text.
            // detect when the 'Text' property changes.
            if (e.PropertyName == "Text")
            {
                // check the first char in string for '='
                if (sender is Cell cell && cell.Text.StartsWith("="))
                {
                    // formula stuff goes here
                }

                // just copy Text to Value
                else
                {
                    cell. = cell.Text;
                }
            }
        }

        public Cell[,]? Grid // container for cells
        {
            get
            {
                return this.grid;
            }

            set
            {
                this.grid = value;
            }
        }

        /// <summary>
        /// Gets count of rows.
        /// </summary>
        public int RowCount { get; }

        /// <summary>
        /// Gets count of columns.
        /// </summary>
        public int ColumnCount { get; }

        /// <summary>
        /// Gives each cell its proper row and column index.
        /// </summary>
        /// <param name="rows">rows.</param>
        /// <param name="columns">columns.</param>
        private void InitializeSpreadsheet(int rows, int columns)
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Cell textCell = new TextCell(i, j); // this currently forces each cell to be a TextCell, which doesn't seem like good design. i am assuming that this will be changed later 
                    this.AddCell(textCell);
                }
            }
        }

        /// <summary>
        /// Adds cell to spreadsheet.
        /// </summary>
        /// <param name="cell">Takes any cell object.</param>
        private void AddCell(Cell cell)
        {
            cell.PropertyChanged += this.CellPropertyChanged; // the cell event subscribes to the spreadsheet event
            this.Grid[cell.RowIndex, cell.ColumnIndex] = cell;
        }

        /// <summary>
        /// Gets the specified cell.
        /// </summary>
        /// <param name="rowIndex"> row index.</param>
        /// <param name="columnIndex">column index.</param>
        /// <returns>Returns the specified cell.</returns>
        public Cell GetCell(int rowIndex, int columnIndex)
        {
            return this.Grid[rowIndex, columnIndex];
        }
    }
}
