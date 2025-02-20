// <copyright file="UnitTest1.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// Connor Chase.
// 11796917.
namespace SpreadSheetEngineTests
{
    using SpreadsheetEngine;
    public class SpreadsheetEngineTests
    {
        [SetUp]
        public void Setup()
        {
        }

        /// <summary>
        /// tests the GetCell() function from Spreadsheet.
        /// </summary>
        [Test]
        public void TestGetCell()
        {
            Spreadsheet spreadsheet = new Spreadsheet(4, 4); // '4, 4' is arbitrary. just has to be at least 1
            Cell testCell = spreadsheet.GetCell(1, 1);
            Assert.That(testCell.RowIndex, Is.EqualTo(1));
            Assert.That(testCell.ColumnIndex, Is.EqualTo(1));
        }

        /// <summary>
        /// tests protected setValue() function from Cell.
        /// </summary>
        [Test]
        public void TestSetValue()
        {
            Cell cell; 
            cell.set
        }
    }
}