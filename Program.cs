using System;

namespace ConsoleApp16
{
    class Matrix
    {
        private int[,] data;

        public int Rows => data.GetLength(0);
        public int Cols => data.GetLength(1);

        public Matrix(int rows, int cols)
        {
            data = new int[rows, cols];
            Random rnd = new Random();
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    data[r, c] = rnd.Next(0, 10);
        }

        public Matrix(int[,] arr)
        {
            data = arr;
        }

        public void Multiply(int value)
        {
            for (int r = 0; r < data.GetLength(0); r++)
                for (int c = 0; c < data.GetLength(1); c++)
                    data[r, c] *= value;
        }

        public Matrix Multiply(Matrix other)
        {
            if (this.Cols != other.Rows)
                throw new Exception("Matrix sizes are incompatible.");

            int[,] result = new int[this.Rows, other.Cols];

            for (int i = 0; i < this.Rows; i++)
                for (int j = 0; j < other.Cols; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < this.Cols; k++)
                        sum += this.data[i, k] * other.data[k, j];

                    result[i, j] = sum;
                }

            return new Matrix(result);
        }

        public int FindMin()
        {
            int min = data[0, 0];
            for (int r = 0; r < data.GetLength(0); r++)
                for (int c = 0; c < data.GetLength(1); c++)
                    if (data[r, c] < min)
                        min = data[r, c];
            return min;
        }

        public int FindMax()
        {
            int max = data[0, 0];
            for (int r = 0; r < data.GetLength(0); r++)
                for (int c = 0; c < data.GetLength(1); c++)
                    if (data[r, c] > max)
                        max = data[r, c];
            return max;
        }

        public void Transpose()
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            int[,] transposed = new int[cols, rows];

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    transposed[c, r] = data[r, c];

            data = transposed;
        }

        public void Print()
        {
            for (int r = 0; r < data.GetLength(0); r++)
            {
                for (int c = 0; c < data.GetLength(1); c++)
                    Console.Write(data[r, c] + " ");
                Console.WriteLine();
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] a = {
                { 3, 12, 4 },
                { 5, 6, 8 },
                { 1, 0, 2 }
            };

            int[,] b = {
                { 7, 3, 8 },
                { 11, 9, 5 },
                { 6, 8, 4 }
            };

            Matrix A = new Matrix(a);
            Matrix B = new Matrix(b);

            Matrix C = A.Multiply(B);

            A.Print();
            Console.WriteLine();
            B.Print();
            Console.WriteLine();
            C.Print();
        }
    }
}
