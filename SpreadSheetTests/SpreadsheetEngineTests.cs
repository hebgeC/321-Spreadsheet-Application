// <copyright file="UnitTest1.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// Connor Chase.
// 11796917.
namespace SpreadSheetEngineTests
{
    using SpreadsheetEngine;
    using System.Reflection;

    /// <summary>
    /// tests for spreadsheet engine.
    /// </summary>
    public class SpreadsheetEngineTests
    {
        private object _instance;
        private MethodInfo _convertToPostfixMethod;

        /// <summary>
        /// set up for tests.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            // Replace 'YourNamespace.YourClassName' with the actual class containing ConvertToPostfix
            Type classType = typeof(ExpressionTree);

            // Parameters for the constructor (in this case, a single string)
            object[] constructorParameters = new object[] { "hello, this is arbitrary" };

            // Create an instance of the class with the constructor parameters
            _instance = Activator.CreateInstance(classType, constructorParameters);

            // Get the private method ConvertToPostfix
            _convertToPostfixMethod = classType.GetMethod("ConvertToPostfix", BindingFlags.NonPublic | BindingFlags.Instance);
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

        [Test]
        public void TestConvertToPostfix_simple()
        {
            string input = "AB+C";
            List<string> expected = new List<string> { "AB", "C", "+" };

            List<string> result = (List<string>)_convertToPostfixMethod.Invoke(_instance, new object[] { input });

            Assert.AreEqual(expected, result);
        }
    }
}