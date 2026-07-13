
class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            // Display the menu
            Console.WriteLine("\n--- Area Calculator Menu ---");
            Console.WriteLine("1. Calculate Area of Triangle");
            Console.WriteLine("2. Calculate Area of Square");
            Console.WriteLine("3. Calculate Area of Rectangle");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice (1-4): ");

            string choice = Console.ReadLine();

            // Handle user choice
            switch (choice)
            {
                case "1":
                    CalculateAreaOfTriangle();
                    break;
                case "2":
                    CalculateAreaOfSquare();
                    break;
                case "3":
                    CalculateAreaOfRectangle();
                    break;
                case "4":
                    Console.WriteLine("Exiting program");
                    return;
                default:
                    Console.WriteLine("Invalid choice! Please enter a number between 1 and 4.");
                    break;
            }
        }
    }

    // Function to calculate and display Triangle area
    static void CalculateAreaOfTriangle()
    {
        Console.Write("Enter the base of the triangle: ");
        double triangleBase = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter the height of the triangle: ");
        double height = Convert.ToDouble(Console.ReadLine());

        double area = 0.5 * triangleBase * height;
        Console.WriteLine($"The area of the triangle is: {area}");
    }

    // Function to calculate and display Square area
    static void CalculateAreaOfSquare()
    {
        Console.Write("Enter the side length of the square: ");
        double side = Convert.ToDouble(Console.ReadLine());

        double area = side * side;
        Console.WriteLine($"The area of the square is: {area}");
    }

    // Function to calculate and display Rectangle area
    static void CalculateAreaOfRectangle()
    {
        Console.Write("Enter the length of the rectangle: ");
        double length = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter the width of the rectangle: ");
        double width = Convert.ToDouble(Console.ReadLine());

        double area = length * width;
        Console.WriteLine($"The area of the rectangle is: {area}");
    }
}
