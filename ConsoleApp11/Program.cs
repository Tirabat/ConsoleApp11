static void Task1()
{


    Dog d = new Dog();
    d.Name = "Шарик";

    Cat c = new Cat();
    c.Name = "Мурка";

    Animal[] animals = { d, c };
    foreach (Animal a in animals)
    {
        Console.Write($"{a.Name}: ");
        a.Sound();
    }
}


static void Task2()
{
    Shape[] shapes =
    {
        new Circle { Radius = 3 },
        new Square { Side = 5 }
    };

    foreach (Shape shape in shapes)
    {
        Console.WriteLine($"{shape.Area():F2}");
    }
}
class Square : Shape
{
    public double Side;

    public override double Area()
    {
        return Side * Side;    
    }
}

class Circle : Shape
{
    public double Radius;

    public override double Area()
    {
        return Math.PI * Radius * Radius;
    }
}

abstract class Shape
{
    public abstract double Area();
}

class Animal
{
    public string Name;
    public virtual void Sound()
    {
        Console.WriteLine("...");
    }
}

class Dog : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Гав");
    }
}

class Cat : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Мяу");
    }
}