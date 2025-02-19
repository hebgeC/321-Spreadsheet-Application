// <copyright file="Spreadsheet.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// Connor Chase.
// 11796917.
namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Class to instantiate spreadsheet.
    /// </summary>
    internal class Spreadsheet
    {
        private int rows;
        private int columns;
        private Cell[,] grid; // container for cells


        /// <summary>
        /// Initializes a new instance of the <see cref="Spreadsheet"/> class.
        /// </summary>
        /// <param name="rows">rows.</param>
        /// <param name="columns">columns.</param>
        public Spreadsheet(int rows, int columns)
        {
            this.rows = rows;
            this.columns = columns;
            this.grid = new Cell[rows, columns];
            this.InitializeSpreadsheet(rows, columns);
        }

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
                    TextCell textCell = new TextCell(i, j);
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
            this.grid[cell.RowIndex, cell.ColumnIndex] = cell;
        }
    }
}
