using System;
internal class bai1
{
    static void Main(string[] args)
    {
        Ex1();
        Ex2();
        Ex3();
        Ex4();
        Ex5();
        Ex8();
        Ex9();
        Ex10();
    }
    //1. to Add / Sum Two Numbers
    static void Ex1()
    {
        int a, b;
        Console.Write("so thu nhat: ");
        a = int.Parse(Console.ReadLine());
        Console.Write("so thu haI: ");
        b = int.Parse(Console.ReadLine());
        int tong;
        tong = a + b;
        Console.WriteLine("tong = " + tong);
    }
    //2. to Swap Values of Two Variables
    static void Ex2()
    {
        int x, y, doi;
        Console.Write("x= ");
        x = int.Parse(Console.ReadLine());
        Console.Write("y= ");
        y = int.Parse(Console.ReadLine());
        doi = x;
        x = y;
        y = doi;
        Console.WriteLine("sau khi doi: x= " + x + ", y= " + y);
    }
    //3.to Multiply two Floating Point Numbers
    static void Ex3()
    {
        float c, d, kq;
        Console.Write("so thu nhat: ");
        c = float.Parse(Console.ReadLine());
        Console.Write("so thu hai: ");
        d = float.Parse(Console.ReadLine());
        kq = c * d;
        Console.WriteLine("ket qua = " + kq);
    }
    //4.to convert feet to meter
    static void Ex4()
    {
        double feet, meter;
        Console.Write("Nhap so feet: ");
        feet = Convert.ToDouble(Console.ReadLine());
        meter = feet * 0.305;
        Console.WriteLine(feet + " feet = " + meter + " meters");
    }
    //5. to convert Celsius to Fahrenheit and vice versa
    static void Ex5()
    {
        Console.Write("Nhap do C: ");
        double cel = Convert.ToDouble(Console.ReadLine());
        double fah = (cel * 9 / 5) + 32;
        Console.WriteLine(cel + " do C = " + fah + " do F");
        Console.Write("Nhap do F: ");
        double F = Convert.ToDouble(Console.ReadLine());
        double C = (F - 32) * 5 / 9;
        Console.WriteLine(F + " do F = " + C + " do C");
    }
    //8. to Calculate Area of Circle
    static void Ex8()
    {
        Console.Write("nhap ban kinh R: ");
        double R = Convert.ToDouble(Console.ReadLine());
        double S = 3.14 * (R * R);
        Console.WriteLine("dien tich hinh tron ban kinh " + R + " la: " + S);
    }
    //9. to Calculate Area of Square
    static void Ex9()
    {
        Console.Write("nhap canh hinh vuong: ");
        double A = Convert.ToDouble(Console.ReadLine());
        double s = A * A;
        Console.WriteLine("dien tich hinh vuong canh " + A + " la: " + s);
    }
    //10. to convert days to years, weeks and days
    static void Ex10()
    {
        Console.Write("nhap ngay muon doi: ");
        int n = Convert.ToInt32(Console.ReadLine());
        int nam = n / 365;
        int tuan = (n % 365) / 7;
        int ngay = (n % 365) % 7;
        Console.WriteLine(n + " ngay = " + nam + " nam " + tuan + " tuan " + ngay + " ngay ");
    }
}
