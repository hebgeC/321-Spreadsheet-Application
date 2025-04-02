namespace Spreadsheet_Connor_Chase
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            Demo = new Button();
            ChangeBackgroundColorButton = new Button();
            UndoButton = new Button();
            RedoButton = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 36);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(800, 374);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellBeginEdit += DataGridView1_CellBeginEdit;
            dataGridView1.CellContentClick += DataGridView1_CellEndEdit;
            dataGridView1.CellEndEdit += DataGridView1_CellEndEdit;
            // 
            // Demo
            // 
            Demo.Dock = DockStyle.Bottom;
            Demo.Location = new Point(0, 416);
            Demo.Name = "Demo";
            Demo.Size = new Size(800, 34);
            Demo.TabIndex = 1;
            Demo.Text = "Demo!";
            Demo.UseVisualStyleBackColor = true;
            Demo.Click += Demo_Click;
            // 
            // ChangeBackgroundColorButton
            // 
            ChangeBackgroundColorButton.Location = new Point(410, -1);
            ChangeBackgroundColorButton.Margin = new Padding(0);
            ChangeBackgroundColorButton.Name = "ChangeBackgroundColorButton";
            ChangeBackgroundColorButton.Size = new Size(250, 34);
            ChangeBackgroundColorButton.TabIndex = 2;
            ChangeBackgroundColorButton.Text = "Change Background Color";
            ChangeBackgroundColorButton.UseVisualStyleBackColor = true;
            ChangeBackgroundColorButton.Click += ChangeBackgroundColorButton_Click;
            // 
            // UndoButton
            // 
            UndoButton.Location = new Point(0, 0);
            UndoButton.Margin = new Padding(0);
            UndoButton.Name = "UndoButton";
            UndoButton.Size = new Size(185, 34);
            UndoButton.TabIndex = 3;
            UndoButton.Text = "Undo";
            UndoButton.UseVisualStyleBackColor = true;
            UndoButton.Click += UndoButton_Click;
            // 
            // RedoButton
            // 
            RedoButton.Location = new Point(185, 0);
            RedoButton.Margin = new Padding(0);
            RedoButton.Name = "RedoButton";
            RedoButton.Size = new Size(225, 34);
            RedoButton.TabIndex = 4;
            RedoButton.Text = "Redo";
            RedoButton.UseVisualStyleBackColor = true;
            RedoButton.Click += RedoButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(RedoButton);
            Controls.Add(UndoButton);
            Controls.Add(ChangeBackgroundColorButton);
            Controls.Add(Demo);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button Demo;
        private Button ChangeBackgroundColorButton;
        private Button UndoButton;
        private Button RedoButton;
    }
}
