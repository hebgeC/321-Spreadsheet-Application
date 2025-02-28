// <copyright file="SpreadsheetEngineTests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace SpreadSheetEngineTests
{
    using System.Reflection;
    using NuGet.Frameworks;
    using SpreadsheetEngine;

    /// <summary>
    /// tests for spreadsheet engine.
    /// </summary>
    public class SpreadsheetEngineTests
    {
        private object testPostfixinstance;
        private MethodInfo convertToPostfixMethod;

        /// <summary>
        /// set up for tests.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            Type classType = typeof(ExpressionTree);

            object[] constructorParameters = new object[] { "hello, this is arbitrary" };
            this.testPostfixinstance = Activator.CreateInstance(classType, constructorParameters);
            this.convertToPostfixMethod = classType.GetMethod("ConvertToPostfix", BindingFlags.NonPublic | BindingFlags.Instance);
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

        /// <summary>
        /// Tests SetVairable.
        /// </summary>
        [TestCase]
        public void TestSetVariable()
        {
            string input = "A";
            ExpressionTree tree = new ExpressionTree(input);

            double expected = 3;

            tree.SetVariable("A", expected);

            double result = tree.Evaluate();

            Assert.AreEqual(expected, result);
        }

        /// <summary>
        /// tests Evaluate with division by Zero.
        /// </summary>
        [TestCase]
        public void TestSetVariable_doesntExist()
        {
            string input = "A";
            ExpressionTree tree = new ExpressionTree(input);

            Exception exception = Assert.Throws<Exception>(() => tree.SetVariable("B", 3));

            Assert.AreEqual("Variable doesnt exist", exception.Message);
        }

        /// <summary>
        /// tests Evaluate with '+' operator.
        /// </summary>
        [TestCase]
        public void TestEvaluate_addition()
        {
            string input = "1+1+1+1";
            ExpressionTree tree = new ExpressionTree(input);

            double expected = 4;

            double result = tree.Evaluate();

            Assert.AreEqual(expected, result);
        }

        /// <summary>
        /// tests Evaluate with subtration and negative numbers.
        /// </summary>
        [TestCase]
        public void TestEvaluate_subtraction()
        {
            string input = "6-3-2-1";
            ExpressionTree tree = new ExpressionTree(input);

            double expected = 0;

            double result = tree.Evaluate();

            Assert.AreEqual(expected, result);
        }

        /// <summary>
        /// tests Evaluate with multiplication.
        /// </summary>
        [TestCase]
        public void TestEvaluate_mult()
        {
            string input = "2*3";
            ExpressionTree tree = new ExpressionTree(input);

            double expected = 6;

            double result = tree.Evaluate();

            Assert.AreEqual(expected, result);
        }

        /// <summary>
        /// tests Evaluate with division.
        /// </summary>
        [TestCase]
        public void TestEvaluate_div()
        {
            string input = "8/4/2";
            ExpressionTree tree = new ExpressionTree(input);

            double expected = 1;

            double result = tree.Evaluate();

            Assert.AreEqual(expected, result);
        }

        /// <summary>
        /// tests Evaluate with division by Zero.
        /// </summary>
        [TestCase]
        public void TestEvaluate_divByZero()
        {
            string input = "8/0";
            ExpressionTree tree = new ExpressionTree(input);

            Exception exception = Assert.Throws<Exception>(() => tree.Evaluate());

            Assert.AreEqual("Cant divide by Zero", exception.Message);
        }

        /// <summary>
        /// tests ConvertToPostfix with a simple expression.
        /// </summary>
        [TestCase]
        public void TestConvertToPostfix_simple()
        {
            string input = "A1+B+C";
            List<string> expected = new List<string> { "A1", "B", "+", "C", "+" };

            List<string> result = (List<string>)this.convertToPostfixMethod.Invoke(this.testPostfixinstance, new object[] { input });

            Assert.AreEqual(expected, result);
        }
    }
}