using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangle rc = new Rectangle();
            rc.X = 2;
            rc.Y= 3;
            rc.show();
            double d = rc.Perimetr();
            Console.WriteLine($"Периметр прямоугольника = {d}.");
            Console.ReadKey();
        }
    }
    class Rectangle
    {
        public int x;
        public int y;
        public int X 
        {
            get
            {
                return x;
            }
            set
            {
                if (value > 0) x = value;
            }
        }
        public int Y 
        {
            get
            {
                return y;
            }
            set
            { 
                if (value > 0) y = value;
            }
        }
        public Rectangle() 
        { 
            X = 0;
            Y = 0;
        }
        public Rectangle(int a, int b)
        {
            X = a;
            Y = b;
        }
        public double Perimetr()
        {
            double pr = ((2 *x)+ (2*y));
            return pr;

        }
        public void show() 
        {
            Console.WriteLine($"Высота = {X}, Ширина = {Y}");
            return;
        }
    }
}
