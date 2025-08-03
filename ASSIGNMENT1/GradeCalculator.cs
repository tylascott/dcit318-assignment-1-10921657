class GradeCalculator
{
    public static void Run()
    {
        Console.Clear();
        Console.WriteLine("=== Grade Calculator ===");
        Console.WriteLine("Enter a numerical grade between 0 and 100:");
            
        try
        {
            string input = Console.ReadLine();
            double grade = Convert.ToDouble(input);
                
            if (grade < 0 || grade > 100)
            {
                Console.WriteLine("Error: Grade must be between 0 and 100.");
            }
            else
            {
                string letterGrade = GetLetterGrade(grade);
                Console.WriteLine($"Grade: {grade}");
                Console.WriteLine($"Letter Grade: {letterGrade}");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Please enter a valid numerical grade.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
            
        Console.WriteLine("\nPress any key to return to menu...");
        Console.ReadKey();
    }
        
    private static string GetLetterGrade(double grade)
    {
        if (grade >= 90)
            return "A";
        else if (grade >= 80)
            return "B";
        else if (grade >= 70)
            return "C";
        else if (grade >= 60)
            return "D";
        else
            return "F";
    }
}