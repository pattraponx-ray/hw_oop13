using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace HelloWorld
{
  
  public interface IShape{
    double Area();
    double Perimeter();
    void Info();
  }
  
  public struct Circle : IShape{
    public double Radius{get; set;} 
    
    public Circle(double Radius){ this.Radius = Radius;}
    
    public double Area() => Math.PI * (Radius * Radius);
    public double Perimeter() => 2 * Math.PI * Radius;
    
    public void Info(){
      Console.WriteLine("========== Circle ==========");
      Console.WriteLine($"Radius : {Radius}");
      Console.WriteLine($"Area : {Area():F2}");
      Console.WriteLine($"Perimeter : {Perimeter():F2}");
    }
  }
  
  public struct Rectangle : IShape {
    public double Width{get; set;}
    public double Height{get; set;}
    
    public Rectangle(double Width ,double Height) {
      this.Width = Width;
      this.Height = Height;
    }
    
    public double Area() => Width * Height;
    public double Perimeter() => 2 * (Width + Height);
    
    public void Info(){
      Console.WriteLine("========== Rectangle ==========");
      Console.WriteLine($"Width : {Width}");
      Console.WriteLine($"Height : {Height}");
      Console.WriteLine($"Area : {Area():F2}");
      Console.WriteLine($"Perimeter : {Perimeter():F2}");
    }
  }
  
  
	public class Program
	{
		public static void Main(string[] args)
		{
			var c = new Circle(10);
      c.Info();
      var r = new Rectangle(10,7);
      r.Info();
		}
	}
}