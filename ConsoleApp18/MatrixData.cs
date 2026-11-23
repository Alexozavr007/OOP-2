using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18 {
    internal partial class MyMatrix {
        private double[,] _matrix;

        partial void OnContentChanged();

        public MyMatrix (MyMatrix obj) {
            if (obj == null || obj._matrix == null) {
                throw new Exception("Якась фігня");
            }
            _matrix = new double[obj._matrix.GetLength(0), obj._matrix.GetLength(1)];
            Array.Copy(obj._matrix, _matrix, obj._matrix.Length);
        }

        public MyMatrix(double[,] array) {
            if (array == null) {
                throw new Exception("Якась фігня");
            }
            this._matrix = new double[array.GetLength(0), array.GetLength(1)];
            Array.Copy(array, this._matrix, array.Length);
        }

        public MyMatrix(double[][] jaggedArray) {
            if (jaggedArray == null || jaggedArray.Length == 0) {
                throw new Exception("Якась фігня");
            }

            int rows = jaggedArray.Length;
            int cols = jaggedArray[0].Length;

            _matrix = new double[rows, cols];

            for (int i = 0; i < rows; i++) {
                if (jaggedArray[i].Length != cols) {
                    throw new Exception("Ви подали дуже поганий масив (Зубчастий)");
                }

                for (int j = 0; j < cols; j++) {
                    _matrix[i, j] = jaggedArray[i][j];
                }
            }
        }

        public MyMatrix(string[] rows) {
            if (rows == null || rows.Length == 0) {
                throw new Exception("Якась повна фігня подана");
            }

            int rowCount = rows.Length;
            int colCount = -1;

            for (int i = 0; i < rowCount; i++) {
                string[] parts = rows[i].Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                if (colCount == -1) {
                    colCount = parts.Length;
                    _matrix = new double[rowCount, colCount];
                } else if (parts.Length != colCount) {
                    throw new Exception("Це поганий (Зубчастий) масив");
                }

                for (int j = 0; j < colCount; j++) {
                    _matrix[i, j] = double.Parse(parts[j]);
                }
            }
        }

        public MyMatrix(string text) {
            if (string.IsNullOrWhiteSpace(text)) {
                throw new Exception("Знову якусь фігню подали");
            }

            string[] rowStrings = text.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            MyMatrix tempMatrix = new MyMatrix(rowStrings);
            this._matrix = tempMatrix._matrix;
        }

        public int Height {
            get {
                return _matrix.GetLength(0);
            }
        }

        public int Width {
            get {
                return _matrix.GetLength(1);
            }
        }

        public int getHeight() {
            return Height;
        }

        public int getWidth() {
            return Width;
        }

        public double this[int row, int col] {
            get {
                return _matrix[row, col];
            }
            set {
                _matrix[row, col] = value;
                OnContentChanged();
            }
        }

        public double getElement(int row, int col) {
            return _matrix[row, col];
        }

        public void setElement(int row, int col, double value) {
            _matrix[row, col] = value;
            OnContentChanged();
        }

        public override string ToString() {
            StringBuilder sb = new StringBuilder();
            int rows = Height;
            int cols = Width;

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < cols; j++) {
                    sb.Append(_matrix[i, j]);
                    sb.Append("\t");
                }
                sb.Append(Environment.NewLine);
            }
            return sb.ToString();
        }
    }
}
