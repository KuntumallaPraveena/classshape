using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classshape
{
    abstract class Shape
    {
        public abstract void CalculateArea();
        public void Display()
        {
            Console.WriteLine("This is a generic shape.");
        }
    }
    class Circle:Shape
    {
        double radius { get; set; }
        public Circle(double radius)
        {
            this.radius = radius;
        }
        public override void CalculateArea()
        {
            double Area = Math.PI * radius * radius;
            Console.WriteLine("Area of circle is" + Area);
        }
    }
    class Rectangle : Shape
    {
        double length { get; set; }
        double breadth { get; set; }
        public Rectangle(double length, double breadth)
        {
            this.length = length;
            this.breadth = breadth;
        }
        public override void CalculateArea()
        {
            double RArea = length * breadth;
            Console.WriteLine("Area of rectangle is:" + RArea);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle c = new Circle(20);
            c.CalculateArea();
            c.Display();
            Rectangle r = new Rectangle(4, 6);
            r.CalculateArea();
            r.Display();
            Console.WriteLine();

            // Polymorphism using Shape reference
            Shape s1 = new Circle(3.5);
            Shape s2 = new Rectangle(2.0, 8.0);
            s1.CalculateArea();
            s2.CalculateArea();
            s1.Display();
            s2.Display();
        }
    }
}
