namespace Lab4;

class Program {
    static public List<List<double>> table = new List<List<double>>();
    static public List<double> xList = new List<double>();
    static public List<double> tList = new List<double>();
    static public double h = 0.1;
    static public double xMax = 0.6;
    static public int n;

    static void Main(string[] args) {
        Console.WriteLine("Введите шаг h: ");
        h = Convert.ToDouble(Console.ReadLine());
        if (Math.Round(xMax / h, 2) != Math.Round(xMax / h)) {
            Console.WriteLine("Ошибка! 0.6 / h не является целым числом!");
            return;
        }

        n = (int)Math.Round(xMax / h);
        FindSolution();
        PrintArray(table);
    }

    static void FindSolution() {
        double k = Math.Pow(h, 2) / n;
        for (int i = 0; i <= n; i++) {
            xList.Add(i * h);
            tList.Add(i * k);
        }

        for (int i = 0; i <= n; i++) {
            List<double> temp = new List<double>();
            for (int j = 0; j <= n; j++) {
                temp.Add(U(i, j));
            }

            table.Add(temp);
        }
    }

    static double U(int i, int j) {
        if (i == 0) {
            double x = xList[j];
            return 3 * x * (2 - x);
        }

        if (j == 0) {
            return 0;
        }

        if (j == n) {
            double t = tList[i];
            return t + 2.52;
        }

        return (table[i - 1][j - 1] + 4 * table[i - 1][j] + table[i - 1][j + 1]) / 6.0;
    }

    static void PrintArray(List<List<double>> array) {
        string outputLine = " t \\ x  ";
        for (int i = 0; i <= n; i++) {
            outputLine += string.Format("|{0}", Math.Round(xList[i], 2)).PadRight(8);
        }

        Console.WriteLine(outputLine);

        for (int i = 0; i <= n; i++) {
            outputLine = "";
            outputLine += string.Format("{0}", Math.Round(tList[i], 4)).PadRight(8);
            for (int j = 0; j <= n; j++) {
                outputLine += string.Format("|{0}", Math.Round(array[i][j], 4)).PadRight(8);
            }

            Console.WriteLine(outputLine);
        }
    }
}
