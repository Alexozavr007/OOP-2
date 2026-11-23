using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp18 {
    internal partial class MyMatrix {
        private double? _cachedDeterminant;

        partial void OnContentChanged() {
            _cachedDeterminant = null;
        }

        public static MyMatrix operator +(MyMatrix a, MyMatrix b) {
            if (a == null || b == null) {
                throw new Exception("Обидві матриці мають бути адекватними");
            }

            if (a.Height != b.Height || a.Width != b.Width) {
                throw new Exception("Не однакові матриці");
            }

            MyMatrix result = new MyMatrix(new double[a.Height, a.Width]);

            for (int i = 0; i < a.Height; i++) {
                for (int j = 0; j < a.Width; j++) {
                    result[i, j] = a[i, j] + b[i, j];
                }
            }

            return result;
        }

        public static MyMatrix operator *(MyMatrix a, MyMatrix b) {
            if (a == null || b == null) {
                throw new Exception("Обидві матриці мають бути адекватними");
            }

            if (a.Width != b.Height) {
                throw new Exception("Матриці можна множити тільки коли кількість стовпчиків першої матриці = кількості рядків іншої");
            }
            //  https://studfile.net/preview/9918970/page:3/

            MyMatrix result = new MyMatrix(new double[a.Height, b.Width]);

            for (int i = 0; i < a.Height; i++) {
                for (int j = 0; j < b.Width; j++) {
                    double sum = 0;
                    for (int k = 0; k < a.Width; k++) {
                        sum += a[i, k] * b[k, j];
                    }
                    result[i, j] = sum;
                }
            }

            return result;
        }

        protected double[,] GetTransponedArray() {
            int rows = Height;
            int cols = Width;
            double[,] transponed = new double[cols, rows];

            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < cols; j++) {
                    transponed[j, i] = _matrix[i, j];
                }
            }

            return transponed;
        }

        public MyMatrix GetTransponedCopy() {
            return new MyMatrix(GetTransponedArray());
        }

        public void TransponeMe() {
            this._matrix = GetTransponedArray();
            OnContentChanged();
        }

        public double CalcDeterminant() {
            if (Height != Width) {
                throw new Exception("Детермінант можна обчислити лише для квадратної матриці");
            }

            if (_cachedDeterminant.HasValue) {
                return _cachedDeterminant.Value;
            }

            int n = Height;
            double[,] copy = (double[,])_matrix.Clone();
            double determinant = 1;

            for (int col = 0; col < n; col++) {
                int pivot = col;
                for (int row = col + 1; row < n; row++) {
                    if (Math.Abs(copy[row, col]) > Math.Abs(copy[pivot, col])) {
                        pivot = row;
                    }
                }

                if (copy[pivot, col] == 0) {
                    determinant = 0;
                    break;
                }

                if (pivot != col) {
                    for (int k = 0; k < n; k++) {
                        double tmp = copy[col, k];
                        copy[col, k] = copy[pivot, k];
                        copy[pivot, k] = tmp;
                    }
                    determinant = -determinant;
                }

                determinant *= copy[col, col];

                for (int row = col + 1; row < n; row++) {
                    double factor = copy[row, col] / copy[col, col];
                    for (int k = col; k < n; k++) {
                        copy[row, k] -= factor * copy[col, k];
                    }
                }
            }

            _cachedDeterminant = determinant;
            return determinant;
        }
    }
}
