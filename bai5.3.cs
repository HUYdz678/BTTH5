using System;

class MaTran
{
    protected int hang, cot;
    protected readonly double[,] a;

    public MaTran(int hang, int cot)
    {
        if (hang <= 0)
            throw new ArgumentOutOfRangeException(nameof(hang));
        if (cot <= 0)
            throw new ArgumentOutOfRangeException(nameof(cot));

        this.hang = hang;
        this.cot = cot;
        a = new double[hang, cot];
    }

    public void Nhap()
    {
        for (int i = 0; i < hang; i++)
            for (int j = 0; j < cot; j++)
            {
                Console.Write($"a[{i},{j}] = ");
                a[i, j] = double.Parse(Console.ReadLine()!);
            }
    }

    public void Hien()
    {
        for (int i = 0; i < hang; i++)
        {
            for (int j = 0; j < cot; j++)
                Console.Write(a[i, j] + "\t");
            Console.WriteLine();
        }
    }
}

class MaTranVuong : MaTran
{
    private readonly int n;

    public MaTranVuong(int n) : base(n, n) => this.n = n;

    public double duongCheoChinh()
    {
        double tong = 0;
        for (int i = 0; i < n; i++)
            tong += a[i, i];
        return tong;
    }

    public double duongCheoPhu()
    {
        double tong = 0;
        for (int i = 0; i < n; i++)
            tong += a[i, n - 1 - i];
        return tong;
    }

    public double duongCheoChinhK(int k)
    {
        double tong = 0;
        for (int i = 0; i < n; i++)
        {
            int j = i + k;
            if (j >= 0 && j < n)
                tong += a[i, j];
        }
        return tong;
    }

    public double duongCheoPhuK(int k)
    {
        double tong = 0;
        for (int i = 0; i < n; i++)
        {
            int j = (n - 1 + k) - i;
            if (j >= 0 && j < n)
                tong += a[i, j];
        }
        return tong;
    }

    public double getDeterminant()
    {
        const double eps = 1e-12;
        double[,] temp = (double[,])a.Clone();
        double det = 1;

        for (int i = 0; i < n; i++)
        {
            if (Math.Abs(temp[i, i]) <= eps)
            {
                bool doiDong = false;
                for (int r = i + 1; r < n; r++)
                {
                    if (Math.Abs(temp[r, i]) > eps)
                    {
                        for (int c = 0; c < n; c++)
                            (temp[i, c], temp[r, c]) = (temp[r, c], temp[i, c]);
                        det = -det;
                        doiDong = true;
                        break;
                    }
                }
                if (!doiDong)
                    return 0;
            }

            det *= temp[i, i];
            for (int r = i + 1; r < n; r++)
            {
                double heSo = temp[r, i] / temp[i, i];
                for (int c = i; c < n; c++)
                    temp[r, c] -= heSo * temp[i, c];
            }
        }

        return det;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Nhap cap n cua ma tran vuong: ");
        int n = int.Parse(Console.ReadLine()!);

        MaTranVuong mt = new MaTranVuong(n);
        mt.Nhap();

        Console.WriteLine("Ma tran vua nhap:");
        mt.Hien();

        Console.WriteLine("Dinh thuc (Determinant): " + mt.getDeterminant());
        Console.WriteLine("Tong duong cheo chinh: " + mt.duongCheoChinh());
        Console.WriteLine("Tong duong cheo phu: " + mt.duongCheoPhu());
        Console.WriteLine("Tong duong cheo chinh thu k = 1: " + mt.duongCheoChinhK(1));
        Console.WriteLine("Tong duong cheo phu thu k = -1: " + mt.duongCheoPhuK(-1));
    }
}