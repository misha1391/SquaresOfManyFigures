namespace SquaresOfManyFigures
{
    abstract class CountSquare
    {
        public double Side { get; set; }
        public int AmountSides { get; set; }
        public CountSquare(int AmountSides, double Side)
        {
            this.AmountSides = AmountSides;
            this.Side = Side;
        }
        public virtual double GetSquare()
        {
            // Math.Tan() Считается в радианах (PI = 180^0)
            return (AmountSides * Side*Side)/(4 * Math.Tan(Math.PI/AmountSides));
        }
    }
    class Triangle: CountSquare
    {
        public Triangle(double Side): base(3, Side) {}
    }
    class Square: CountSquare
    {
        public Square(double Side): base(4, Side) {}
    }
    class Circle: CountSquare
    {
        public Circle(double Radius): base(0, Radius) {}
        public override double GetSquare()
        {
            return Math.PI*Side*Side; // Side = Radius
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Triangle triangle = new(4); // 4*Sqrt(3)
            Square square = new(5); // 25
            Circle circle = new(3); // 9*PI = 28,27
            foreach(var i in (List<CountSquare>)[triangle, square, circle])
            {
                Console.WriteLine(i.GetSquare());
            }
        }
    }
}