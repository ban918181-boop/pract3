using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введите a: ");
        double a = ReadDouble();

        Console.Write("Введите b: ");
        double b = ReadDouble();

        Console.Write("Введите h (шаг): ");
        double h = ReadDouble();

        if (h == 0)
        {
            Console.WriteLine("Ошибка: шаг h не может быть 0.");
            return;
        }

       
        if (a > b)
        {
            double tmp = a;
            a = b;
            b = tmp;
        }

        if (h < 0) h = -h;

        Console.WriteLine();
        Console.WriteLine("Таблица значений F(x) = 3*sqrt(x) + tan(1/x)");
        Console.WriteLine(new string('-', 42));
        Console.WriteLine("{0,12} | {1,25}", "x", "F(x)");
        Console.WriteLine(new string('-', 42));

        const double eps = 1e-12;

        
        int k = 0;
        while (true)
        {
            double x = a + k * h;
            if (x > b + 1e-9) break; 

            string fxText = ComputeFxAsString(x, eps);
            Console.WriteLine("{0,12:F6} | {1,25}", x, fxText);

            k++;
           
            if (k > 5_000_000)
            {
                Console.WriteLine("Остановка: слишком много шагов (проверьте h).");
                break;
            }
        }

        Console.WriteLine(new string('-', 42));
    }

    static string ComputeFxAsString(double x, double eps)
    {
        
        if (x < 0) return "не определено (x < 0)";
        if (Math.Abs(x) < eps) return "не определено (x = 0)";

        double y = 3.0 * Math.Sqrt(x) + Math.Tan(1.0 / x);

        if (double.IsNaN(y) || double.IsInfinity(y))
            return "не определено";

        return y.ToString("F10");
    }

    static double ReadDouble()
    {
        while (true)
        {
            string? s = Console.ReadLine();
            if (double.TryParse(s, out double val))
                return val;

            Console.Write("Ошибка ввода. Введите число ещё раз: ");
        }
    }
}
