namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;

    internal static class XmlLoader
    {
        public static void Load(Cell[,] grid, FileStream fs)
        {
            // Clear grid: set each cell's text to empty and background to default white (0xFFFFFFFF)
            foreach (Cell cell in grid)
            {
                cell.Text = string.Empty;
                cell.BGColor = 0xFFFFFFFF;
            }

            XmlReaderSettings settings = new XmlReaderSettings
            {
                IgnoreWhitespace = true,
                IgnoreComments = true
            };

            using (XmlReader reader = XmlReader.Create(fs, settings))
            {
                // Loop through XML
                while (reader.Read())
                {
                    // When we find a <cell> element...
                    if (reader.IsStartElement() && reader.Name == "cell")
                    {
                        // Get the row and col attributes from the <cell> element.
                        string rowValue = reader["row"];
                        string colValue = reader["col"];
                        int rowIndex = int.Parse(rowValue);
                        int columnIndex = int.Parse(colValue);

                        // Initialize local variables for cell properties.
                        string cellText = string.Empty;
                        string bgColor = string.Empty;

                        // Now process child nodes of the <cell> element.
                        while (reader.Read())
                        {
                            // Break out once we've reached the end of the current cell element.
                            if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "cell")
                            {
                                break;
                            }

                            // When we hit the <text> element, read its value.
                            if (reader.IsStartElement() && reader.Name == "text")
                            {
                                reader.Read(); // move to the text node inside <text>
                                cellText = reader.Value;
                            }

                            // When we hit the <bgcolor> element, read its value.
                            // Note: Be sure that the element name here matches what you wrote when saving.
                            if (reader.IsStartElement() && reader.Name.ToLower() == "bgcolor")
                            {
                                reader.Read(); // move to text node inside <bgcolor>
                                bgColor = reader.Value;
                            }
                        }

                        // Once we have the full <cell> block, update the grid.
                        if (!string.IsNullOrEmpty(cellText))
                        {
                            grid[rowIndex, columnIndex].Text = cellText;
                        }
                        if (!string.IsNullOrEmpty(bgColor))
                        {
                            grid[rowIndex, columnIndex].BGColor = uint.Parse(bgColor, System.Globalization.NumberStyles.HexNumber);
                        }
                    }
                }
            }
        }
    }
}
