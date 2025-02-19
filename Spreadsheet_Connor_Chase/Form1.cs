// <copyright file="Form1.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// Connor Chase.
// 11796917.

namespace Spreadsheet_Connor_Chase
{
    /// <summary>
    /// The UI class for this Form.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Form1"/> class.
        /// </summary>
        public Form1()
        {
            this.InitializeComponent();
            this.InitializeDataGrid();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        { 
        }

        private void InitializeDataGrid()
        {
            for (char c = 'A'; c <= 'Z'; c++)
            {
                DataGridViewColumn newCol = new DataGridViewColumn();
                newCol.HeaderText = c.ToString();
                this.dataGridView1.Columns.Add(newCol);
            }
        }
    }
}
