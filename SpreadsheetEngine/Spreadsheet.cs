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
    using System.Linq.Expressions;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Class to instantiate spreadsheet.
    /// </summary>
    public class Spreadsheet
    {
        private Cell[,] grid;
        private Dictionary<Cell, HashSet<Cell>> dependents; // each key (cell) is paired with a list of cells that depend upon the key
        private Dictionary<Cell, HashSet<Cell>> dependencies; // each key (cell) is paired with a list of cells that the key depends on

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
                    this.grid[i, j].PropertyChanged += this.Cell_PropertyChangedHandler; // each cell in the grid subscribes to the cell event handler
                }
            }

            this.dependents = new Dictionary<Cell, HashSet<Cell>>();
            this.dependencies = new Dictionary<Cell, HashSet<Cell>>();

            foreach (Cell cell in this.grid)
            {
                this.dependents[cell] = new HashSet<Cell>();
                this.dependencies[cell] = new HashSet<Cell>();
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

        public void Save(FileStream fs)
        {
            XmlSaver.Save(this.grid, fs);
        }

        public void Load(FileStream fs)
        {
            XmlLoader.Load(this.grid, fs);
        }

        /// <summary>
        /// defines what to do in the event an expression reference changes.
        /// </summary>
        /// <param name="sender">the object that fired the event.</param>
        /// <param name="e">event arguments.</param>
        /// <exception cref="NotFiniteNumberException">Not A Number.</exception>
        private void ExpressionRef_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (sender is Cell cell && e.PropertyName == "Text")
            {
                int specifiedColumn;
                int specifiedRow;

                Cell refCell;
                string refCellContent;

                foreach (Cell dependant in this.dependents[cell])
                {
                    ExpressionTree expression = new ExpressionTree("empty");

                    if (dependant.Text.Length > 0)
                    {
                        expression = new ExpressionTree(dependant.Text.Substring(1));
                    }
                    else
                    {
                        expression = new ExpressionTree("00");
                    }

                    List<string> variableList = expression.GetVariableList();

                    foreach (string variable in variableList)
                    {
                        // get value of cell. (e.g. 'B2')
                        refCell = this.GetCellFromReference(variable);
                        refCellContent = refCell.value;

                        if (double.TryParse(refCellContent, out double number))
                        {
                            // set the value of the varialbe
                            expression.SetVariable(variable, number);
                        }
                        else
                        {
                            expression.SetVariable(variable, 0);
                            //throw new NotFiniteNumberException(); // not a number
                        }
                    }

                    // set the value of the cell to the evaluated expression
                    double value = expression.Evaluate();

                    dependant.value = value.ToString();

                    this.CellPropertyChanged?.Invoke(dependant, e);
                }
            }
        }

        /// <summary>
        /// defines what to do in the event an assignment reference changes.
        /// </summary>
        /// <param name="sender">object who fired event.</param>
        /// <param name="e">event arguments.</param>
        private void AssignmentRef_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (sender is Cell cell && e.PropertyName == "Text")
            {
                // sender is the referenced cell.

                // get cells that depend on sender
                // this way we are not searching through every cell for dependancies
                foreach (Cell dependant in this.dependents[cell])
                {
                    // we unsubscribe from the event handler because when the newText property is changed, the necessary references will be made again
                    dependant.PropertyChanged -= this.AssignmentRef_PropertyChanged;
                    dependant.Text = cell.Text;
                }
            }
        }

        /// <summary>
        /// Defines what to do when a cell property has been changed.
        /// </summary>
        /// <param name="sender">sender.</param>
        /// <param name="e">e.</param>
        private void Cell_PropertyChangedHandler(object? sender, PropertyChangedEventArgs e)
        {
            if (sender is Cell cell && e.PropertyName == "Text")
            {
                // formula is a simple cell assignment
                if (cell.Text.StartsWith("=") && cell.Text.Length <= 4 && cell.Text.Length > 1)
                {
                    this.HandleAssignment(cell);
                }

                // formula is expression
                else if (cell.Text.StartsWith("=") && cell.Text.Length >= 4)
                {
                    this.HandleExpression(cell);
                }
                else
                {
                    cell.value = cell.Text;
                }

                this.grid[cell.RowIndex, cell.columnIndex].value = cell.Value;
            }
            else if (sender is Cell cell2 && e.PropertyName == "BGColor")
            {
                this.grid[cell2.RowIndex, cell2.columnIndex].BGColor = cell2.BGColor;

            }

            this.CellPropertyChanged?.Invoke(sender, e);
        }

        /// <summary>
        /// handles expression formula.
        /// </summary>
        /// <param name="cell">cell containing expression.</param>
        /// <exception cref="NotFiniteNumberException">not a number.</exception>
        private void HandleExpression(Cell cell)
        {
            Cell refCell;
            string refCellContent;

            // STEP 1: build expression tree from expression
            ExpressionTree expression = new ExpressionTree(cell.Text.Substring(1));

            // STEP 2: get list of variables from expression tree
            List<string> variableList = expression.GetVariableList();

            // STEP 3: clear the cell's dependacies
            foreach (var item in this.dependencies[cell])
            {
                item.PropertyChanged -= this.ExpressionRef_PropertyChanged;
            }

            this.dependencies[cell].Clear();

            // STEP 4: set the value of each variable in tree
            foreach (string variable in variableList)
            {
                // get value of cell. (e.g. 'B2')
                refCell = this.GetCellFromReference(variable);
                refCellContent = refCell.value;

                if (double.TryParse(refCellContent, out double number))
                {
                    // set the value of the varialbe
                    expression.SetVariable(variable, number);

                    // update cell dependancies
                    this.dependents[refCell].Add(cell);
                    this.dependencies[cell].Add(refCell);
                    refCell.PropertyChanged += this.ExpressionRef_PropertyChanged;
                }
                else
                {
                    this.dependents[refCell].Add(cell);
                    this.dependencies[cell].Add(refCell);
                    expression.SetVariable(variable, 0);
                    refCell.PropertyChanged += this.ExpressionRef_PropertyChanged;
                    //throw new NotFiniteNumberException(); // not a number
                }
            }

            // set the value of the cell to the evaluated expression
            double value = expression.Evaluate();

            cell.value = value.ToString();
        }

        /// <summary>
        /// Gets the cell from the reference.
        /// </summary>
        /// <param name="specifiedColumn">ref col.</param>
        /// <param name="specifiedRow">ref row.</param>
        /// <param name="refCell">cell being referenced.</param>
        /// <param name="variable">variable containing reference.</param>
        private Cell GetCellFromReference(string variable)
        {
            int specifiedColumn = char.ToUpper(variable[0]) - 'A';
            int specifiedRow = Convert.ToInt32(variable.Substring(1)) - 1;
            return this.GetCell(specifiedRow, specifiedColumn);
        }

        /// <summary>
        /// handles assignment formula.
        /// </summary>
        /// <param name="cell">cell containing assignment formula.</param>
        private void HandleAssignment(Cell cell)
        {
            int specifiedColumn;
            int specifiedRow;

            Cell refCell;
            string refCellContent;

            specifiedColumn = char.ToUpper(cell.Text[1]) - 'A';
            specifiedRow = Convert.ToInt32(cell.Text[2..]) - 1;

            // pull value from specified cell and put in current cell
            refCell = this.GetCell(specifiedRow, specifiedColumn);
            refCell.PropertyChanged += this.AssignmentRef_PropertyChanged;
            refCellContent = refCell.value;

            cell.value = refCellContent;

            // cell depends on refCell
            // cell is added to list of cells that depend on refcell
            this.dependents[refCell].Add(cell);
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
