namespace PROJECT
{
    using System;

    class Project
    {
        int[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

        void Sort()
        {
            for (int i = 0; i < data.Length - 1; i++)
            {
                for (int j = 0; j < data.Length - i - 1; j++)
                {
                    if (data[j] > data[j + 1])
                    {
                        int temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }
                }
            }
        }

        public int Sum()
        {
            int sum = 0;
            for (int i = 0; i < data.Length; i++)
                sum += data[i];
            return sum;
        }

        public double Mean()
        {
            return (double)Sum() / data.Length;
        }

        public double Median()
        {
            Sort();
            int n = data.Length;

            if (n % 2 == 0)
                return (data[n / 2] + data[n / 2 - 1]) / 2.0;
            else
                return data[n / 2];
        }

        public int Mode()
        {
            int mode = data[0];
            int maxCount = 1;

            for (int i = 0; i < data.Length; i++)
            {
                int count = 0;

                for (int j = 0; j < data.Length; j++)
                {
                    if (data[i] == data[j])
                        count++;
                }

                if (count > maxCount)
                {
                    maxCount = count;
                    mode = data[i];
                }
            }

            return mode;
        }

        public double Variance()
        {
            double mean = Mean();
            double sum = 0;

            for (int i = 0; i < data.Length; i++)
                sum += Math.Pow(data[i] - mean, 2);

            return sum / data.Length;
        }

        public double StdDev()
        {
            return Math.Sqrt(Variance());
        }

        public double Percentile(int p)
        {
            Sort();
            double index = (p / 100.0) * (data.Length - 1);
            int i = (int)index;
            double frac = index - i;

            return data[i] + frac * (data[i + 1] - data[i]);
        }

        public double Q1() => Percentile(25);
        public double Q2() => Percentile(50);
        public double Q3() => Percentile(75);

        public int Range()
        {
            Sort();
            return data[data.Length - 1] - data[0];
        }

        public double IQR()
        {
            return Q3() - Q1();
        }

        public void Outliers()
        {
            double q1 = Q1();
            double q3 = Q3();
            double iqr = q3 - q1;

            double lower = q1 - 1.5 * iqr;
            double upper = q3 + 1.5 * iqr;

            Console.WriteLine("Outliers:");
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] < lower || data[i] > upper)
                    Console.WriteLine(data[i]);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Project p = new Project();

            Console.WriteLine("Sum = " + p.Sum());
            Console.WriteLine("Mean = " + p.Mean());
            Console.WriteLine("Mode = " + p.Mode());
            Console.WriteLine("Median = " + p.Median());
            Console.WriteLine("Variance = " + p.Variance());

            Console.WriteLine("P20 = " + p.Percentile(20));
            Console.WriteLine("P50 = " + p.Percentile(50));

            Console.WriteLine("Q1 = " + p.Q1());
            Console.WriteLine("Q2 = " + p.Q2());
            Console.WriteLine("Q3 = " + p.Q3());

            Console.WriteLine("Range = " + p.Range());
            Console.WriteLine("IQR = " + p.IQR());
            Console.WriteLine("Std Dev = " + p.StdDev());

            Console.WriteLine("Summation = " + p.Sum());

            p.Outliers();
        }
    }
}