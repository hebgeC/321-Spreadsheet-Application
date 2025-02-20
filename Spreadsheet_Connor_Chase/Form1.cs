// <copyright file="Form1.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// Connor Chase.
// 11796917.

namespace Spreadsheet_Connor_Chase
{
    using SpreadsheetEngine;
    using System.ComponentModel;
    /// <summary>
    /// The UI class for this Form.
    /// </summary>
    public partial class Form1 : Form
    {
        private Spreadsheet spreadsheet;

        /// <summary>
        /// Initializes a new instance of the <see cref="Form1"/> class.
        /// </summary>
        public Form1()
        {
            this.InitializeComponent();
            this.InitializeDataGrid();
            this.spreadsheet = new Spreadsheet(50, 26);
            this.spreadsheet.CellPropertyChanged += this.Spreadsheet_CellPropertyChanged;
        }

        private void Spreadsheet_CellPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // when a cells value changes, it gets updated in the datagridview
            if (sender is Cell cell && e.PropertyName == "Text")
            {
                DataGridViewRow row = this.dataGridView1.Rows[cell.RowIndex];
                row.Cells[cell.ColumnIndex].Value = cell.Value;
            }
        }



        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        /// <summary>
        /// Initialized grid with columns A-Z and rows 1-50.
        /// </summary>
        private void InitializeDataGrid()
        {
            this.InitializeColumns();
            this.InitializeRows();
        }

        /// <summary>
        /// Initializes columns 1-50.
        /// </summary>
        private void InitializeColumns()
        {
            string str = new string(string.Empty); // so that i am not calling c.ToString() multipte times
            for (char c = 'A'; c <= 'Z'; c++)
            {
                str = c.ToString();
                DataGridViewColumn newCol = new DataGridViewColumn();
                newCol.HeaderText = str;
                newCol.Name = str;
                newCol.CellTemplate = new DataGridViewTextBoxCell(); // this part is very important. otherwise you spend an hour wondering why you cant add rows
                this.dataGridView1.Columns.Add(newCol);
            }
        }

        /// <summary>
        /// Initializes rows 1-50.
        /// </summary>
        private void InitializeRows()
        {
            for (int i = 1; i <= 50; i++)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.HeaderCell = new DataGridViewRowHeaderCell();
                row.HeaderCell.Value = i.ToString();

                this.dataGridView1.Rows.Add(row);
            }
        }

        private void Demo_Click(object sender, EventArgs e)
        {
            this.spreadsheet.GetCell(1, 1).Text = "It Worked!!";

            this.spreadsheet.GetCell(2, 2).Text = "=B2";

            for (int i = 1; i <= 50; i++)
            {
                R
            }

        }
    }
}
