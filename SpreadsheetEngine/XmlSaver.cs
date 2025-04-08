namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;
    using System.Net.Mail;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;

    /// <summary>
    /// Class to save the spreadsheet to an XML file.
    /// </summary>
    internal static class XmlSaver
    {
        /// <summary>
        /// Saves the spreadsheet to an XML file.
        /// </summary>
        /// <param name="grid">internal cell structure.</param>
        /// <param name="fs">filestream.</param>
        public static void Save(Cell[,] grid, FileStream fs)
        {
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;
            XmlWriter writer = XmlWriter.Create(fs, settings);

            string name = string.Empty;
            string text = string.Empty;
            string bgColor = string.Empty;

            // start writing sequence
            writer.WriteStartDocument();
            writer.WriteStartElement("spreadsheet");

            foreach (Cell cell in grid)
            {
                if (cell.Text != string.Empty || cell.BGColor != 0xFFFFFFFF)
                {
                    // writing sequence for each cell
                    writer.WriteStartElement("cell");
                    writer.WriteAttributeString("row", cell.rowIndex.ToString());
                    writer.WriteAttributeString("col", cell.columnIndex.ToString());
                    writer.WriteStartElement("text");
                    writer.WriteString(cell.Text);
                    writer.WriteEndElement();
                    writer.WriteStartElement("bgColor");
                    writer.WriteString(cell.BGColor.ToString("X8"));
                    writer.WriteEndElement();
                    writer.WriteEndElement();
                }
            }

            // end writing sequence
            writer.WriteEndElement();
            writer.WriteEndDocument();
            writer.Close();
        }
    }
}
