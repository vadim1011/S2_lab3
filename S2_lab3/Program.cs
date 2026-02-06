Console.Write("Введите первый член a0: ");
double a0 = double.Parse(Console.ReadLine());
Console.Write("Введите d или r: ");
double param = double.Parse(Console.ReadLine());
Linear rectangle = new Linear(a0, param);
Exponential circle = new Exponential(a0, param);
Console.WriteLine(rectangle);
Console.WriteLine(circle);

interface ISeries
{
    double GetTerm(int j);
    double GetSum(int n);
    string ToString();
}

class Linear : ISeries
{
    private double a0;
    private double d;

    public Linear(double firstTerm, double commonDifference)
    {
        a0 = firstTerm;
        d = commonDifference;
    }

    public double GetTerm(int j)
    {
        return a0 + j * d;
    }

    public double GetSum(int n)
    {
        double an = GetTerm(n - 1);
        return n * (a0 + an) / 2;
    }

    public string ToString()
    {
        return $"Арифметическая прогрессия: a0={a0:F1}, d={d:F1}, " +
               $"3-й член={GetTerm(2):F1}, сумма 4-х={GetSum(4):F1}";
    }
}

class Exponential : ISeries
{
    private double a0;
    private double r;

    public Exponential(double firstTerm, double commonRatio)
    {
        a0 = firstTerm;
        r = commonRatio;
    }

    public double GetTerm(int j)
    {
        return a0 * Math.Pow(r, j);
    }

    public double GetSum(int n)
    {
        if (r == 1) return n * a0;
        return a0 * (1 - Math.Pow(r, n)) / (1 - r);
    }

    public string ToString()
    {
        return $"Геометрическая прогрессия: a0={a0:F1}, r={r:F1}, " +
               $"3-й член={GetTerm(2):F1}, сумма 4-х={GetSum(4):F1}";
    }
}
