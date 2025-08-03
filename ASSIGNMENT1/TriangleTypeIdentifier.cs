    class TriangleTypeIdentifier
    {
        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("=== Triangle Type Identifier ===");
            Console.WriteLine("Enter the three sides of a triangle:");
            
            try
            {
                Console.Write("Enter side 1: ");
                double side1 = Convert.ToDouble(Console.ReadLine());
                
                Console.Write("Enter side 2: ");
                double side2 = Convert.ToDouble(Console.ReadLine());
                
                Console.Write("Enter side 3: ");
                double side3 = Convert.ToDouble(Console.ReadLine());
                
                if (side1 <= 0 || side2 <= 0 || side3 <= 0)
                {
                    Console.WriteLine("Error: All sides must be positive numbers.");
                }
                else if (!IsValidTriangle(side1, side2, side3))
                {
                    Console.WriteLine("Error: The given sides do not form a valid triangle.");
                    Console.WriteLine("(The sum of any two sides must be greater than the third side)");
                }
                else
                {
                    string triangleType = GetTriangleType(side1, side2, side3);
                    
                    Console.WriteLine($"Side 1: {side1}");
                    Console.WriteLine($"Side 2: {side2}");
                    Console.WriteLine($"Side 3: {side3}");
                    Console.WriteLine($"Triangle Type: {triangleType}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter valid numerical values for the sides.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }
        
        private static bool IsValidTriangle(double side1, double side2, double side3)
        {
            return (side1 + side2 > side3) && 
                   (side1 + side3 > side2) && 
                   (side2 + side3 > side1);
        }
        
        private static string GetTriangleType(double side1, double side2, double side3)
        {
            if (side1 == side2 && side2 == side3)
            {
                return "Equilateral";
            }
            else if (side1 == side2 || side1 == side3 || side2 == side3)
            {
                return "Isosceles";
            }
            else
            {
                return "Scalene";
            }
        }
    }
