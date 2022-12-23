using System.Text;

namespace Lab1 {
    public partial class Form1 : Form {
        public int I1, I2, J1, J2;
        public double x1, x2, y1, y2, h;
        public int n;
        public double[,] A;
        public List<double> solution;

        public List<PointF> points;

        public Form1() {
            InitializeComponent();

            n = 200;
            x1 = -0.5;
            x2 = 1;
            y1 = -0.5;
            y2 = 1;
            I1 = 3;
            J1 = 3;
            I2 = pictureBox1.Width - 3;
            J2 = pictureBox1.Height - 3;
            h = (x2 - x1) / n;
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter) {
                DrawGraphic();
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            DrawGraphic();
        }

        //Рисование графика
        private void DrawGraphic() {
            points = new List<PointF>();

            var graphics = pictureBox1.CreateGraphics();
            graphics.FillRectangle(Brushes.Black, 0, 0, pictureBox1.Width - 1, pictureBox1.Height - 1);
            graphics.FillRectangle(Brushes.MintCream, 1, 1, pictureBox1.Width - 3, pictureBox1.Height - 3);

            double h = Convert.ToDouble(textBox1.Text);

            FindSolution(0.6, 0.9, h, 0.7, 1);

            y1 = solution.Min(z => z) - 1;
            y2 = solution.Max(z => z) + 1;

            var pen = new Pen(Color.Chocolate, 2F);
            DrawMesh(graphics);

            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;

            graphics.DrawLine(pen, x_screen(0), y_screen(y1), x_screen(0), y_screen(y2));
            graphics.DrawLine(pen, x_screen(x1), y_screen(0), x_screen(x2), y_screen(0));
            graphics.DrawString("0", SystemFonts.DefaultFont, new SolidBrush(Color.Black), x_screen(0) + 3, y_screen(0) - 15);
            graphics.DrawString("Y", SystemFonts.DefaultFont, new SolidBrush(Color.Black), x_screen(0) + 3, y_screen(y2));
            graphics.DrawString("X", SystemFonts.DefaultFont, new SolidBrush(Color.Black), x_screen(x2) - 10, y_screen(0) + 5);

            pen.Color = Color.Blue;

            for (int i = 0; i < points.Count - 1; i++) {
                graphics.DrawLine(pen, x_screen(points[i].X), y_screen(points[i].Y), x_screen(points[i + 1].X), y_screen(points[i + 1].Y));
            }

            points.Clear();
        }

        //Нахождение решения
        private void FindSolution(double a, double b, double h, double alpha, double beta) {
            var pathOut = "./output.txt";

            FindEquation(a, b, h, alpha, beta);
            Gauss();

            solution.Reverse();
            solution.Remove(0);
            int counter = 0;

            using FileStream fs = File.Create(pathOut);

            AddText(fs, "i".PadLeft(7) + " | " + "x".PadLeft(7) + " | " + "y".PadLeft(7) + " |");
            AddText(fs, "\r\n");

            for (double i = a; i <= b; i = Math.Round(i + h, 3)) {
                AddText(fs, string.Format("{0}", counter).PadLeft(7) + " | " + string.Format("{0:f3}", i).PadLeft(7) + " | " + string.Format("{0:f3}", solution[counter]).PadLeft(7) + " |");
                AddText(fs, "\r\n");
                points.Add(new PointF((float)i, (float)solution[counter]));
                counter++;
            }
        }

        //Нахождение необходимой системы уравнений в матричной форме
        private void FindEquation(double a, double b, double h, double alpha, double beta) {
            var xCoords = new List<double> { a };
            for (var i = Math.Round(a + h, 3); i < b; i = Math.Round(i + h, 3)) {
                xCoords.Add(i);
            }
            xCoords.Add(b);

            A = new double[xCoords.Count, xCoords.Count + 1];

            A[0, 0] = -3;
            A[0, 1] = 4;
            A[0, 2] = -1;
            A[0, xCoords.Count] = 2 * h * alpha;

            for (var i = 1; i < xCoords.Count - 1; i++) {
                for (var j = 0; j < i - 1; j++) {
                    A[i, j] = 0;
                }

                A[i, i - 1] = 1 + Math.Pow(h, 2) * (-2 * 1 / (2 * h));
                A[i, i] = -2 + Math.Pow(h, 2) * (-xCoords[i]);
                A[i, i + 1] = 1 + Math.Pow(h, 2) * (2 * 1 / (2 * h));

                for (var j = i + 2; j < xCoords.Count; j++) {
                    A[i, j] = 0;
                }

                A[i, xCoords.Count] = Math.Pow(h, 2) * Math.Pow(xCoords[i], 2);
            }

            A[xCoords.Count - 1, xCoords.Count - 3] = -1;
            A[xCoords.Count - 1, xCoords.Count - 2] = 4;
            A[xCoords.Count - 1, xCoords.Count - 1] = -2.6;
            A[xCoords.Count - 1, xCoords.Count] = 4 * h * beta;
        }

