import java.util.*;

interface Shaper {
  double area();
  double perimeter();
  void info();
}

record Circle (double radius) implements Shaper {
  @Override
  public double area(){
    return Math.PI * Math.pow(radius, 2);
  }
  
  @Override
  public double perimeter(){
    return 2 * Math.PI * radius;
  }
  
  @Override
  public void info(){
    System.out.println("============== Circle =============");
    System.out.println("radius: " + radius);
    System.out.println("area: " + area());
    System.out.println("perimeter: " + perimeter());
  }
}
record Rectangle (double width , double height) implements Shaper {
  @Override
  public double area(){
    return width * height;
  }
  
  @Override
  public double perimeter(){
    return 2 *(width + height);
  }
  
  @Override
  public void info(){
    System.out.println("============== Rectangle =============");
    System.out.println("width: " + width);
    System.out.println("height: " + height);
    System.out.println("area: " + area());
    System.out.println("perimeter: " + perimeter());
  }
}


public class Main {
    public static void main(String[] args) {
      var c = new Circle(10);
      c.info();
      
      var r = new Rectangle(10, 7);
      r.info();
    }
}