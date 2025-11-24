namespace MatrixCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected System.Windows.Forms.NumericUpDown numRows;
        protected System.Windows.Forms.NumericUpDown numCols;
        protected System.Windows.Forms.DataGridView gridMatrixA;
        protected System.Windows.Forms.DataGridView gridMatrixB;
        protected System.Windows.Forms.DataGridView gridResult;
        protected System.Windows.Forms.ComboBox comboOperations;
        protected System.Windows.Forms.Button btnCalculate;
        protected System.Windows.Forms.Button btnClear;
        protected System.Windows.Forms.Label label1;
        protected System.Windows.Forms.Label label2;
        protected System.Windows.Forms.Label lblTitle;
        protected System.Windows.Forms.Label lblMatrixA;
        protected System.Windows.Forms.Label lblMatrixB;
        protected System.Windows.Forms.Label lblResult;
        protected System.Windows.Forms.Label lblEquals;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));

            //элементы управления
            this.lblTitle = new System.Windows.Forms.Label();
            this.numRows = new System.Windows.Forms.NumericUpDown();
            this.numCols = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gridMatrixA = new System.Windows.Forms.DataGridView();
            this.gridMatrixB = new System.Windows.Forms.DataGridView();
            this.gridResult = new System.Windows.Forms.DataGridView();
            this.comboOperations = new System.Windows.Forms.ComboBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblMatrixA = new System.Windows.Forms.Label();
            this.lblMatrixB = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblEquals = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.numRows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCols)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMatrixA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMatrixB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridResult)).BeginInit();
            this.SuspendLayout();

            // 
            //Title
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(243, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Калькулятор матриц";

            // 
            //Rows
            // 
            this.numRows.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numRows.Location = new System.Drawing.Point(120, 65);
            this.numRows.Maximum = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.numRows.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRows.Name = "numRows";
            this.numRows.Size = new System.Drawing.Size(70, 25);
            this.numRows.TabIndex = 1;
            this.numRows.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});

            // 
            // Cols
            // 
            this.numCols.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numCols.Location = new System.Drawing.Point(120, 100);
            this.numCols.Maximum = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.numCols.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCols.Name = "numCols";
            this.numCols.Size = new System.Drawing.Size(70, 25);
            this.numCols.TabIndex = 2;
            this.numCols.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});

            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(25, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "Строки:";

            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(25, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "Столбцы:";

            // 
            // gridMatrixA
            // 
            this.gridMatrixA.AllowUserToAddRows = false;
            this.gridMatrixA.AllowUserToDeleteRows = false;
            this.gridMatrixA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMatrixA.ColumnHeadersVisible = false;
            this.gridMatrixA.Location = new System.Drawing.Point(30, 180);
            this.gridMatrixA.Name = "gridMatrixA";
            this.gridMatrixA.RowHeadersVisible = false;
            this.gridMatrixA.Size = new System.Drawing.Size(180, 150);
            this.gridMatrixA.TabIndex = 5;
            // 
            // gridMatrixB
            // 
            this.gridMatrixB.AllowUserToAddRows = false;
            this.gridMatrixB.AllowUserToDeleteRows = false;
            this.gridMatrixB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMatrixB.ColumnHeadersVisible = false;
            this.gridMatrixB.Location = new System.Drawing.Point(290, 180);
            this.gridMatrixB.Name = "gridMatrixB";
            this.gridMatrixB.RowHeadersVisible = false;
            this.gridMatrixB.Size = new System.Drawing.Size(180, 150);
            this.gridMatrixB.TabIndex = 6;
            // 
            // gridResult
            // 
            this.gridResult.AllowUserToAddRows = false;
            this.gridMatrixB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResult.ColumnHeadersVisible = false;
            this.gridResult.Location = new System.Drawing.Point(550, 180);
            this.gridResult.Name = "gridResult";
            this.gridResult.ReadOnly = true;
            this.gridResult.RowHeadersVisible = false;
            this.gridResult.Size = new System.Drawing.Size(180, 150);
            this.gridResult.TabIndex = 7;
            // 
            // comboOperations
            // 
            this.comboOperations.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboOperations.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboOperations.FormattingEnabled = true;
            this.comboOperations.Items.AddRange(new object[] {
            "Сложение (A + B)",
            "Вычитание (A - B)",
            "Умножение (A × B)",
            "Транспонирование A",
            "Транспонирование B"});
            this.comboOperations.Location = new System.Drawing.Point(250, 65);
            this.comboOperations.Name = "comboOperations";
            this.comboOperations.Size = new System.Drawing.Size(200, 25);
            this.comboOperations.TabIndex = 8;

            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(480, 65);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(95, 35);
            this.btnCalculate.TabIndex = 9;
            this.btnCalculate.Text = "Вычислить";
            this.btnCalculate.UseVisualStyleBackColor = false;

            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Silver;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClear.Location = new System.Drawing.Point(590, 65);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 35);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = false;

            // 
            // lblMatrixA
            // 
            this.lblMatrixA.AutoSize = true;
            this.lblMatrixA.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMatrixA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblMatrixA.Location = new System.Drawing.Point(30, 155);
            this.lblMatrixA.Name = "lblMatrixA";
            this.lblMatrixA.Size = new System.Drawing.Size(84, 20);
            this.lblMatrixA.TabIndex = 11;
            this.lblMatrixA.Text = "Матрица A";

            // 
            // lblMatrixB
            // 
            this.lblMatrixB.AutoSize = true;
            this.lblMatrixB.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMatrixB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblMatrixB.Location = new System.Drawing.Point(290, 155);
            this.lblMatrixB.Name = "lblMatrixB";
            this.lblMatrixB.Size = new System.Drawing.Size(83, 20);
            this.lblMatrixB.TabIndex = 12;
            this.lblMatrixB.Text = "Матрица B";

            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.Green;
            this.lblResult.Location = new System.Drawing.Point(550, 155);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(83, 20);
            this.lblResult.TabIndex = 13;
            this.lblResult.Text = "Результат";

            // 
            // lblEquals
            // 
            this.lblEquals.AutoSize = true;
            this.lblEquals.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblEquals.Location = new System.Drawing.Point(480, 220);
            this.lblEquals.Name = "lblEquals";
            this.lblEquals.Size = new System.Drawing.Size(40, 45);
            this.lblEquals.TabIndex = 14;
            this.lblEquals.Text = "=";

            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 361);
            this.Controls.Add(this.lblEquals);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblMatrixB);
            this.Controls.Add(this.lblMatrixA);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.comboOperations);
            this.Controls.Add(this.gridResult);
            this.Controls.Add(this.gridMatrixB);
            this.Controls.Add(this.gridMatrixA);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numCols);
            this.Controls.Add(this.numRows);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Matrix Calculator";
            ((System.ComponentModel.ISupportInitialize)(this.numRows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCols)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMatrixA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMatrixB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridResult)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}