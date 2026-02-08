using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace HelloWorld
{
	public class Program
	{
	  public interface Shaper{
	    public double Area();
	    public double Perimeter();
	    public void Info();
	  }
	  
	  public record Circle(double Radius) : Shaper {
	    
	    public double Area() => Math.PI * Math.Pow(Radius,2); 
	    public double Perimeter() => 2 * Math.PI * Radius; 
	    
	    public void Info(){
	      Console.WriteLine("========== Circle ==========");
	      Console.WriteLine($"Radius: {Radius}");
	      Console.WriteLine($"Area: {Area()}");
	      Console.WriteLine($"Perimeter: {Perimeter()}");
	    }
	  }
	  public record Rectangle(double Width, double Height) : Shaper {
	    
	    public double Area() => Width * Height; 
	    public double Perimeter() => 2 * (Width + Height); 
	    
	    public void Info(){
	      Console.WriteLine("========== Rectangle ==========");
	      Console.WriteLine($"Width: {Width}, Height: {Height}");
	      Console.WriteLine($"Area: {Area()}");
	      Console.WriteLine($"Perimeter: {Perimeter()}");
	    }
	  }
	  
	  
		public static void Main(string[] args)
		{
			var c = new Circle(10);
			c.Info();
            var r = new Rectangle(5, 10);
            r.Info();
		}
	}
}