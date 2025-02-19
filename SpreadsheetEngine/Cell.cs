using System.ComponentModel;

namespace SpreadsheetEngine
{
    /// <summary>
    /// Base class of a single cell.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="Cell"/> class.
    /// </remarks>
    /// <param name="rowIndex">row index.</param>
    /// <param name="columnIndex">column index.</param>
    public abstract class Cell(int rowIndex, int columnIndex) : INotifyPropertyChanged
    {
        /// <summary>
        /// text stored in the cell.
        /// </summary>
        protected string? text; // NOTE assignment says to use 'protected' so i neeed to supress warning

        /// <summary>
        /// 
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged = delegate { };  // delegate is "(sender, e) => { };" i like the word delegate more

        /// <summary>
        /// Gets row index.
        /// </summary>
        public int RowIndex { get; } = rowIndex;

        /// <summary>
        /// Gets column index.
        /// </summary>
        public int ColumnIndex { get; } = columnIndex;

        /// <summary>
        /// Gets or Sets Text.
        /// </summary>
        public string Text
        {
            get
            {
                return this.text;
            }

            set
            {
                if (value != this.text) // make sure the vaule has actually changed.
                {
                    this.text = value;

                    // call PropertyChanged whenever this property is updated
                    this.PropertyChanged(this, new PropertyChangedEventArgs(this.Text));
                }
            }
        }
    }
}
