namespace SpreadsheetEngine
{
    using System.ComponentModel;
    using System.Formats.Asn1;
    using System.Threading.Tasks.Sources;

    /// <summary>
    /// Base class of a single cell.
    /// </summary>
    public abstract class Cell : INotifyPropertyChanged
    {
        /// <summary>
        /// newText stored in the cell.
        /// </summary>
        protected internal string text; // NOTE assignment says to use 'protected' so i neeed to supress warning

        /// <summary>
        /// evaluated value of the cell.
        /// </summary>
        protected internal string value; // should be protected

        /// <summary>
        /// row index field.
        /// </summary>
        protected internal int rowIndex;

        /// <summary>
        /// column index field.
        /// </summary>
        protected internal int columnIndex;

        /// <summary>
        /// bacjground newColor field.
        /// </summary>
        protected internal uint bgColor;

        /// <summary>
        /// Initializes a new instance of the <see cref="Cell"/> class.
        /// </summary>
        public Cell()
        {
            this.text = string.Empty;
            this.value = string.Empty;
            this.BGColor = 0xFFFFFFFF;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Cell"/> class.
        /// </summary>
        /// <param name="rowIndex">row index.</param>
        /// <param name="columnIndex">column index.</param>
        public Cell(int rowIndex, int columnIndex)
        {
            this.RowIndex = rowIndex;
            this.ColumnIndex = columnIndex;
            this.text = string.Empty;
            this.value = string.Empty;
            this.BGColor = 0xFFFFFFFF;
        }

        /// <summary>
        /// notifies when a property has changed.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged = (sender, e) => { };  // delegate is "(sender, e) => { };" i like the word delegate more

        /// <summary>
        /// Gets row index.
        /// </summary>
        public int RowIndex { get; }

        /// <summary>
        /// Gets column index.
        /// </summary>
        public int ColumnIndex { get; }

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
                if (value != this.text) // make sure the value has actually changed.
                {
                    this.text = value;

                    // call PropertyChanged whenever this property is updated
                    this.PropertyChanged(this, new PropertyChangedEventArgs(nameof(this.Text)));

                    // ^^-passing in the property name
                }
            }
        }

        /// <summary>
        /// Gets the evaluated value of a cell.
        /// </summary>
        public string Value
        {
            get
            {
               return this.value;
            }

            internal set
            {
                if (value != this.value)
                {
                    this.value = value;

                    this.PropertyChanged(this, new PropertyChangedEventArgs(nameof(this.Value)));
                }
            }
        }

        /// <summary>
        /// Gets or sets background newColor.
        /// </summary>
        public uint BGColor
        {
            get
            {
                return this.bgColor;
            }

            set
            {
                if (this.bgColor != value)
                {
                    this.bgColor = value;

                    this.PropertyChanged(this, new PropertyChangedEventArgs($"{nameof(this.BGColor)}"));
                }
            }
        }

        /// <summary>
        /// changed the newColor of the cell.
        /// </summary>
        /// <param name="color">newColor to change cell to.</param>
        public void ChangeBGColor(uint color)
        {
            this.BGColor = color;
        }
    }
}
