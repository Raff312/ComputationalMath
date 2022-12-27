namespace Lab3;

class Program {
    static public double [,] A = {
        { 1, -0.5, 0, -0.25, 0, 0, 0, 0, 0, 0, 0, 0 },
        { -0.25, 1, -0.25, 0, -0.25, 0, 0, 0, 0, 0, 0, 0.725 },
        { 0, -0.25, 1, 0, 0, -0.25, 0, 0, 0, 0, 0, 2.785 },
        { -0.25, 0, 0, 1, -0.5, 0, 0, -0.25, 0, 0, 0, 0 },
        { 0, -0.25, 0, -0.25, 1, -0.25, 0, 0, -0.25, 0, 0, 0 },
        { 0, 0, -0.25, 0, -0.25, 1, -0.25, 0, 0, -0.25, 0, 0 },
        { 0, 0, 0, 0, 0, -0.25, 1, 0, 0, 0, -0.25, 2.4275 },
        { 0, 0, 0, 0, -1, 0, 0, 1, 0, 0, 0, 0 },
        { 0, 0, 0, 0, -0.5, 0, 0, -0.25, 1, -0.25, 0, 0 },
        { 0, 0, 0, 0, 0, -0.5, 0, 0, -0.25, 1, -0.25, 0 },
        { 0, 0, 0, 0, 0, -0.5, 0, 0, 0, 0, 1, 1.885 }
    };
    static public double[] deltas = { 0, 3.27, 6.46, 6.02, 4.25, 0 };
    static public List<List<double>> table = new List<List<double>>();
    static public List<double> solution = new List<double>();
    static public List<List<double>> tableSolution = new List<List<double>>();
    static public List<int> uCounts = new List<int>();
    static public double h = 1;
    static public double eps = 0.01;
    static public double R = 4;

    static void Main(string[] args) {
        FindSolution();
    }

    static double yShape(double x) {
        return Math.Sqrt(9 - 9 * Math.Pow(x, 2) / 16);
    }

    static double xShape(double y) {
        return Math.Sqrt(16 - 16 * Math.Pow(y, 2) / 9);
    }

    static double u(double x, double y) {
        return Math.Abs(x) * Math.Abs(y);
    }

    static void Gauss(int n) {
        solution = new List<double>();
        int i, j, m, k;
        double aa, bb;
        for (k = 0; k < n; k++) {
            aa = Math.Abs(A[k, k]);
            i = k;
            for (m = k + 1; m < n; m++) {
                if (Math.Abs(A[m, k]) > aa) {
                    i = m;
                    aa = Math.Abs(A[m, k]);
                }
            }

            if (aa == 0) {
                return;
            }

            if (i != k) {
                for (j = k; j < n + 1; j++) {
                    bb = A[k, j];
                    A[k, j] = A[i, j];
                    A[i, j] = bb;
                }
            }

            aa = A[k, k];
            A[k, k] = 1;
            for (j = k + 1; j < n + 1; j++) {
                A[k, j] = A[k, j] / aa;
            }

            for (i = k + 1; i < n; i++) {
                bb = A[i, k];
                A[i, k] = 0;
                if (bb != 0) {
                    for (j = k + 1; j < n + 1; j++) {
                        A[i, j] = A[i, j] - bb * A[k, j];
                    }
                }
            }
        }

        for (i = 0; i <= n; i++) {
            solution.Add(0);
        }

        for (i = n - 1; i >= 0; i--) {
            solution[i] = 0;
            aa = A[i, n];
            for (j = n; j > i; j--) {
                aa = aa - A[i, j] * solution[j];
            }
            solution[i] = aa;
        }
    }

    static void CreateTable() {
        List<double> yVector = new List<double>();
        List<double> temp = new List<double>();
        int counter = 0;
        for (double i = 0; i <= 4; i += h) {
            yVector.Add(yShape(i));
            counter++;
        }

        uCounts.Add(counter - 1);
        for (int i = 0; i < counter - 1; i++) {
            temp.Add(deltas[i]);
        }

        table.Add(temp);
        int n = ((int)(Math.Pow(R, 2)) - counter) / (counter - 1);
        for (int i = 0; i < counter - 1; i++) {
            uCounts.Add(n);
        }

        for (int i = 0; i < uCounts.Count; i++) {
            temp = new List<double>();
            for (int j = 0; j <= uCounts[i] - 2; j++) {
                if (j == uCounts[i] - 1) {
                    temp.Add(0);
                    temp.Add(deltas[i + counter - 1]);
                } else {
                    temp.Add(0);
                }
            }
            table.Add(temp);
        }

        Gauss(10);

        int z = 0;
        for (int i = 1; i < table.Count; i++) {
            for (int j = 0; j < table[i].Count - 1; j++) {
                table[i][j] = solution[z];
                z++;
            }
        }
    }

    static bool Accuracy() {
        for (int i = 1; i < table[0].Count - 1; i++) {
            for (int j = 1; j < table[0].Count - 1; j++) {
                if (Math.Abs(table[i][j] - tableSolution[i][j]) > eps) {
                    return false;
                }
            }
        }
        return true;
    }

    static void FindSolution() {
        table = new List<List<double>> {
            new List<double> { 0, 3.27, 6.46 },
            new List<double> { 0.397, -0.4, 3.31, 6.02 },
            new List<double> { -0.78, 0.91, -1.68, 2.17, 4.25 },
            new List<double> { 0.91, -0.77, 0.35, 2.73, 0 }
        };

        int step = 1;
        do {
            Console.WriteLine("Step #" + step);
            tableSolution = new List<List<double>>();
            foreach (List<double> line in table) {
                tableSolution.Add(line.ToList());
            }
            for (int i = 1; i < table.Count - 1; i++) {
                for (int j = 1; j < table[i].Count - 1; j++) {
                    table[i][j] = Math.Round(0.25 * (table[i - 1][j] + table[i + 1][j] + table[i][j - 1] + table[i][j + 1]), 3);
                }
            }
            PrintArray(table);
            step++;
        } while (!Accuracy());

        Console.WriteLine("Step #" + step);
        tableSolution = new List<List<double>>();
        foreach (List<double> line in table) {
            tableSolution.Add(line.ToList());
        }

        for (int i = 1; i < table.Count - 1; i++) {
            for (int j = 1; j < table[i].Count - 1; j++) {
                table[i][j] = Math.Round(0.25 * (table[i - 1][j] + table[i + 1][j] + table[i][j - 1] + table[i][j + 1]), 3);
            }
        }

        PrintArray(table);
    }

    static void PrintArray(List<List<double>> array) {
        for (int i = 0; i < array.Count; i++) {
            string outputLine = "";
            for (int j = 0; j < array[i].Count; j++) {
                outputLine += string.Format("{0}", Math.Round(array[i][j], 3)).PadRight(7);
            }
            Console.WriteLine(outputLine);
        }
    }
}
