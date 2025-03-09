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
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Class to instantiate spreadsheet.
    /// </summary>
    public class Spreadsheet
    {
        private Cell[,] grid; // this warning will have to be supressed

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

            this.grid = new Cell[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    this.grid[i, j] = new TextCell(i, j);
                    this.grid[i, j].rowIndex = i;
                    this.grid[i, j].columnIndex = j;
                    this.grid[i, j].PropertyChanged += this.Cell_PropertyChanged;
                }
            }
        }

        /// <summary>
        /// notifies when a property of any cell changes.
        /// </summary>
        public event PropertyChangedEventHandler? CellPropertyChanged = (sender, e) => { };

        /// <summary>
        /// Gets this LISTENS for any changes in a cell, and forwards the event to CellPropertyChanged.
        /// </summary>
        /// <param name="sender"> sender.</param>
        /// <param name="e"> e.</param>

        /// <summary>
        /// Gets count of rows.
        /// </summary>
        public int RowCount { get; }

        /// <summary>
        /// Gets count of columns.
        /// </summary>
        public int ColumnCount { get; }

        /// <summary>
        /// Gets the specified cell.
        /// </summary>
        /// <param name="rowIndex"> row index.</param>
        /// <param name="columnIndex">column index.</param>
        /// <returns>Returns the specified cell.</returns>
        public Cell GetCell(int rowIndex, int columnIndex)
        {
            if (rowIndex < 0 || rowIndex >= this.grid.GetLength(0))
            {
                throw new ArgumentOutOfRangeException(nameof(rowIndex), "rowIndex is out of bounds");
            }

            if (columnIndex < 0 || columnIndex >= this.grid.GetLength(1))
            {
                throw new ArgumentOutOfRangeException(nameof(columnIndex), "columnIndex is out of bounds");
            }

            return this.grid[rowIndex, columnIndex];
        }

        /// <summary>
        /// Defines what to do when a cell property has been changed.
        /// </summary>
        /// <param name="sender">sender.</param>
        /// <param name="e">e.</param>
        private void Cell_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // this is where i do part 6
            // if the text of the cell changed, then Spreadsheet updates the Value of the cell
            // if Text does not start with '=', then Value = Text.

            // detect when the 'Text' property changes.
            if (sender is Cell cell && e.PropertyName == "Text")
            {
                if (cell.Text.Length > 1)
                {
                    string numberContent = cell.Text.Substring(2);

                    // check the first char in string for '='
                    if (cell.Text.StartsWith("=") && cell.Text.Length >= 3 && Convert.ToInt32(numberContent) <= 50)
                    {
                        // formula
                        // for now we assume that the name of another cell follows '='. example B2

                        // get cell location
                        int specifiedColumn = char.ToUpper(cell.Text[1]) - 'A';
                        int specifiedRow = Convert.ToInt32(cell.Text[2..]) - 1;

                        // pull value from specified cell and put in current cell
                        string specifiedCellContent = this.GetCell(specifiedRow, specifiedColumn).Value;
                        cell.value = specifiedCellContent;
                    }

                    // just copy Text to Value
                    else
                    {
                        cell.value = cell.Text;
                    }
                }


                // update grid
                this.grid[cell.RowIndex, cell.columnIndex].value = cell.Value;
            }

            this.CellPropertyChanged?.Invoke(sender, e);
        }
    }

    /// <summary>
    /// Wraps Cell in TextCell.
    /// </summary>
    internal class TextCell : Cell
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TextCell"/> class.
        /// </summary>
        /// <param name="rowIndex">row index.</param>
        /// <param name="columnIndex">column index.</param>
        public TextCell(int rowIndex, int columnIndex)
        : base(rowIndex, columnIndex)
        {
        }
    }
}
