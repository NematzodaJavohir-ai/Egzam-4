using System;

namespace Egzam_4;

 class Circle:Shape
{
   private double _radius;

   public Circle(double radius)
    {
        _radius=radius;
    }

    public override double GetArea()
    {
        return Math.PI*Math.Pow(_radius,2);
    }
}
