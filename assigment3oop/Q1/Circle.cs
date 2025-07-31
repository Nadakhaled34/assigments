using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment3oop.Q1
{
    internal class Circle
    {
        public double Radius { get; set; }
        public double Area
        {
            get
            {
                return Math.PI * Radius * Radius;
            }
        }

        public Circle(double radius)
        {
            Radius = radius;
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Radius = {Radius} , Area of Circle= {Area:F2}");

        }
    }
}