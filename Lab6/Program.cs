namespace Lab6;

class Program {
    static public int n = 3;
    static public double[,] A = {
        {2.2, 1, 1.2 },
        {1, 2.7, 1.2 },
        {1.2, 1.2, 3.2 }
    };
    static public List<List<double>> yTable = new List<List<double>>();
    static public List<List<double>> lambdaTable = new List<List<double>>();
    static public double lambda1, lambda2;
    static public List<double> X1 = new List<double>();
    static public List<double> X2 = new List<double>();

    static void Main(string[] args) {
        FindSolution();
        PrintTable();
    }

    static void AddNewY() {
        List<double> temp = new List<double>();
        for (int i = 0; i < n; i++) {
            double y = 0;
            for (int j = 0; j < n; j++) {
                y += yTable[yTable.Count - 1][j] * A[i, j];
            }
            temp.Add(y);
        }
        yTable.Add(temp);
    }

    static void AddNewLambda(int index) {
        List<double> temp = new List<double>();
        for (int i = 0; i < n; i++) {
            double lambda = yTable[index][i] / yTable[index - 1][i];
            temp.Add(lambda);
        }
        lambdaTable.Add(temp);
    }

    static bool AllLambdaEqual() {
        return Math.Round(lambdaTable[lambdaTable.Count - 1][0], 6) == Math.Round(lambdaTable[lambdaTable.Count - 1][1], 6) &&
            Math.Round(lambdaTable[lambdaTable.Count - 1][1], 6) == Math.Round(lambdaTable[lambdaTable.Count - 1][2], 6);
    }

    static double FindLambda2() {
        double result = 0;
        int index = yTable.Count - 2;
        for (int i = 0; i < n; i++) {
            double temp = 0;
            temp += yTable[index + 1][i] - lambda1 * yTable[index][i];
            temp = temp / (yTable[index][i] - lambda1 * yTable[index - 1][i]);
            result += temp;
        }
        return result / 3.0;
    }

    static void FindSolution() {
        yTable.Add(new List<double>() { 1, 1, 1 });
        int k = 1;
        while (true) {
            AddNewY();
            if (yTable.Count > 2) {
                AddNewLambda(k);
            }
            if (lambdaTable.Count > 0 && AllLambdaEqual()) {
                break;
            }
            k++;
        }

        lambda1 = Math.Round(lambdaTable[lambdaTable.Count - 1][0], 6);
        lambda2 = Math.Round(FindLambda2(), 6);

        for (int i = 0; i < n; i++) {
            X1.Add(yTable[yTable.Count - 1][i]);
            X2.Add(yTable[yTable.Count - 1][i] - lambda1 * yTable[yTable.Count - 2][i]);
        }

        double x1Max = Math.Max(Math.Abs(X1[0]), Math.Max(Math.Abs(X1[1]), Math.Abs(X1[2])));
        double x2Max = Math.Max(Math.Abs(X2[0]), Math.Max(Math.Abs(X2[1]), Math.Abs(X2[2])));

        for (int i = 0; i < n; i++) {
            X1[i] = X1[i] / x1Max;
            X2[i] = X2[i] / x2Max;
        }
    }

    static void PrintTable() {
        string outputLine = " ";
        for (int i = 0; i < n; i++) {
            outputLine = " ";
            for (int j = 0; j < n; j++) {
                outputLine += string.Format("   |{0}", A[i, j]).PadRight(18);
            }
            Console.WriteLine(outputLine);
        }

        for (int i = 0; i < yTable.Count; i++) {
            outputLine = ("Y" + i.ToString()).PadRight(4);
            for (int j = 0; j < n; j++) {
                outputLine += string.Format("|{0}", Math.Round(yTable[i][j], 4)).PadRight(18);
            }
            if (i > 0 && i < yTable.Count - 1) {
                for (int j = 0; j < n; j++) {
                    outputLine += string.Format("|{0}", Math.Round(lambdaTable[i - 1][j], 6)).PadRight(10);
                }
            }
            Console.WriteLine(outputLine);
        }

        outputLine = ("X1").PadRight(4);

        for (int i = 0; i < X1.Count; i++) {
            outputLine += string.Format("|{0}", Math.Round(X1[i], 4)).PadRight(18);
        }

        Console.WriteLine(outputLine);
        outputLine = ("X2").PadRight(4);

        for (int i = 0; i < X1.Count; i++) {
            outputLine += string.Format("|{0}", Math.Round(X2[i], 4)).PadRight(18);
        }

        Console.WriteLine(outputLine);
        Console.WriteLine("lambda1 = " + lambda1.ToString());
        Console.WriteLine("lambda2 = " + lambda2.ToString());
    }
}
