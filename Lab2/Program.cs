namespace Lab3;

class Program {
    static public List<List<double>> table = new List<List<double>>();
    static public List<List<double>> solution = new List<List<double>>();
    static public double h;
    static public double eps = 0.01;

    static void Main(string[] args) {
        Console.WriteLine("Please enter h: ");
        h = Convert.ToDouble(Console.ReadLine());
        CreateTable();
        PrintArray(table);
        FindSolution();
    }

    static void CreateTable() {
        List<double> temp = new List<double>();
        for (double i = 0; i <= 1; i += h) {
            temp.Add(Math.Round(UAD(i, 0), 3));
        }

        table.Add(temp);
        int kCount = temp.Count - 1;

        for (double i = h; i < 1; i += h) {
            temp = new List<double>();

            double start = Math.Round(UAB(0, i), 3);
            double end = Math.Round(UCD(1, i), 3);
            double Ki = (end - start) / kCount;
            for (double j = 0; j < kCount; j++) {
                temp.Add(Math.Round(start + j * Ki, 3));
            }

            temp.Add(end);
            table.Add(temp);
        }

        temp = new List<double>();
        for (double i = 0; i <= 1; i += h) {
            temp.Add(Math.Round(UBC(i, 0), 3));
        }

        table.Add(temp);
    }

    static double UAD(double x, double y){
        return 50 * x * (1 - x);
    }

    static double UAB(double x, double y) {
        return 0;
    }

    static double UBC(double x, double y) {
        return 50 * x * (1 - x);
    }

    static double UCD(double x, double y) {
        return 50 * y * (1 - Math.Pow(y, 2));
    }

    static void FindSolution()
    {
        int step = 1;
        do {
            Console.WriteLine("Step #" + step);
            solution = new List<List<double>>();
            foreach (List<double> line in table) {
                solution.Add(line.ToList());
            }

            for (int i = 1; i < table[0].Count - 1; i++) {
                for (int j = 1; j < table[0].Count - 1; j++) {
                    table[i][j] = Math.Round(0.25 * (table[i - 1][j] + table[i + 1][j] + table[i][j - 1] + table[i][j + 1]), 3);
                }
            }

            PrintArray(table);
            step++;
        } while (!Accuracy());

        Console.WriteLine("Step #" + step);

        solution = new List<List<double>>();
        foreach (List<double> line in table) {
            solution.Add(line.ToList());
        }

        for (int i = 1; i < table[0].Count - 1; i++) {
            for (int j = 1; j < table[0].Count - 1; j++) {
                table[i][j] = Math.Round(0.25 * (table[i - 1][j] + table[i + 1][j] + table[i][j - 1] + table[i][j + 1]), 3);
            }
        }

        PrintArray(table);
    }

    static bool Accuracy() {
        for (int i = 1; i < table[0].Count - 1; i++) {
            for (int j = 1; j < table[0].Count - 1; j++) {
                if (Math.Abs(table[i][j] - solution[i][j]) > eps) {
                    return false;
                }
            }
        }
        return true;
    }

    static void PrintArray(List<List<double>> array) {
        for (int i = array[0].Count - 1; i >= 0; i--) {
            string outputLine = "";
            for (int j = 0; j < array[0].Count; j++) {
                outputLine += string.Format("{0}", array[i][j]).PadRight(7);
            }
            Console.WriteLine(outputLine);
        }
    }
}
