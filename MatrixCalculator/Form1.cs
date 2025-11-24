using System;
using System.Drawing;
using System.Windows.Forms;

namespace MatrixCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            comboOperations.SelectedIndex = 0;
            InitializeMatrix(gridMatrixA);
            InitializeMatrix(gridMatrixB);
            InitializeMatrix(gridResult);

            // Подписка на события
            numRows.ValueChanged += (s, e) => UpdateMatrixSizes();
            numCols.ValueChanged += (s, e) => UpdateMatrixSizes();
            btnCalculate.Click += Calculate_Click;
            btnClear.Click += Clear_Click;

            // Настройка внешнего вида кнопок
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnClear.FlatAppearance.BorderSize = 0;

            UpdateMatrixSizes();
        }

        private void InitializeMatrix(DataGridView grid)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            grid.DefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            // Заполнение начальными значениями
            foreach (DataGridViewRow row in grid.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Value = "0";
                }
            }
        }

        private void UpdateMatrixSizes()
        {
            int rows = (int)numRows.Value;
            int cols = (int)numCols.Value;

            UpdateGridSize(gridMatrixA, rows, cols);
            UpdateGridSize(gridMatrixB, rows, cols);
            UpdateGridSize(gridResult, rows, cols);
        }

        private void UpdateGridSize(DataGridView grid, int rows, int cols)
        {
            grid.RowCount = rows;
            grid.ColumnCount = cols;

            // Настройка размеров
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.Width = 45;
            }

            foreach (DataGridViewRow row in grid.Rows)
            {
                row.Height = 30;
            }

            // Заполнение нулями новых ячеек
            foreach (DataGridViewRow row in grid.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value == null || string.IsNullOrEmpty(cell.Value.ToString()))
                    {
                        cell.Value = "0";
                    }
                }
            }
        }

        private void Calculate_Click(object sender, EventArgs e)
        {
            try
            {
                double[,] matrixA = GetMatrixFromGrid(gridMatrixA);
                double[,] matrixB = GetMatrixFromGrid(gridMatrixB);
                double[,] result;

                switch (comboOperations.SelectedIndex)
                {
                    case 0: // Сложение
                        result = AddMatrices(matrixA, matrixB);
                        break;
                    case 1: // Вычитание
                        result = SubtractMatrices(matrixA, matrixB);
                        break;
                    case 2: // Умножение
                        result = MultiplyMatrices(matrixA, matrixB);
                        break;
                    case 3: // Транспонирование A
                        result = TransposeMatrix(matrixA);
                        break;
                    case 4: // Транспонирование B
                        result = TransposeMatrix(matrixB);
                        break;
                    default:
                        MessageBox.Show("Выберите операцию", "Внимание",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }

                DisplayResult(result);
                MessageBox.Show("Операция выполнена успешно!", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double[,] GetMatrixFromGrid(DataGridView grid)
        {
            int rows = grid.RowCount;
            int cols = grid.ColumnCount;
            double[,] matrix = new double[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    string value = grid[j, i].Value?.ToString() ?? "0";
                    if (double.TryParse(value, out double number))
                    {
                        matrix[i, j] = number;
                    }
                    else
                    {
                        throw new Exception($"Некорректное значение в ячейке [{i + 1},{j + 1}]");
                    }
                }
            }

            return matrix;
        }

        private void DisplayResult(double[,] result)
        {
            gridResult.RowCount = result.GetLength(0);
            gridResult.ColumnCount = result.GetLength(1);

            for (int i = 0; i < result.GetLength(0); i++)
            {
                for (int j = 0; j < result.GetLength(1); j++)
                {
                    gridResult[j, i].Value = result[i, j].ToString("F2");
                    gridResult[j, i].Style.BackColor = Color.FromArgb(220, 249, 235);
                    gridResult[j, i].Style.ForeColor = Color.Green;
                    gridResult[j, i].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            ClearGrid(gridMatrixA);
            ClearGrid(gridMatrixB);
            ClearGrid(gridResult);
            MessageBox.Show("Все матрицы очищены", "Информация",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearGrid(DataGridView grid)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Value = "0";
                    cell.Style.BackColor = Color.FromArgb(248, 250, 252);
                    cell.Style.ForeColor = Color.Black;
                    cell.Style.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                }
            }
        }

        // Математические операции
        private double[,] AddMatrices(double[,] a, double[,] b)
        {
            if (a.GetLength(0) != b.GetLength(0) || a.GetLength(1) != b.GetLength(1))
                throw new Exception("Матрицы должны быть одного размера для сложения");

            int rows = a.GetLength(0);
            int cols = a.GetLength(1);
            double[,] result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = a[i, j] + b[i, j];

            return result;
        }

        private double[,] SubtractMatrices(double[,] a, double[,] b)
        {
            if (a.GetLength(0) != b.GetLength(0) || a.GetLength(1) != b.GetLength(1))
                throw new Exception("Матрицы должны быть одного размера для вычитания");

            int rows = a.GetLength(0);
            int cols = a.GetLength(1);
            double[,] result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = a[i, j] - b[i, j];

            return result;
        }

        private double[,] MultiplyMatrices(double[,] a, double[,] b)
        {
            if (a.GetLength(1) != b.GetLength(0))
                throw new Exception("Количество столбцов матрицы A должно равняться количеству строк матрицы B");

            int aRows = a.GetLength(0);
            int aCols = a.GetLength(1);
            int bCols = b.GetLength(1);
            double[,] result = new double[aRows, bCols];

            for (int i = 0; i < aRows; i++)
                for (int j = 0; j < bCols; j++)
                    for (int k = 0; k < aCols; k++)
                        result[i, j] += a[i, k] * b[k, j];

            return result;
        }

        private double[,] TransposeMatrix(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double[,] result = new double[cols, rows];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[j, i] = matrix[i, j];

            return result;
        }
    }
}