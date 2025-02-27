// <copyright file="UnitTest1.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// Connor Chase.
// 11796917.
namespace SpreadSheetEngineTests
{
    using SpreadsheetEngine;

    /// <summary>
    /// tests for spreadsheet engine.
    /// </summary>
    public class SpreadsheetEngineTests
    {
        /// <summary>
        /// set up for tests.
        /// </summary>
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
        /// tests GetCell() function to handle arguments greater than array bounds.
        /// </summary>
        [Test]
        public void TestGetCell_outOfBounds()
        {
            Spreadsheet spreadsheet = new Spreadsheet(4, 4); // '4, 4' is arbitrary. just has to be at least 1
            Assert.Throws<ArgumentOutOfRangeException>(() => spreadsheet.GetCell(5, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => spreadsheet.GetCell(0, 5));
        }

        /// <summary>
        /// tests GetCell() function to handle negative arguments for array access.
        /// </summary>
        [Test]
        public void TestGetCell_negativeIndices()
        {
            Spreadsheet spreadsheet = new Spreadsheet(4, 4); // '4, 4' is arbitrary. just has to be at least 1
            Assert.Throws<ArgumentOutOfRangeException>(() => spreadsheet.GetCell(-5, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => spreadsheet.GetCell(0, -5));
        }

        [Test]
        public void TestSetVariable()
        {
            Assert.Fail();
        }

        [Test]
        public void TestEvaluate()
        {
            Assert.Fail();
        }
    }
}