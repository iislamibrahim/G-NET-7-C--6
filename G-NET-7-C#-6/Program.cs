namespace G_NET_7_C__6
{
    internal class Program

    {
      
        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;

        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
                return double.NaN;
            }
            return a / b;
        }

        static void Part3_Q1_Calculator()
        {
            Console.WriteLine("=== Q1: Basic Calculator ===");
            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine());

            Console.Write("Enter operation (+, -, *, /): ");
            string op = Console.ReadLine();

            double result;
            switch (op)
            {
                case "+": result = Add(num1, num2); break;
                case "-": result = Subtract(num1, num2); break;
                case "*": result = Multiply(num1, num2); break;
                case "/": result = Divide(num1, num2); break;
                default:
                    Console.WriteLine("Unknown operation.");
                    return;
            }

            if (!double.IsNaN(result))
                Console.WriteLine($"Result: {result}");
        }

        static void CalculateCircle(double radius, out double area, out double circumference)
        {
            area = Math.PI * radius * radius;
            circumference = 2 * Math.PI * radius;
        }

        static void Part3_Q2_Circle()
        {
            Console.WriteLine("\n=== Q2: Circle Calculator ===");
            Console.Write("Enter radius: ");
            double radius = double.Parse(Console.ReadLine());

            CalculateCircle(radius, out double area, out double circumference);

            Console.WriteLine($"Area:          {area:F2}");
            Console.WriteLine($"Circumference: {circumference:F2}");
        }


        enum Grade { A, B, C, D, F }

        static Grade GetGrade(int score)
        {
            if (score >= 90) return Grade.A;
            if (score >= 80) return Grade.B;
            if (score >= 70) return Grade.C;
            if (score >= 60) return Grade.D;
            return Grade.F;
        }

        static double CalculateAverage(int[] scores)
        {
            int total = 0;
            foreach (int score in scores)
                total += score;
            return (double)total / scores.Length;
        }

        static void GetMinMax(int[] scores, out int min, out int max)
        {
            min = scores[0];
            max = scores[0];
            foreach (int score in scores)
            {
                if (score < min) min = score;
                if (score > max) max = score;
            }
        }

        static void MiniProject_StudentGradeManager()
        {
            Console.WriteLine("\n=== Mini Project: Student Grade Manager ===");
            int[] scores = new int[5];

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter score for Student {i + 1}: ");
                scores[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n--- Report ---");
            for (int i = 0; i < 5; i++)
            {
                Grade grade = GetGrade(scores[i]);
                Console.WriteLine($"Student {i + 1}: {scores[i]} -> Grade: {grade}");
            }

            double average = CalculateAverage(scores);
            GetMinMax(scores, out int min, out int max);

            Console.WriteLine($"\nAverage:       {average:F1}");
            Console.WriteLine($"Highest Score: {max}");
            Console.WriteLine($"Lowest Score:  {min}");
        }

        static void Main(string[] args)
        {
            Part3_Q1_Calculator();
            Part3_Q2_Circle();
            MiniProject_StudentGradeManager();
        }
    }
}