        //Метод Гаусса с выбором главного элемента
        private void Gauss() {
            var matrix = new Matrix(A);
            var triangleMatrix = GetTriangleMatrix(matrix);
            solution = GetRoots(triangleMatrix);
        }

        private static Matrix GetTriangleMatrix(Matrix matrix) {
            var resultMatrix = matrix.Copy();
            for (var j = 0; j < resultMatrix.ColsNum - 2; j++) {
                Rearrange(resultMatrix, j);

                for (var i = j + 1; i < resultMatrix.RowsNum; i++) {
                    if (resultMatrix[j, j] == 0)
                        continue;
                    var alpha = -resultMatrix[i, j] / resultMatrix[j, j];
                    CombineRows(resultMatrix, j, i, alpha);
                }
            }

            return resultMatrix;
        }

        private static void Rearrange(Matrix matrix, int pivotIndex) {
            var maxValue = matrix[pivotIndex, pivotIndex];
            var newPivotIndex = pivotIndex;

            for (var i = pivotIndex; i < matrix.RowsNum; i++) {
                if (!(matrix[i, pivotIndex] > maxValue))
                    continue;
                maxValue = matrix[i, pivotIndex];
                newPivotIndex = i;
            }

            if (newPivotIndex != pivotIndex) {
                matrix.SwapRows(pivotIndex, newPivotIndex);
            }
        }

        private static void CombineRows(Matrix matrix, int row1, int row2, double alpha) {
            for (var i = 0; i < matrix.ColsNum; i++) {
                matrix[row2, i] += matrix[row1, i] * alpha;
            }
        }

        private static List<double> GetRoots(Matrix matrix) {
            var result = new List<double>();
            for (var i = matrix.RowsNum - 1; i >= 0; i--) {
                if (Math.Abs(matrix[i, i]) < 1.0E-20) {
                    return new List<double>();
                }

                var value = matrix[i, matrix.ColsNum - 1];
                var k = 0;
                for (var j = i + 1; j < matrix.ColsNum - 1; j++) {
                    value -= matrix[i, j] * (result.Count > k ? result[k++] : 1);
                }

                result.Insert(0, value / matrix[i, i]);
            }

            return result;
        }

        //Добавление текста в файл
        private static void AddText(FileStream fs, string value) {
            var info = new UTF8Encoding(true).GetBytes(value);
            fs.Write(info, 0, info.Length);
        }

        //Рисование координатной сетки
        private void DrawMesh(Graphics graphics) {
            var pen1 = new Pen(Color.Gray, 1F);
            pen1.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
            
            for (int i = (int)Math.Floor(y1); i <= (int)Math.Floor(y2); i++) {
                graphics.DrawLine(pen1, x_screen(x1), y_screen(i), x_screen(x2), y_screen(i));
                graphics.DrawString(i.ToString(), SystemFonts.DefaultFont, new SolidBrush(Color.Black), x_screen(0) + 3, y_screen(i) + 10);
            }

            for (int i = (int)x1; i <= (int)x2; i++) {
                graphics.DrawLine(pen1, x_screen(i), y_screen(y1), x_screen(i), y_screen(y2));
                graphics.DrawString(i.ToString(), SystemFonts.DefaultFont, new SolidBrush(Color.Black), x_screen(i) + 3, y_screen(0) + 10);
            }
        }

        //Преобразования координат в экранные
        private int x_screen(double x) {
            return I1 + (int)((x - x1) * (I2 - I1) / (x2 - x1));
        }

        private int y_screen(double y) {
            return J2 - (int)((y - y1) * (J2 - J1) / (y2 - y1));
        }
    }
}