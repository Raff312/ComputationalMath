namespace Lab5;

class Program {
    static public List<List<double>> table = new List<List<double>>();
    static public List<double> xList = new List<double>();
    static public List<double> tList = new List<double>();
    static public double h = 0.1;
    static public double xMax = 1;
    static public double tMax = 0.5;
    static public int n;

    static void Main(string[] args) {
        Console.WriteLine("Введите шаг h: ");
        h = Convert.ToDouble(Console.ReadLine());
        if (Math.Round(xMax / h, 2) != Math.Round(xMax / h) || Math.Round(tMax / h, 2) != Math.Round(tMax / h)) {
            Console.WriteLine("Ошибка! 1.0 / h или 0.5 / h не является целым числом!");
            return;
        }

        n = (int)Math.Round(xMax / h);
        FindSolution();
        PrintArray(table);
    }

    static double U(int i, int j) {
        if (j == 0) {
            return 0.3;
        }
        if (j == n) {
            double t = tList[i];
            return 4.3 + t;
        }
        if (i == 0) {
            double x = xList[j];
            return 2 * x * (x + 1) + 0.3;
        }
        if (i == 1) {
            double x = xList[j];
            return (table[0][j - 1] + table[0][j + 1]) / 2.0 + h * (2 * Math.Sin(x));
        }
        return table[i - 1][j - 1] + table[i - 1][j + 1] - table[i - 2][j];
    }

    static void FindSolution() {
        for (int i = 0; i <= n; i++) {
            xList.Add(i * h);
        }
        for (int i = 0; i <= n / 2; i++) {
            tList.Add(i * h);
        }
        for (int i = 0; i <= n / 2; i++) {
            List<double> temp = new List<double>();
            for (int j = 0; j <= n; j++) {
                temp.Add(U(i, j));
            }
            table.Add(temp);
        }
    }

    static void PrintArray(List<List<double>> array){
        string outputLine = " t \\ x  ";
        for (int i = 0; i <= n; i++) {
            outputLine += string.Format("|{0}", Math.Round(xList[i], 2)).PadRight(8);
        }

        Console.WriteLine(outputLine);

        for (int i = 0; i <= n / 2; i++) {
            outputLine = "";
            outputLine += string.Format("{0}", Math.Round(tList[i], 4)).PadRight(8);
            for (int j = 0; j <= n; j++) {
                outputLine += string.Format("|{0}", Math.Round(array[i][j], 4)).PadRight(8);
            }
            Console.WriteLine(outputLine);
        }
    }
}
