using System;

class Complex
{
    public double real;
    public double imag;

    public Complex(double r = 0, double i = 0)
    {
        real = r;
        imag = i;
    }


    public void Print()
    {
        Console.Write(real);
        if (imag >= 0)
            Console.Write("+" + imag + "i");
        else
            Console.Write(imag + "i");

        Console.WriteLine();
    }
}

class Program
{

    static Complex Add(Complex a, Complex b)
    {
        return new Complex(a.real + b.real, a.imag + b.imag);
    }


    static Complex Subtract(Complex a, Complex b)
    {
        return new Complex(a.real - b.real, a.imag - b.imag);
    }


    static Complex Multiply(Complex a, Complex b)
    {
        return new Complex(
            a.real * b.real - a.imag * b.imag,
            a.real * b.imag + a.imag * b.real
        );
    }


    static Complex Divide(Complex a, Complex b)
    {
        double denom = b.real * b.real + b.imag * b.imag;

        return new Complex(
            (a.real * b.real + a.imag * b.imag) / denom,
            (a.imag * b.real - a.real * b.imag) / denom
        );
    }

    static void Main()
    {
        Console.Write("Введите первое число: ");
        double r1 = Convert.ToDouble(Console.ReadLine());
        double i1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Введите второе число: ");
        double r2 = Convert.ToDouble(Console.ReadLine());
        double i2 = Convert.ToDouble(Console.ReadLine());

        Complex a = new Complex(r1, i1);
        Complex b = new Complex(r2, i2);

        Console.WriteLine("\nВыберите операцию:");
        Console.WriteLine("1 - Сложение");
        Console.WriteLine("2 - Вычитание");
        Console.WriteLine("3 - Умножение");
        Console.WriteLine("4 - Деление");

        int choice = Convert.ToInt32(Console.ReadLine());

        Complex result;

        if (choice == 1)
        {
            result = Add(a, b);
            Console.Write("Результат: ");
        }
        else if (choice == 2)
        {
            result = Subtract(a, b);
            Console.Write("Результат: ");
        }
        else if (choice == 3)
        {
            result = Multiply(a, b);
            Console.Write("Результат: ");
        }
        else if (choice == 4)
        {
            result = Divide(a, b);
            Console.Write("Результат: ");
        }
        else
        {
            Console.WriteLine("Неверный выбор");
            return;
        }

        result.Print();
    }
}